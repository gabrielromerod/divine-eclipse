// Real operator API and game clients. Private test API and VMs, no external endpoints.
import assert from 'node:assert/strict';
import {readFileSync,writeFileSync} from 'node:fs';
import {resolve,join} from 'node:path';
import {DatabaseSync} from 'node:sqlite';
import {until} from '../online/network.mjs';
import {decide} from '../online/headless.mjs';
import {cohort} from './disposable-seats.mjs';
import {offlineHost} from './disposable-host.mjs';
import {digest} from './audit-book.mjs';
import {roots} from './accounts.mjs';
import {explorer} from './audit-plan.mjs';

assert.equal(process.argv.length,4);
const out=resolve(process.argv[3]);
const {roster,enter,deposit}=cohort();
const {base,database,adapter,drive,stop}=await offlineHost(resolve(process.argv[2]),out,false,roster);
const mark=name=>writeFileSync(join(adapter,name),'test',{flag:'wx'});
const proof=u=>u.api(u.url+'/proof');
const outcome=u=>u.api(u.url+'/settlement');
const advance=seconds=>drive('clock/advance',{seconds});
const trace=()=>readFileSync(join(adapter,'trace'),'utf8').trim().split('\n').map(JSON.parse);
const applied=op=>trace().filter(r=>r.op===op&&r.event==='applied').length;
const cash=[3_000_000,2_000_000,2_000_000,2_000_000];
let clients=[];
try{
  const {cfg,users}=await enter(base);
  clients=users;
  const p=users[0],room=p.id;
  const signatures=(await Promise.all(users.map(deposit))).map(x=>x.signature);
  await until(async()=>(await p.api(p.url)).state==='Preparation','No four-seat start',45);
  for(const u of users)await u.resume(decide);
  await until(()=>users.every(u=>u.frames>12),'No game snapshots');
  await advance(cfg.preparationSeconds);
  await until(async()=>(await proof(p)).status==='delayed','Missing outage',40);
  await advance(cfg.combatEndSeconds+cfg.suddenDeathSeconds+1);
  await until(()=>users.every(c=>c.result),'Expected socket outcome');
  const before=await outcome(p);
  const provisional=roster.map(w=>before.payouts[w]);
  assert.equal(before.state,'Settled');
  assert.notDeepEqual(provisional,cash);
  for(const [i,u] of users.entries()){
    assert.deepEqual(u.result.payouts,before.payouts);
    assert.equal((await proof(u)).pendingAmount,provisional[i]);
    await u.close();
  }
  console.log('All four users saw provisional results');
  mark('wrong-checkpoint');mark('available');
  const hold=async()=>{
    await until(async()=>(await proof(p)).status==='held','Expected mismatch hold',30);
    for(const [i,u] of users.entries()){
      const r=await proof(u);
      assert.equal(r.pendingAmount,provisional[i]);assert.ok(!r.anchored&&!r.payout&&!r.settlement);
      assert.match(r.reason,/^ANCHOR_MISMATCH_/);
    }
    assert.equal(applied('settle'),0);
  };
  await hold();
  await drive('settlements/'+room+'/release',{},202);
  await hold();
  console.log('Second hold verified. No transfers after release with a persistent mismatch.');
  mark('corrected-checkpoint');
  await drive('settlements/'+room+'/cancel',{},202);
  await until(async()=>{
    const r=await proof(p);
    if(r.status==='held')throw Error('Cancellation held '+r.reason);
    return r.anchored;
  },'Confirmation missing',150);
  const final=await outcome(p);
  assert.equal(final.state,'Cancelled');assert.equal(final.platformReserve,0);
  assert.deepEqual(final.standings,[]);
  assert.deepEqual(roster.map(w=>final.payouts[w]),cash);
  const {settlement,ledgerUrl}=await proof(p);
  for(const [i,u] of users.entries()){
    assert.deepEqual(await outcome(u),final);
    const r=await proof(u);
    assert.equal(r.pendingAmount,0);assert.equal(r.ticket,signatures[i]);
    assert.equal(r.transferId,room+':payout:'+u.wallet);assert.equal(r.payout,settlement);
    assert.ok(ledgerUrl&&r.ledgerUrl===ledgerUrl&&r.payoutUrl===explorer(settlement));
    const entry=(await u.api('/me')).history.find(h=>h.id===room);
    assert.equal(entry.state,'Cancelled');assert.equal(entry.payout,cash[i]);assert.equal(entry.place,0);
  }
  assert.equal(applied('deposit'),4);assert.equal(applied('settle'),1);assert.equal(applied('return'),1);
  assert.equal(trace().filter(r=>r.event==='lost-response').length,1);
  assert.equal(trace().filter(r=>r.event==='rejected').length,0);
  const rows=(await p.api(p.url+'/ledger')).map(digest);
  const db=new DatabaseSync(database,{readOnly:true,allowExtension:false});
  const all=sql=>db.prepare(sql).all();
  const [{anchor_root,room_key,anchor_seq}]=all('SELECT * FROM chain_rooms');
  assert.equal(anchor_root,roots({mode:'solana',id:room_key,players:roster},rows).at(-1));
  assert.equal(anchor_seq,rows.length);
  const alerts=all('SELECT detail FROM chain_alerts ORDER BY id').map(a=>a.detail);
  assert.equal(alerts.length,4);assert.equal(alerts[0],alerts[2]);
  assert.equal(alerts[1],'OPERATOR_RELEASE');assert.equal(alerts[3],'OPERATOR_CANCEL');
  const transfers=all('SELECT * FROM chain_transfers');
  assert.equal(transfers.length,4);
  for(const [i,w] of roster.entries()){
    const t=transfers.find(t=>t.wallet===w);
    assert.equal(t.amount,cash[i]);assert.equal(t.status,'paid');assert.equal(t.signature,settlement);
  }
  assert.equal(all('SELECT account FROM ledger_balances WHERE balance<>0').length,0);
  const careerTotals={
    competitiveMatches:all('SELECT COALESCE(SUM(matches),0) AS n FROM player_stats')[0].n,
    profileWins:all('SELECT COALESCE(SUM(wins),0) AS n FROM profiles')[0].n,
    pantheonWins:all('SELECT COALESCE(SUM(wins),0) AS n FROM pantheons')[0].n,
    paidEarnings:all('SELECT COALESCE(SUM(total_won),0) AS n FROM player_stats')[0].n,
    rankedSeats:all('SELECT COUNT(*) AS n FROM match_players WHERE place<>0')[0].n
  };
  assert.ok(Object.values(careerTotals).every(x=>x===0));
  assert.equal(all('SELECT SUM(payout) AS amount FROM match_players')[0].amount,cash.reduce((a,b)=>a+b));
  db.close();
  writeFileSync(out,JSON.stringify({
    scope:'Disposable VMs with test signing authority and manual phase clock. No Devnet or acceptance credit.',
    provisional,alerts,settlementsBeforeResolution:0,refunds:cash,finalState:final.state,
    events:rows.length,root:anchor_root,settlements:1,reserve:0,residue:0,
    checkpoints:applied('checkpoint'),lostSettlementReplies:1,verifiedClientHistories:4,careerTotals
  },null,2)+'\n',{flag:'wx'});
  console.log('Operator cancellation verified for every client and database transfer');
}finally{
  for(const u of clients)u.ws?.close();
  await stop();
}
