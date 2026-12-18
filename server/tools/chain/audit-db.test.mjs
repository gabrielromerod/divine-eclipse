// Build only the public evidence projection in an in-memory database. No session or key tables.
import {DatabaseSync} from 'node:sqlite';
import assert from 'node:assert/strict';
import bs58 from 'bs58';
import {hash} from './layout.mjs';
import {plan} from './audit-plan.mjs';
import {fromDb} from './audit-db.mjs';
import {compareLab} from './verify-lab.mjs';
import {select} from './audit-phone.mjs';

export function checkDatabase(r){
  const db=new DatabaseSync(':memory:');
  function table(name,fields,rows){
    const args=fields.split(',').map(()=>'?').join(',');
    db.exec('CREATE TABLE '+name+'('+fields+')');
    const put=db.prepare('INSERT INTO '+name+' VALUES('+args+')');
    for(const row of rows)put.run(...row);
  }
  const a=plan(r),{room,receipt,ledger,proof}=r,{id,mode,players}=room;
  const champ=players.map((_,i)=>['Athena','Anubis','Inti','Amaterasu'][i]);
  const order=players.map(p=>receipt.rows.find(row=>row.wallet===p.wallet)?.place??0);
  const out=players.filter(p=>p.abandoned).map(p=>p.wallet);
  const snap={Id:id,Mode:mode,Roster:a.q.players,Champions:champ,Payouts:receipt.payouts,
    Pieces:players.map(p=>[p.stake,0,0]),Places:Object.fromEntries(receipt.rows.map(row=>[row.wallet,row.place])),
    Bots:players.filter(p=>p.bot).map(p=>p.wallet),Paid:a.q.players,Out:out,Reserve:a.reserve,Standings:receipt.standings,
    CheckpointTimes:r.checkpoints.map(c=>c.elapsed),CheckpointEvents:r.checkpoints.map(c=>c.sequence)};
  table('chain_rooms','id,room_key,mode,status,room_address,ledger_address,anchor_seq,anchor_root',
    [[id,r.modeKey,mode,'confirmed',proof.roomAddress,proof.ledgerAddress,a.events.length,a.roots.at(-1)]]);
  table('matches','id,state,pot,reserve,ended_at',[[id,'Settled',a.incoming.reduce((v,b)=>v+b),a.reserve,160]]);
  table('room_snapshots','id,snapshot,mode,state',[[id,JSON.stringify(snap),mode,'Settled']]);
  table('room_modes','id,mode,difficulty',[[id,mode,'hard']]);
  table('match_players','match_id,wallet,champion,pantheon,place,payout,stake',
    players.map(({wallet,stake},i)=>[id,wallet,champ[i],'fixture',order[i],a.due[i],stake]));
  table('ledger_witness','match_id,seq,event_id,digest',a.events.map((e,i)=>[id,i+1,e.id,e.digest]));
  table('ledger_events','match_id,seq,event_id,type,entries,recorded_at',
    ledger.map(e=>[id,e.seq,e.eventId,e.type,JSON.stringify(e.entries.map(
      ({from:From,to:To,amount:Amount})=>({From,To,Amount}))),155]));
  table('ledger_balances','match_id,account,balance',Object.entries(r.balances).map(([k,v])=>[id,k,v]));
  table('chain_transfers','match_id,wallet,amount,status,signature,transfer_id',
    r.linked.map(t=>[id,t.wallet,t.amount,t.status,t.signature,t.transferId]));
  table('chain_checkpoints','match_id,number,elapsed,events',r.checkpoints.map(c=>[id,c.index,c.elapsed,c.sequence]));
  table('chain_payments','match_id,signature,wallet,amount',r.payments.map(t=>[id,t.signature,t.wallet,t.amount]));
  const jobs=a.jobs.map(({proof:p,request:q})=>[id,p.operation,q.op,'complete',p.signature,p.baseSignature,JSON.stringify(q)]);
  for(let i=0;i<a.events.length;i+=4){
    const sig=bs58.encode(Buffer.concat([hash('batch'+i),hash(String(i))]));
    jobs.push([id,'write:'+i,'write','complete',sig,'',JSON.stringify({...a.q,op:'write',sequence:i,
      root:a.roots[i],rows:a.events.slice(i,i+4)})]);
  }
  table('chain_jobs','match_id,op_id,kind,state,signature,base_signature,body',jobs);
  table('chain_attempts','match_id,op_id,status,signature',jobs.flatMap(j=>[
    [id,j[1],'complete',j[4]],...j[5]?[[id,j[1]+':base','landed',j[5]]]:[]]));
  const record=fromDb(db,id);
  assert.deepEqual(plan(record),a);
  const [phone,web]=a.q.players;
  select(out.length?'D05':a.sim?'D03':'D01',record,phone,web);
  assert.throws(()=>select(a.sim?'D01':'D03',record,phone,web));
  if(!a.sim)assert.throws(()=>compareLab(record,record,null,true,'hard'));
  const alterations=[
    "DELETE FROM chain_attempts WHERE op_id='return:base'", "UPDATE chain_rooms SET anchor_root='bad'",
    "UPDATE ledger_witness SET digest='wrong' WHERE seq=2","UPDATE chain_checkpoints SET events=events+1",
    "DELETE FROM chain_jobs WHERE op_id='write:0'", "UPDATE match_players SET stake=stake+1000000",
    "UPDATE matches SET pot=pot-1", "UPDATE chain_jobs SET state='pending' WHERE kind='settle'",
    "UPDATE chain_jobs SET body=json_set(body,'$.sequence',1) WHERE kind='settle'"];
  if(out.length)alterations.push(
    "UPDATE match_players SET place=4 WHERE place=0",
    "UPDATE room_snapshots SET snapshot=json_set(snapshot,'$.Out',json('[]'))",
    "UPDATE room_snapshots SET snapshot=json_set(snapshot,'$.Standings[0]','unexpected')"
  );
  for(const sql of alterations){
    db.exec('SAVEPOINT bad');db.exec(sql);
    assert.throws(()=>fromDb(db,id));db.exec('ROLLBACK TO bad;RELEASE bad');
  }
  db.close();
  console.log(mode,id,'SQLite projection checked and',alterations.length,'corrupted copies rejected.');
}
