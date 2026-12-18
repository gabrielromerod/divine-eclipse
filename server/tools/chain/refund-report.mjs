// Independent partial-funding check. An incomplete match must never enter the 20 completed slots.
import assert from 'node:assert/strict';
import {DatabaseSync} from 'node:sqlite';
import {digest} from './audit-book.mjs';
import {roots} from './accounts.mjs';
import {explorer} from './audit-plan.mjs';

export function refundReport(path,players,ledger,snapshots,tickets,trace){
  const amounts=[3_000_000,2_000_000,0,0];
  const count=op=>trace.filter(t=>t.event==='applied'&&t.op===op).length;
  assert.equal(count('deposit'),2);
  for(const op of ['open','delegate','return','settle'])assert.equal(count(op),1);
  assert.equal(count('checkpoint'),0);
  for(const e of ['defer-second','lost-response'])assert.equal(trace.filter(t=>t.event===e).length,1);
  assert.equal(trace.filter(t=>t.event==='rejected').length,0);
  const db=new DatabaseSync(path,{readOnly:true,allowExtension:false});
  try{
    db.exec('PRAGMA trusted_schema=OFF; BEGIN');
    const all=sql=>db.prepare(sql).all();
    const one=sql=>{const r=all(sql);assert.equal(r.length,1);return r[0];};
    const {id,room_key,anchor_root,anchor_seq,status}=one('SELECT * FROM chain_rooms');
    assert.equal(status,'confirmed');
    assert.equal(one('PRAGMA integrity_check').integrity_check,'ok');
    assert.equal(all('SELECT * FROM chain_alerts').length,0);
    const {state,pot,reserve}=one('SELECT * FROM matches');
    assert.equal(state,'Cancelled');assert.equal(reserve,0);assert.equal(pot,5_000_000);
    const payments=all('SELECT wallet,signature,amount FROM chain_payments');
    const transfers=all('SELECT * FROM chain_transfers');
    const seats=all('SELECT * FROM match_players');
    assert.equal(payments.length,2);assert.equal(transfers.length,2);assert.equal(seats.length,4);
    const jobs=all("SELECT * FROM chain_jobs WHERE state='complete'");
    const signature=k=>jobs.find(j=>j.kind===k).signature;
    const settlement=signature('settle');
    const final=JSON.parse(jobs.find(j=>j.kind==='settle').body);
    assert.ok(final.cancelled);assert.equal(final.reserve,0);assert.deepEqual(final.amounts,amounts);
    assert.equal(all("SELECT * FROM chain_jobs WHERE kind='settle'").length,1);
    const payouts=Object.fromEntries(players.slice(0,2).map((p,i)=>[p,amounts[i]]));
    for(const [i,w] of players.entries()){
      const {proof,result}=snapshots[i];
      assert.equal(result.id,id);assert.equal(result.mode,'solana');assert.equal(result.state,state);
      assert.deepEqual(result.payouts,payouts);assert.equal(result.platformReserve,0);
      assert.deepEqual(result.standings,[]);
      assert.equal(proof.pendingAmount,0);assert.ok(proof.anchored&&proof.status==='confirmed');
      assert.equal(proof.ticket,tickets[i]??'');
      assert.equal(proof.ticketUrl,i<2?explorer(tickets[i]):'');
      assert.equal(proof.ledgerUrl,explorer(signature('return'),true));
      assert.equal(proof.settlement,settlement);assert.equal(proof.settlementUrl,explorer(settlement));
      assert.equal(proof.payout,i<2?settlement:'');
      assert.equal(proof.payoutUrl,i<2?proof.settlementUrl:'');
      assert.equal(proof.transferId,i<2?id+':payout:'+w:'');
      const t=transfers.find(t=>t.wallet===w),pay=payments.find(t=>t.wallet===w);
      const seat=seats.find(s=>s.wallet===w);
      assert.equal(seat.place,0);assert.equal(seat.payout,amounts[i]);
      if(i>=2){assert.ok(!pay&&!t);continue;}
      assert.equal(pay.signature,tickets[i]);assert.equal(pay.amount,amounts[i]);
      assert.equal(t.signature,settlement);assert.equal(t.transfer_id,proof.transferId);
      assert.equal(t.status,'paid');assert.equal(t.amount,pay.amount);
    }
    const events=ledger.map(e=>e.type);
    assert.deepEqual(events,['join','cancel','late_refund']);
    assert.equal(ledger[2].eventId,id+':refund:'+players[1]);
    const rows=ledger.map(digest);
    const expected=roots({id:room_key,mode:'solana',players},rows).at(-1);
    assert.equal(anchor_root,expected);assert.equal(final.root,expected);
    assert.equal(anchor_seq,rows.length);
    const witnesses=all('SELECT * FROM ledger_witness ORDER BY seq');
    assert.deepEqual(witnesses.map(r=>({id:r.event_id,digest:r.digest})),rows);
    const balances=all('SELECT * FROM ledger_balances');
    assert.ok(balances.length>0&&balances.every(r=>r.balance===0));
    return {scope:'Cancelled offline VM match. Two disposable signatures, alternate authority, no broadcast or acceptance credit.',
      deadlineSeconds:60,initiallyRecognized:[3_000_000,0,0,0],received:amounts,refunds:amounts,reserve,
      events,root:expected,clientReceipts:snapshots.length,accounts:balances.length,residue:0,
      payments:payments.length,transfers:transfers.length,settlements:1,lostSettlementReplies:1};
  }finally{db.close();}
}
