// The client-facing read path must agree with the WebSocket finish and the exported database.
import assert from 'node:assert/strict';
import {setTimeout as delay} from 'node:timers/promises';
import {explorer} from './audit-plan.mjs';

export function seatReceipt(result,proof,wallet,ticket){
  const units=result.payouts[wallet];
  assert.equal(result.mode,'solana');assert.equal(result.state,'Settled');
  assert.ok(Number.isSafeInteger(units)&&units>=0);
  assert.equal(proof.status,'confirmed');assert.equal(proof.anchored,true);
  assert.equal(proof.pendingAmount,0);assert.equal(proof.reason,'');
  assert.equal(proof.ticket,ticket);assert.equal(proof.ticketUrl,explorer(ticket));
  assert.equal(proof.settlementUrl,explorer(proof.settlement));
  assert.notEqual(ticket,proof.settlement);
  const returns=proof.proofs.filter(p=>p.operation==='return');
  assert.equal(returns.length,1);
  assert.equal(proof.ledgerUrl,explorer(returns[0].signature,true));
  assert.equal(proof.transferId,units?result.id+':payout:'+wallet:'');
  assert.equal(proof.payout,units?proof.settlement:'');
  assert.equal(proof.payoutUrl,units?proof.settlementUrl:'');
  return {units,ledger:proof.ledgerUrl,ticket:proof.ticket,settlement:proof.settlement,
    transferId:proof.transferId,payout:proof.payout};
}

export async function clientReceipts(users,tickets,wait=delay){
  assert.equal(users.length,4);
  assert.equal(new Set(tickets).size,4);
  const read=p=>p.api(p.url+'/proof');
  const first=users[0];
  let interval=500;
  const deadline=Date.now()+930_000;
  for(;;){
    const p=await read(first);
    if(p.status==='confirmed')break;
    if(p.status==='held'||p.status==='unfunded'||Date.now()>=deadline)
      throw Error('CLIENT_SETTLEMENT_UNCONFIRMED');
    await wait(interval);
    interval=Math.min(5000,interval*2);
  }
  const observed=[];
  for(const [i,u] of users.entries()){
    const result=await u.api(u.url+'/settlement');
    assert.equal(result.id,u.id);
    for(const key of ['id','mode','state','standings','rows','payouts','platformReserve'])
      assert.deepEqual(result[key],u.result[key]);
    observed.push(seatReceipt(result,await read(u),u.wallet,tickets[i]));
  }
  assert.equal(new Set(observed.map(r=>r.settlement)).size,1);
  assert.equal(new Set(observed.map(r=>r.ledger)).size,1);
  return observed;
}

export function checkObserved(observed,db,wallet){
  const payout=db.linked.find(t=>t.wallet===wallet);
  const payment=db.payments.find(t=>t.wallet===wallet);
  assert.deepEqual(observed,{units:db.receipt.payouts[wallet],ledger:db.proof.ledgerUrl,
    ticket:payment.signature,settlement:db.proof.settlement,transferId:payout?.transferId??'',
    payout:payout?.signature??''});
}
