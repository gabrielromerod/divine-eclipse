import assert from 'node:assert/strict';
import {test} from 'node:test';
import bs58 from 'bs58';
import {explorer} from './audit-plan.mjs';
import {clientReceipts,seatReceipt,checkObserved} from './seat-receipts.mjs';

const sig=i=>bs58.encode(Buffer.alloc(64,i));
function sample(){
  const tickets=[1,2,3,4].map(sig),settlement=sig(5),terminal=sig(6);
  const ledgerUrl=explorer(terminal,true);
  const result={id:'m1',mode:'solana',state:'Settled',payouts:{a:1,b:2,c:3,d:0},platformReserve:8_000_000-6};
  const proofs=new Map(),payments=[],linked=[];
  const users=Object.keys(result.payouts).map((wallet,i)=>{
    const ticket=tickets[i],transferId=i===3?'':'m1:payout:'+wallet;
    if(transferId)linked.push({wallet,transferId,signature:settlement});
    payments.push({wallet,signature:ticket});
    proofs.set(wallet,{status:'confirmed',anchored:true,pendingAmount:0,reason:'',ledgerUrl,
      proofs:[{operation:'return',signature:terminal}],ticket,ticketUrl:explorer(ticket),
      settlement,settlementUrl:explorer(settlement),transferId,payout:transferId?settlement:'',
      payoutUrl:transferId?explorer(settlement):''});
    return {id:'m1',result:structuredClone(result),url:'/matches/m1',wallet,api:async(path,...args)=>{
      assert.deepEqual(args,[]);
      if(path==='/matches/m1/proof')return proofs.get(wallet);
      assert.equal(path,'/matches/m1/settlement');return result;
    }};
  });
  return {users,result,tickets,proofs,db:{receipt:result,proof:{ledgerUrl,settlement},linked,payments}};
}

test('each seat sees the same atomic settlement and only its own ticket and payout',async()=>{
  const {users,tickets,db,proofs}=sample();
  const observed=await clientReceipts(users,tickets);
  assert.equal(observed.length,4);
  users.forEach((u,i)=>checkObserved(observed[i],db,u.wallet));
  assert.equal(observed[3].payout,'');
  assert.throws(()=>checkObserved(observed[0],db,'b'));
  for(const edit of [
    {status:'delayed'},{anchored:false},{pendingAmount:1},{ticket:tickets[0]},{ticketUrl:explorer(tickets[1])},
    {transferId:'m1:payout:a'},{ledgerUrl:explorer(sig(6))},{payout:sig(9)},{payoutUrl:'wrong'},
    {settlementUrl:'wrong'},{proofs:[]}]){
    const changed={...proofs.get('c'),...edit};
    assert.throws(()=>seatReceipt(db.receipt,changed,'c',tickets[2]));
  }
});

test('only poll pending reads, stop on hold, and reject a different result from one client',async()=>{
  const {users,tickets,proofs}=sample();
  const confirmed=proofs.get('a');
  proofs.set('a',{status:'delayed'});
  const waits=[];
  await clientReceipts(users,tickets,ms=>{
    waits.push(ms);
    if(waits.length===3)proofs.set('a',confirmed);
  });
  assert.deepEqual(waits,[500,1000,2000]);
  proofs.set('a',{status:'held'});
  await assert.rejects(()=>clientReceipts(users,tickets,()=>assert.fail()),/CLIENT_SETTLEMENT_UNCONFIRMED/);
  proofs.set('a',confirmed);
  users[2].result.payouts.c++;
  await assert.rejects(()=>clientReceipts(users,tickets));
});
