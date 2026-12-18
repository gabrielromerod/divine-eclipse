// Export economic evidence from a consistent read transaction, excluding sessions, wire data and logs.
import {DatabaseSync} from 'node:sqlite';
import assert from 'node:assert/strict';
import {digest} from './audit-book.mjs';
import {explorer,plan} from './audit-plan.mjs';

export function fromDb(db,id){
  assert.ok(/^m[1-9][0-9]*$/.test(id));
  const rows=sql=>db.prepare(sql).all(id).map(r=>({...r}));
  const one=sql=>{const a=rows(sql);assert.equal(a.length,1);return a[0];};
  const {mode,room_key:modeKey,status,room_address:roomAddress,ledger_address:ledgerAddress,
    anchor_seq,anchor_root}=one('SELECT * FROM chain_rooms WHERE id=?');
  const {state,pot,reserve,ended_at:endedAt}=one('SELECT * FROM matches WHERE id=?');
  const sr=one('SELECT snapshot,mode,state FROM room_snapshots WHERE id=?');
  const snap=JSON.parse(sr.snapshot);
  assert.equal(snap.Id,id);assert.equal(sr.mode,mode);assert.equal(sr.state,state);assert.equal(snap.Mode,mode);
  const lobby=one('SELECT mode,difficulty FROM room_modes WHERE id=?');assert.equal(lobby.mode,mode);
  const seats=rows('SELECT wallet,champion,pantheon,place,payout,stake FROM match_players WHERE match_id=?');
  assert.equal(seats.length,4);
  assert.equal(snap.Out.length,new Set(snap.Out).size);
  assert.ok(snap.Out.every(w=>snap.Roster.includes(w)));
  assert.deepEqual(new Set(Object.keys(snap.Places)),new Set(snap.Standings));
  const players=snap.Roster.map((wallet,i)=>{
    const seat=seats.find(p=>p.wallet===wallet);
    assert.equal(seat.champion,snap.Champions[i]);assert.equal(seat.payout,snap.Payouts[wallet]);
    assert.equal(seat.stake,snap.Pieces[i].reduce((a,b)=>a+b,0));assert.equal(seat.place,snap.Out.includes(wallet)?0:snap.Places[wallet]);
    return {wallet,champion:seat.champion,pantheon:seat.pantheon,bot:snap.Bots.includes(wallet),
      stake:seat.stake,paid:snap.Paid.includes(wallet),abandoned:snap.Out.includes(wallet)};
  });
  const room={id,mode,state,difficulty:lobby.difficulty,players};
  assert.equal(reserve,snap.Reserve);assert.equal(pot,seats.reduce((total,p)=>total+p.payout,reserve));
  const receipt={id,mode,state,endedAt,standings:snap.Standings,payouts:snap.Payouts,platformReserve:reserve,
    rows:snap.Standings.map(wallet=>{
      const {stake,...row}=seats.find(p=>p.wallet===wallet);
      return row;
    })};
  const witness=rows('SELECT seq,event_id,digest FROM ledger_witness WHERE match_id=? ORDER BY seq');
  const ledger=rows('SELECT * FROM ledger_events WHERE match_id=? ORDER BY seq').map((e,i)=>{
    const entries=JSON.parse(e.entries).map(({From:from,To:to,Amount:amount})=>({from,to,amount}));
    const row={seq:e.seq,eventId:e.event_id,recordedAt:e.recorded_at,type:e.type,entries};
    assert.deepEqual(witness[i],{seq:row.seq,event_id:row.eventId,digest:digest(row).digest});
    return row;
  });
  assert.equal(witness.length,ledger.length);
  const balances=Object.fromEntries(rows('SELECT account,balance FROM ledger_balances WHERE match_id=?')
    .map(r=>[r.account,r.balance]));
  const linked=rows('SELECT wallet,amount,status,signature,transfer_id AS transferId FROM chain_transfers WHERE match_id=?');
  const checkpoints=rows('SELECT number,elapsed,events FROM chain_checkpoints WHERE match_id=? ORDER BY number')
    .map(p=>({index:p.number,elapsed:p.elapsed,sequence:p.events}));
  assert.deepEqual(checkpoints.map(c=>c.elapsed),snap.CheckpointTimes);
  assert.deepEqual(checkpoints.map(c=>c.sequence),snap.CheckpointEvents);
  const jobs=rows('SELECT op_id,kind,state,signature,base_signature,body FROM chain_jobs WHERE match_id=? ORDER BY rowid');
  const attempts=rows('SELECT op_id,status,signature FROM chain_attempts WHERE match_id=?');
  const had=(op,sig,s)=>attempts.some(a=>a.op_id===op&&a.signature===sig&&a.status===s);
  for(const j of jobs){
    assert.equal(j.state,'complete');assert.ok(had(j.op_id,j.signature,'complete'));
    if(j.base_signature)assert.ok(had(j.op_id+':base',j.base_signature,'landed'));
    j.args=JSON.parse(j.body);
    assert.equal(j.args.op,j.kind);assert.equal(j.args.mode,mode);assert.equal(j.args.id,modeKey);
    assert.deepEqual(j.args.players,snap.Roster);
  }
  const payments=rows('SELECT signature,wallet,amount FROM chain_payments WHERE match_id=?').map(p=>{
    const j=jobs.find(j=>j.kind==='deposit'&&j.signature===p.signature);
    assert.equal(j.args.seat,snap.Roster.indexOf(p.wallet));return {...p,until:j.args.until};
  });
  const proofs=jobs.filter(j=>j.kind!=='write').map(j=>({
    operation:j.op_id,signature:j.signature,url:explorer(j.signature,['return','checkpoint'].includes(j.kind)),
    baseSignature:j.base_signature,baseUrl:j.base_signature?explorer(j.base_signature):''}));
  const fin=proofs.find(p=>p.operation==='settle');
  const proof={status,anchored:status==='confirmed',roomAddress,ledgerAddress,proofs,
    settlement:fin.signature,settlementUrl:fin.url,ledgerUrl:proofs.find(p=>p.operation==='return').url};
  const report={mode,modeKey,status,room,ledger,receipt,balances,proof,payments,checkpoints,linked};
  const audit=plan(report);
  assert.equal(anchor_seq,audit.events.length);assert.equal(anchor_root,audit.roots.at(-1));
  let cursor=0;
  for(const {args,op_id} of jobs.filter(j=>j.kind==='write')){
    assert.equal(op_id,'write:'+cursor);assert.equal(args.sequence,cursor);assert.equal(args.root,audit.roots[cursor]);
    assert.ok(args.rows.length>0&&args.rows.length<=4);
    assert.deepEqual(args.rows,audit.events.slice(cursor,cursor+args.rows.length));cursor+=args.rows.length;
  }
  assert.equal(cursor,audit.events.length);
  for(const {proof:p,request} of audit.jobs){
    const args=jobs.find(j=>j.op_id===p.operation).args;
    for(const [key,value] of Object.entries(request))assert.deepEqual(args[key],value);
  }
  return report;
}

export function extract(path,id){
  const db=new DatabaseSync(path,{readOnly:true,allowExtension:false});
  try{
    db.exec('PRAGMA trusted_schema=OFF;PRAGMA query_only=ON;BEGIN');
    assert.equal(db.prepare('SELECT MAX(version) AS version FROM schema_versions').get().version,6);
    return fromDb(db,id);
  }finally{db.close();}
}
