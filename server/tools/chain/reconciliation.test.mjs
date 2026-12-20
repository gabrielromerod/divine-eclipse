// Local byte fixtures, no authority key, remote call or broadcast.
import {test} from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {Keypair,PublicKey,Transaction,TransactionInstruction} from '@solana/web3.js';
import {loader,programData,checkProgram,binaryLength} from './program-identity.mjs';
import {program,mint,treasury,addresses,ata,hash,validator,tag,u32,u64,delegation} from './layout.mjs';
import {canonical} from './transactions.mjs';
import {roots} from './accounts.mjs';
import {matchesCommit,locateCommit} from './commit-proof.mjs';
import {tokenDeltas,verifyReceipt} from './evidence.mjs';

const players=[0,1,2,3].map(i=>Keypair.fromSeed(hash('offline-'+i)).publicKey);
const q={op:'settle',id:hash('refund').toString('hex'),players:players.map(String),mode:'solana',
  sequence:9,index:2,amounts:[5_000_000,0,400_000,1_800_000],reserve:800_000,
  root:hash('opaque').toString('hex'),cancelled:false,finish:false};
const {room,log}=addresses(q);
const block=PublicKey.default.toString();

test('deployed loader, program, authority and reviewed SBF bytes must all match',()=>{
  const code=readFileSync(new URL('../../secrets/sbf/divine_ledger.so',import.meta.url));
  assert.equal(code.length,binaryLength);
  const a={owner:loader,executable:true,data:Buffer.concat([u32(2),programData.toBuffer()])};
  const b={owner:loader,executable:false,data:Buffer.concat([u32(3),u64(20),Buffer.of(1),treasury.toBuffer(),code])};
  checkProgram([a,b]);
  for(const [acc,offset] of [[a,1],[a,10],[b,0],[b,12],[b,13],[b,56]]){
    acc.data[offset]^=1;
    assert.throws(()=>checkProgram([a,b]),/PROGRAM_MISMATCH/);
    acc.data[offset]^=1;
  }
  assert.throws(()=>checkProgram([a,null]),/PROGRAM_UNAVAILABLE/);
});

function receipt(job=q){
  const message=canonical(job,block).compileMessage();
  const amount=([owner,value])=>({accountIndex:message.accountKeys.findIndex(p=>p.equals(ata(owner))),
    owner:owner.toString(),mint:mint.toString(),uiTokenAmount:{amount:String(value),decimals:6}});
  const pre=[...players,treasury].map(p=>[p,10_000_000]).map(amount);
  const post=[...players,treasury].map((p,i)=>[p,10_000_000+([...q.amounts,-7_200_000][i])]).map(amount);
  return {transaction:{message,signatures:['different']},meta:{err:null,preTokenBalances:pre,postTokenBalances:post}};
}

test('individual wallet amounts and treasury debit must match the instruction',()=>{
  const r=receipt();
  tokenDeltas(q,r);
  assert.throws(()=>verifyReceipt(q,'expected',r),/TRANSACTION_MISMATCH/);
  assert.throws(()=>tokenDeltas({...q,amounts:[0,5_000_000,400_000,1_800_000]},r),/TOKEN_MISMATCH/);
  assert.throws(()=>tokenDeltas({...q,mode:'simulated'},r),/TOKEN_MISMATCH/);
  for(const change of [
    x=>x[4].uiTokenAmount.amount='1', x=>x[2].mint=program.toString(),
    x=>x[1].owner=treasury.toString(),x=>x.pop(),x=>x.push(x[0])
  ]){
    const bad=receipt();change(bad.meta.postTokenBalances);
    assert.throws(()=>tokenDeltas(q,bad),/TOKEN_MISMATCH/);
  }
});

function commit({kind=21,address=log,index=q.index,root=q.root,signer=validator,diff=0,edit=b=>b}={}){
  const state=Buffer.concat([tag('Journal','account'),room.toBuffer(),Buffer.of(0),validator.toBuffer(),
    u32(q.sequence),Buffer.from(root,'hex'),u32(index),Buffer.of(0)]);
  const header=kind===1?Buffer.concat([Buffer.alloc(17),u32(state.length)]):
    Buffer.concat([Buffer.alloc(17),Buffer.of(diff),Buffer.alloc(6)]);
  const message=new Transaction({feePayer:signer,recentBlockhash:block}).add(new TransactionInstruction({
    programId:delegation,data:edit(Buffer.concat([u64(kind),header,state])),
    keys:[{pubkey:signer,isSigner:true,isWritable:true},{pubkey:address,isWritable:true,isSigner:false}]
  })).compileMessage();
  return {meta:{err:null},transaction:{message,signatures:['landed']}};
}

