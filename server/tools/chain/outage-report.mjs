import {DatabaseSync} from 'node:sqlite';
import assert from 'node:assert/strict';
import {roots} from './accounts.mjs';

export function outageReport({database,trace,confirmed,unavailable,players,result,ledger,before,cfg,realtime}){
  const db=new DatabaseSync(database,{readOnly:true});
  const select=q=>db.prepare(q).all();
  const jobs=select('SELECT * FROM chain_jobs ORDER BY rowid');
  const [room]=select('SELECT * FROM chain_rooms');
  const checkpoints=select('SELECT number,elapsed,events FROM chain_checkpoints ORDER BY number');
  const witness=select('SELECT seq,event_id AS id,digest FROM ledger_witness ORDER BY seq');
  assert.equal(select('SELECT * FROM chain_transfers').length,0);
  assert.equal(select('SELECT * FROM match_players').length,4);
  assert.equal(select('SELECT * FROM chain_alerts').length,0);
  assert.equal(select('SELECT * FROM ledger_balances WHERE balance<>0').length,0);
  db.close();
  const applied=trace.filter(r=>r.event==='applied');
  assert.ok(trace.every(r=>r.event!=='rejected'));
  assert.equal(trace.filter(r=>r.event==='lost-response').length,1);
  assert.equal(applied.filter(r=>r.op==='settle').length,1);
  assert.ok(jobs.every(j=>j.state==='complete'&&!j.wire&&j.signature.startsWith('offline:')));
  assert.deepEqual(jobs.map(j=>j.kind),applied.map(r=>r.op));
  assert.equal(jobs.length,new Set(jobs.map(j=>j.signature)).size);
  assert.equal(confirmed.status,'confirmed');
  assert.ok(confirmed.ledgerUrl&&confirmed.settlementUrl&&!confirmed.payout&&!confirmed.ticket&&!confirmed.pendingAmount);
  assert.equal(room.status,'confirmed');
  assert.equal(room.anchor_seq,ledger.length);
  assert.equal(witness.length,ledger.length);
  assert.deepEqual(witness.map(r=>r.id),ledger.map(r=>r.eventId));
  const rows=jobs.filter(j=>j.kind==='write').flatMap(j=>JSON.parse(j.body).rows);
  assert.deepEqual(rows.map(r=>[r.id,r.digest]),witness.map(r=>[r.id,r.digest]));
  const digests=roots(JSON.parse(jobs[0].body),rows);
  assert.equal(room.anchor_root,digests.at(-1));
  assert.ok(checkpoints.length>=cfg.preparationSeconds/cfg.checkpointSeconds);
  for(const [i,c] of checkpoints.entries()){
    assert.equal(c.elapsed,(i+1)*cfg.checkpointSeconds);
    const job=jobs.find(j=>j.op_id==='checkpoint:'+(i+1));
    assert.equal(JSON.parse(job.body).root,digests[c.events]);
    assert.ok(job.base_signature.startsWith('offline-base:'));
  }
  const sums=new Map();
  for(const row of ledger)for(const {from,to,amount} of row.entries){
    assert.ok(Number.isSafeInteger(amount)&&amount>0);
    sums.set(from,(sums.get(from)||0)-amount);sums.set(to,(sums.get(to)||0)+amount);
  }
  assert.ok([...sums.values()].every(n=>n===0));
  assert.equal(ledger.filter(e=>e.type==='settle_payout').length,1);
  assert.equal(ledger.filter(e=>e.type==='join').length,4);
  for(const [i,p] of players.entries()){
    assert.deepEqual(p.errors,[]);
    assert.equal(before[i],20_000_000-cfg.ticket+(result.payouts[p.wallet]??0));
    for(const e of ledger)assert.equal(p.events.get(e.seq),e.eventId);
  }
  const paid=Object.values(result.payouts).reduce((s,v)=>s+v,0);
  assert.equal(paid+result.platformReserve,4*cfg.ticket);
  return {
    scope:'Offline test only. Release API, private HTTP/WS, simulated wallets, two local VMs. No Devnet, signatures, tokens or acceptance credit.',
    clock:realtime?'system with one reconnect':'manual phase advance and three operator eliminations',
    events:ledger.length,checkpoints,root:room.anchor_root,clients:players.map(p=>p.report()),
    beforeRecovery:{status:unavailable.status,reason:unavailable.reason,anchored:false,pendingAmount:0},
    afterRecovery:{verifiedInFixture:true,tokensMoved:0,settlementRetriesApplied:0,balancesUnchanged:true},
    attemptsWhileDown:trace.filter(r=>r.event==='unavailable').length,lostReplies:1,
    instructions:applied.map(x=>x.op),accounts:sums.size,residual:0,paid,reserve:result.platformReserve,
  };
}
