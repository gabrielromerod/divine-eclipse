// Local SBF execution. Synthetic accounts and signer flags. No RPC, key files or real signatures.
// Inject a returned ER state only for the terminal instruction. This is not an ER deployment test.
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {FixtureVM,FailedTransactionMetadata} from './fixture-vm.mjs';
import {MAGIC_PROGRAM_ID} from '@magicblock-labs/ephemeral-rollups-sdk';
import {Keypair, Transaction, SystemProgram} from '@solana/web3.js';
import {TOKEN_PROGRAM_ID, AccountLayout, MintLayout} from '@solana/spl-token';
import {program,treasury,mint,hash,open,deposit,write,settle,addresses,ata} from './layout.mjs';
import {checkBinary} from './program-identity.mjs';
import {roomState,journalState,roots} from './accounts.mjs';

const so=readFileSync(new URL('../../secrets/sbf/divine_ledger.so',import.meta.url));
checkBinary(so);
console.log('SBF bytes',so.length,'sha256',hash(so).toString('hex'));
const vm=new FixtureVM();
vm.addProgram(program,so);
const players=[1,2,3,4].map(n=>Keypair.fromSeed(hash('in-memory-seat-'+n)).publicKey);
const put=(p,data,owner=TOKEN_PROGRAM_ID,lamports=10_000_000)=>vm.setAccount(p,{owner,data,executable:false,lamports});
for(const p of [treasury,...players])put(p,Buffer.alloc(0),SystemProgram.programId,1_000_000_000);
const m=Buffer.alloc(MintLayout.span);m[44]=6;m[45]=1;put(mint,m);
for(const p of [treasury,...players]){
  const t=Buffer.alloc(AccountLayout.span);
  mint.toBuffer().copy(t);p.toBuffer().copy(t,32);t[108]=1;
  t.writeBigUInt64LE(p===treasury?0n:20_000_000n,64);put(ata(p),t);
}
const balance=p=>Number(AccountLayout.decode(vm.getAccount(ata(p)).data).amount);
function execute(instruction,pass=true,payer=treasury) {
  const tx=new Transaction({feePayer:payer,recentBlockhash:vm.latestBlockhash()}).add(instruction);
  const res=vm.sendTransaction(tx);
  if(res instanceof FailedTransactionMetadata){
    if(pass)throw Error(res.err().toString()+' '+res.meta().logs().slice(-5).join(' '));
  } else assert.ok(pass,'unexpected success');
}
function changed(p,f){
  const acc=vm.getAccount(p),b=Buffer.from(acc.data);f(b);
  vm.setAccount(p,{...acc,data:b});
}
for (const mode of ['solana','simulated']) {
  const q={mode,id:hash('local-test-'+mode).toString('hex'),players:players.map(String)};
  const {room,log}=addresses(q);
  const read=()=>roomState(vm.getAccount(room),q);
  const journal=()=>journalState(vm.getAccount(log),q);
  execute(open(q));execute(open(q),false);
  assert.deepEqual(read().received,[0,0,0,0]);
  assert.equal(journal().root,roots(q,[])[0]);
  const quote={...q,amount:2_000_000,seat:0,until:60};
  if(mode==='solana'){
    const bad=deposit(quote);bad.data.writeBigInt64LE(-1n,bad.data.length-8);
    execute(bad,false,players[0]);
    for(const [seat,p] of players.entries()){
      execute(deposit({...quote,seat}),true,p);
      execute(deposit({...quote,seat}),false,p);
      assert.equal(balance(p),18_000_000);
    }
    assert.equal(balance(treasury),8_000_000);
    assert.deepEqual(read().received,[2_000_000,2_000_000,2_000_000,2_000_000]);
  }else{
    const fake=deposit({...quote,mode:'solana'});
    fake.keys[2].pubkey=room;
    execute(fake,false,players[0]);
  }
  const rows=[{id:'m:ticket:1',digest:hash('join').toString('hex')}],proof=roots(q,rows);
  const append=write({...q,sequence:0,root:proof[0],rows});
  if(mode==='solana'){
    execute(append,false);
    // Stand-in for the executable account check only. write_events does not CPI.
    vm.addProgram(MAGIC_PROGRAM_ID,so);
  }
  execute(append);
  assert.equal(journal().sequence,1);
  assert.equal(journal().root,proof[1]);
  execute(append,false);
  assert.equal(journal().sequence,1);
  console.log(mode,'SBF rolling hash',proof[1]);
  const result={...q,sequence:1,root:proof[1],amounts:[3_000_000,2_000_000,1_200_000,1_000_000],
    reserve:800_000,cancelled:false};
  execute(settle(result),false);
  changed(room,b=>{b[233]=1;});
  changed(log,b=>{b.writeUInt32LE(1,109);b[113]=1;});
  execute(write({...q,sequence:1,root:proof[1],rows}),false);
  execute(settle({...result,root:proof[0]}),false);
  if(mode==='solana'){
    const wrong=settle(result);
    wrong.keys[9].pubkey=ata(players[2]);execute(wrong,false);
    assert.equal(balance(treasury),8_000_000);
    assert.equal(read().closed,false);
    execute(settle({...result,reserve:800_001}),false);
    execute(settle({...result,cancelled:true}),false);
    execute(settle({...result,cancelled:true,reserve:0,amounts:[2_000_001,1_999_999,2_000_000,2_000_000]}),false);
    assert.equal(balance(treasury),8_000_000);
    assert.deepEqual(players.map(balance),[18_000_000,18_000_000,18_000_000,18_000_000]);
  }
  const info=vm.getAccount(log);
  vm.setAccount(log,{...info,lamports:info.lamports+12_000_000});
  execute(settle(result));execute(settle(result),false);
  assert.equal(vm.getAccount(log).lamports,info.lamports);
  assert.ok(read().closed);assert.equal(read().root,proof[1]);
  assert.equal(balance(treasury),800_000);
  assert.deepEqual(players.map(balance),[21_000_000,20_000_000,19_200_000,19_000_000]);
  console.log(mode,'replay denied, verified totals',players.map(balance).join('/'),'reserve',balance(treasury));
}
// Verify an actual refund against a partially funded room with unequal armor stakes.
const q={mode:'solana',id:hash('partial-cancellation').toString('hex'),players:players.map(String)};
const {room,log}=addresses(q);
const before=players.map(balance),prior=balance(treasury);
execute(open(q));
const amounts=[2_000_000,5_000_000,0,3_000_000];
for(const [seat,amount] of amounts.entries()){
  if(amount)execute(deposit({...q,seat,amount,until:60}),true,players[seat]);
}
changed(room,b=>{b[233]=1;});
changed(log,b=>{b.writeUInt32LE(1,109);b[113]=1;});
const refund={...q,cancelled:true,sequence:0,root:roots(q,[])[0],amounts,reserve:0};
execute(settle({...refund,reserve:1,amounts:[1_999_999,5_000_000,0,3_000_000]}),false);
execute(settle({...refund,amounts:[5_000_000,2_000_000,0,3_000_000]}),false);
assert.equal(balance(treasury),prior+10_000_000);
execute(settle(refund));execute(settle(refund),false);
assert.equal(balance(treasury),prior);
assert.deepEqual(players.map(balance),before);
const cancelled=roomState(vm.getAccount(room),q);
assert.ok(cancelled.closed && cancelled.cancelled && cancelled.reserve===0);
console.log('Cancelled uneven receipts returned in full once. Seat swap and retained reserve rejected.');