test('only a verified DLP full-state commit can replace missing ER transaction history',async()=>{
  assert(matchesCommit(q,commit()));
  assert(matchesCommit(q,commit({kind:1})));
  for(const variant of [{kind:4},{index:1},{root:'01'.repeat(32)},{signer:treasury},{address:room},{diff:1}])
    assert(!matchesCommit(q,commit(variant)));
  const rpc={getSignaturesForAddress:async()=>[{signature:'earlier'},{signature:'landed'}],
    getTransaction:async s=>s==='landed'?commit():commit({index:1})};
  assert.equal(await locateCommit(rpc,q),'landed');
  assert.equal(await locateCommit(rpc,{...q,index:3}),'');
  await assert.rejects(()=>locateCommit(rpc,q,'different'),/COMMIT_MISMATCH/);
});

test('Devnet v1 commit lookup still rejects an unrelated validator',async()=>{
  const rpc={getTransaction:async (s,options)=>{
    assert.equal(options.maxSupportedTransactionVersion,1);
    assert.equal(options.commitment,'confirmed');
    const tx=commit({signer:s==='landed'?validator:treasury});
    tx.transaction.signatures=[s];
    return {...tx,version:1};
  }};
  assert.equal(await locateCommit(rpc,q,'landed'),'landed');
  await assert.rejects(()=>locateCommit(rpc,q,'wrong'),/COMMIT_MISMATCH/);
});

test('an SDK signature cannot turn malformed full-state bytes into a checkpoint',async()=>{
  const corrupt=[
    {kind:1,edit:b=>b.subarray(0,25)},
    {kind:1,edit:b=>{b.writeUInt32LE(113,25);return b;}},
    {kind:1,edit:b=>b.subarray(0,-1)},
    {edit:b=>b.subarray(0,8)},
    {edit:b=>b.subarray(0,31)},
    {edit:b=>{b[25]=2;return b;}},
    {edit:b=>{b[24]=2;return b;}},
    {edit:b=>{b[b.length-1]=2;return b;}},
    {edit:b=>Buffer.concat([b,Buffer.of(0)])},
    {root:'01'.repeat(32)},
    {kind:2},{kind:13},{kind:16},{kind:17},{kind:22},
  ];
  for(const bad of corrupt){
    const tx=commit(bad);
    assert.equal(matchesCommit(q,tx,true),false);
    await assert.rejects(()=>locateCommit({getTransaction:async()=>tx},q,'landed'),/COMMIT_MISMATCH/);
  }
});

test('opaque commits require an SDK-resolved signature and a recognized DLP encoding',()=>{
  for(const entry of [
    {kind:2,edit:b=>b.subarray(0,8)},
    {kind:13,edit:b=>b.subarray(0,25)},
    {kind:16,edit:b=>Buffer.concat([b.subarray(0,8),u32(3),Buffer.of(4,5,6),Buffer.alloc(17)])},
    {kind:17,edit:b=>b.subarray(0,25)},
    {kind:21,diff:1,edit:b=>b.subarray(0,38)},
    {kind:22,edit:b=>b.subarray(0,32)},
  ]){
    const tx=commit(entry);
    assert.equal(matchesCommit(q,tx),false);
    assert.equal(matchesCommit(q,tx,true),true);
    tx.meta.err={InstructionError:[0,'InvalidInstructionData']};
    assert.equal(matchesCommit(q,tx,true),false);
  }
});

test('an ordered append verifies independently from its previous root',()=>{
  const rows=Array.from({length:8},(_,i)=>({id:'m2:tick:'+i,digest:hash('amount'+i).toString('hex')}));
  const full=roots(q,rows);
  assert.equal(roots(q,rows.slice(4),full[4],4).at(-1),full[8]);
  assert.notEqual(roots(q,rows.slice(4),full[3],4).at(-1),full[8]);
  assert.notEqual(roots(q,rows.slice(4).reverse(),full[4],4).at(-1),full[8]);
});
