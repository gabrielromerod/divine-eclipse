// Replay recorded economic events with the pinned SBF and real SPL program in a local VM.
// No RPC, signer or production account. ER delegation and return are fixtures, not an anchor.
import {readFileSync} from 'node:fs';
import assert from 'node:assert/strict';
import {LiteSVM,FailedTransactionMetadata} from 'litesvm';
import {MAGIC_PROGRAM_ID} from '@magicblock-labs/ephemeral-rollups-sdk';
import {SystemProgram,Keypair} from '@solana/web3.js';
import {TOKEN_PROGRAM_ID,MintLayout,AccountLayout} from '@solana/spl-token';
import {program,treasury,mint,hash,ata,addresses} from './layout.mjs';
import {canonical} from './transactions.mjs';
import {roomState,journalState} from './accounts.mjs';
import {replay,sum} from './audit-book.mjs';

const sbf=readFileSync(new URL('../../secrets/sbf/divine_ledger.so',import.meta.url));
const sha256=hash(sbf).toString('hex');
assert.equal(sha256,'7daf7710546e9eb50f06cf1cef89c47f5a679fe805a0bb5ac8e0dd52a6c31147');
const fake=[1,2,3,4].map(i=>Keypair.fromSeed(hash('local-sbf-only-'+i)).publicKey);
const directory=new URL('../../../art/evidence/online/',import.meta.url);
function read(id,mode){
  const path=id.startsWith('A')?'automated/'+id+'.json':'phone/'+id+'/audit.json';
  const a=JSON.parse(readFileSync(new URL(path,directory)));
  const data=a.exitJournal??{room:{id:a.id,state:'Settled',players:a.entryValues.map(s=>({...s,paid:true}))},
    ledger:a.ledger,balances:Object.fromEntries(a.allAccounts),receipt:a.result};
  let text=JSON.stringify(data);
  if(mode==='solana'){
    const pairs=data.room.players.map(({wallet},i)=>[wallet,fake[i].toString()]);
    for(const [alias,address] of pairs.sort(([a],[b])=>b.length-a.length))text=text.replaceAll(alias,address);
  }
  const copy=JSON.parse(text);
  copy.mode=copy.room.mode=copy.receipt.mode=mode;
  copy.modeKey=hash('fixture-',id,mode).toString('hex');
  return replay(copy);
}

function fixture(){
  const vm=new LiteSVM().withSigverify(false).withTransactionHistory(0n);
  vm.addProgram(program,sbf);
  // Only satisfies the executable account constraint for write_events, which does not invoke the ER.
  vm.addProgram(MAGIC_PROGRAM_ID,sbf);
  function put(p,data,owner=TOKEN_PROGRAM_ID,lamports=10_000_000){
    vm.setAccount(p,{owner,data,lamports,executable:false});
  }
  const m=Buffer.alloc(MintLayout.span);m[44]=6;m[45]=1;put(mint,m);
  for(const w of [treasury,...fake]){
    put(w,Buffer.alloc(0),SystemProgram.programId,1_000_000_000);
    const data=Buffer.alloc(AccountLayout.span);
    mint.toBuffer().copy(data);w.toBuffer().copy(data,32);data[108]=1;
    data.writeBigUInt64LE(w===treasury?0n:20_000_000n,64);put(ata(w),data);
  }
  return vm;
}

function run(id,mode){
  const vm=fixture(), funded=mode==='solana';
  const {q,incoming,due,events,roots,reserve}=read(id,mode);
  const {room,log}=addresses(q);
  const bytes={},units={},rejections={};
  function execute(op,fields={},reason=null){
    const tx=canonical({...q,...fields,op},vm.latestBlockhash());
    const size=tx.serialize({requireAllSignatures:false,verifySignatures:false}).length;
    assert.ok(size<=1232);
    bytes[op]=Math.max(size,bytes[op]??0);
    const r=vm.sendTransaction(tx);
    const failed=r instanceof FailedTransactionMetadata;
    assert.equal(failed,reason!==null,[id,mode,op,failed?r.err().toString():'accepted'].join(' '));
    if(failed){
      assert.ok(r.meta().logs().some(s=>s.includes('Error Code: '+reason+'.')),'Wrong rejection for '+reason);
      rejections[reason]=(rejections[reason]??0)+1;
    }else units[op]=Math.max(Number(r.computeUnitsConsumed()),units[op]??0);
  }
  const tokens=w=>Number(AccountLayout.decode(vm.getAccount(ata(w)).data).amount);
  function setFlags(key,update){
    const a=vm.getAccount(key),data=Buffer.from(a.data);
    update(data);vm.setAccount(key,{...a,data});
  }
  execute('open');
  if(funded)for(const [seat,amount] of incoming.entries()){
    execute('deposit',{seat,amount,until:60});
    execute('deposit',{seat,amount,until:60},'DuplicatePayment');
  }
  assert.equal(tokens(treasury),funded?sum(incoming):0);
  let writes=0;
  for(let seq=0;seq<events.length;seq+=4){
    const rows=events.slice(seq,seq+4),fields={sequence:seq,root:roots[seq],rows};
    execute('write',fields);
    execute('write',fields,'WrongSequence');
    const state=journalState(vm.getAccount(log),q);
    assert.equal(state.sequence,seq+rows.length);
    assert.equal(state.root,roots[state.sequence]);
    writes++;
  }
  const send={sequence:events.length,root:roots.at(-1),amounts:due,reserve,cancelled:false};
  execute('settle',send,'AlreadyClosed');
  // Inject just the delegation and return markers. Keep the rolling root from SBF intact.
  setFlags(room,b=>b[233]=1);
  setFlags(log,b=>{b.writeUInt32LE(1,109);b[113]=1;});
  execute('settle',{...send,root:roots[0]},'InvalidProof');
  execute('settle',send);
  execute('settle',send,'AlreadyClosed');
  const result=roomState(vm.getAccount(room),q),zero=[0,0,0,0];
  assert.ok(result.closed&&!result.cancelled);
  assert.equal(result.root,roots.at(-1));
  assert.deepEqual(result.received,funded?incoming:zero);
  assert.deepEqual(result.amounts,funded?due:zero);
  assert.equal(result.reserve,funded?reserve:0);
  assert.deepEqual(fake.map(tokens),due.map((n,i)=>20_000_000+(funded?n-incoming[i]:0)));
  assert.equal(tokens(treasury),funded?reserve:0);
  assert.equal(sum(fake.map(tokens))+tokens(treasury),80_000_000);
  return {id,mode,events:events.length,writes,root:result.root,largestWireBytes:bytes,peakComputeUnits:units,rejections,
    deposits:result.received,paid:result.amounts,reserve:result.reserve,unassigned:sum(result.received)-sum(result.amounts)-result.reserve};
}

const cases=['A01','A02','A03','A04','A05','A06','A07','A08','m6','m7','gateway','m9'];
const runs=cases.flatMap(id=>['simulated','solana'].map(mode=>run(id,mode)));
console.log(JSON.stringify({scope:'Offline LiteSVM only. Synthetic accounts, no signature checks, injected ER flags. No Devnet or acceptance credit.',
  sha256,runs},null,2));
