// Inspect only the scratch database in a four-client VM exercise. No raw keys, addresses or wires in evidence.
import {DatabaseSync} from 'node:sqlite';
import {createHash} from 'node:crypto';
import assert from 'node:assert/strict';
import {until} from '../online/network.mjs';

const digest=value=>createHash('sha256').update(JSON.stringify(value)).digest('hex');

function snapshot(path){
  const db=new DatabaseSync(path,{readOnly:true,allowExtension:false});
  const query=sql=>db.prepare(sql).all();
  try{
    db.exec('PRAGMA trusted_schema=OFF; BEGIN');
    const rows=query('SELECT state,snapshot,recovery FROM room_snapshots');
    assert.equal(rows.length,1);
    const {state,snapshot,recovery}=rows[0];
    const data=JSON.parse(snapshot);
    const members=data.Roster.map(w=>data.Remaining[w]??null);
    const tickets=query('SELECT signature,amount,wallet FROM chain_payments ORDER BY signature');
    assert.equal(tickets.length,4);
    assert.equal(new Set(tickets.map(t=>t.wallet)).size,4);
    const events=query('SELECT seq,digest,event_id FROM ledger_witness ORDER BY seq');
    const settlement=query("SELECT signature,state FROM chain_jobs WHERE kind='settle'");
    const paid=query("SELECT transfer_id FROM chain_transfers WHERE status='paid'");
    const transfers=query("SELECT transfer_id,wallet,amount FROM chain_transfers ORDER BY transfer_id");
    assert.equal(query('SELECT count(*) AS n FROM chain_alerts')[0].n,0);
    return {state,recovery,members,steps:data.Steps,clock:data.Now,expired:data.Out.length,
      ticketFingerprint:digest(tickets),events:events.length,journalFingerprint:digest(events),
      transferFingerprint:digest(transfers),paid:paid.length,queued:transfers.length,
      settlementFingerprint:digest(settlement.map(s=>s.signature)),job:settlement[0]?.state??null};
  }finally{db.close();}
}

function same(before,after){
  for(const k of ['ticketFingerprint','journalFingerprint','transferFingerprint','settlementFingerprint',
      'clock','expired','state','events','queued'])assert.equal(after[k],before[k],k);
}

export async function freezeOne(database){
  await until(()=>snapshot(database).members[0]===60,'First seat was not detached');
}

export async function combatCrash(host,users,decide){
  const before=await host.restart(snapshot);
  assert.equal(before.state,'Combat');
  assert.equal(before.queued,0);
  assert.deepEqual(before.members,[58,null,null,null]);
  await until(()=>users.every(u=>u.ws.readyState===3),'Old connections still active');
  const room=await users[0].api(users[0].url);
  assert.equal(room.state,'Combat');
  const after=snapshot(host.database);
  same(before,after);
  assert.equal(after.recovery,'restored');
  assert.deepEqual(after.members,[58,60,60,60]);
  const frames=users.map(u=>u.frames);
  for(const u of users)await u.resume(decide);
  await until(()=>users.every((u,i)=>u.frames>frames[i]&&u.joins===2),'No frames after return');
  const resumed=snapshot(host.database);
  assert.ok(resumed.members.every(m=>m===null));
  assert.equal(resumed.expired,0);
  console.log('Combat restored, one frozen deadline and three fresh leases');
  return {phase:'Combat',before,after,resumes:users.map(u=>u.joins)};
}

export async function settlementCrash(host,client){
  await until(host.lost,'No lost VM settlement response',155);
  const before=await host.restart(snapshot);
  assert.equal(before.state,'Settled');
  assert.equal(before.job,'signed');
  assert.equal(before.paid,0);assert.ok(before.queued>0);
  await until(async()=>{
    const reply=await client.api(client.url+'/proof');
    assert.notEqual(reply.status,'held');
    return reply.status==='confirmed'&&reply.anchored;
  },'No settlement recovery',70);
  const after=snapshot(host.database);
  same(before,after);
  assert.equal(after.job,'complete');
  assert.equal(after.paid,before.queued);
  console.log('Recovered settlement from the independent VM, all transfers reconciled');
  return {phase:'Settled',before,after};
}
