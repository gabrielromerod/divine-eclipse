// Bind the separately recorded lab results to the SQLite export. All calls are local or read only.
import assert from 'node:assert/strict';
import {extract} from './audit-db.mjs';
import {verifyRun} from './verify-run.mjs';
import {checkObserved} from './seat-receipts.mjs';

export function compareLab(result,db,clients,bot,level){
  assert.equal(db.mode,'solana');assert.equal(result.mode,db.mode);
  assert.equal(db.room.difficulty,level);
  assert.ok(db.room.players.every(p=>p.bot===bot&&p.stake===0&&p.paid));
  for(const field of ['modeKey','status','ledger','balances','receipt'])assert.deepEqual(result[field],db[field]);
  for(const [key,value] of Object.entries(db.room)){
    if(key!=='players')assert.deepEqual(result.room[key],value);
  }
  assert.equal(result.room.players.length,4);
  for(const [i,seat] of db.room.players.entries())
    for(const [key,value] of Object.entries(seat))assert.deepEqual(result.room.players[i][key],value);
  const by=key=>rows=>[...rows].sort((a,b)=>a[key].localeCompare(b[key]));
  assert.deepEqual(by('wallet')(result.linked),by('wallet')(db.linked));
  for(const [key,value] of Object.entries(db.proof)){
    if(key==='proofs')assert.deepEqual(by('operation')(result.proof.proofs),by('operation')(value));
    else assert.deepEqual(result.proof[key],value);
  }
  if(bot){assert.equal(clients,null);return;}
  assert.equal(clients.clients.length,4);
  assert.equal(clients.tickets.length,4);
  assert.equal(clients.observed.length,4);
  assert.equal(new Set(clients.clients.map(c=>c.seat)).size,4);
  for(const [i,c] of clients.clients.entries()){
    const seat=db.room.players[c.seat];
    assert.equal(db.payments.find(p=>p.wallet===seat.wallet).signature,clients.tickets[i]);
    checkObserved(clients.observed[i],db,seat.wallet);
    assert.equal(c.observedLedgerEvents,db.ledger.length);assert.equal(c.resumes,i===0?2:1);
    assert.ok(c.frames>0&&c.steps>0&&c.orders>0);
  }
}

export async function verifyLab(result,path,clients,bot,level){
  const db=extract(path,'m1');
  compareLab(result,db,clients,bot,level);
  return {result:db,verification:await verifyRun(db)};
}
