// Disposable Release API exercise. No Devnet traffic or acceptance credit.
import assert from 'node:assert/strict';
import {join,resolve} from 'node:path';
import {readFileSync,writeFileSync} from 'node:fs';
import {offlineHost} from './disposable-host.mjs';
import {setTimeout as pause} from 'node:timers/promises';
import {Player,until} from '../online/network.mjs';
import {decide} from '../online/headless.mjs';
import {outageReport} from './outage-report.mjs';

assert.ok(process.argv.length===4||(process.argv.length===5&&process.argv[4]==='--realtime'));
const realtime=process.argv[4]==='--realtime';
const snapshot=resolve(process.argv[2]),out=resolve(process.argv[3]);
const {base,adapter,database,drive,stop}=await offlineHost(snapshot,out,realtime);
const players=[0,1,2,3].map(n=>new Player(base,'outage-'+n,'simulated','normal'));
const p=players[0];
const proof=()=>p.api(p.url+'/proof');
const balances=()=>Promise.all(players.map(async c=>(await c.api('/me')).balance));
try{
  const cfg=await p.api('/config');
  assert.deepEqual(cfg.modes,['simulated']);
  assert.equal(cfg.ledger,'magicblock');
  assert.equal(cfg.checkpointSeconds,30);
  for(const c of players){
    await c.login(async challenge=>'dev:'+c.wallet+':'+challenge);
    await c.api('/me/faucet',{});
    await c.queue(0);
  }
  const rooms=await Promise.all(players.map(c=>c.room()));
  assert.ok(rooms.every(m=>m.id===p.id&&m.players.every(s=>!s.bot)));
  for(const c of players){
    const list=await c.api(c.url+'/champions');
    const choice=list.champions.filter(h=>h.pantheonMine)[c.me];
    await c.api(c.url+'/pick',{champion:choice.champion});
    await c.api(c.url+'/loadout',{pieces:[0,0,0]});
    const ticket=await c.api(c.url+'/payment-intent',{});
    assert.equal(ticket.amount,cfg.ticket);
    assert.ok(!ticket.chain);
    await c.api(c.url+'/payment-confirm',{signature:'sim:'+ticket.reference});
  }
  for(const c of players)await c.resume(decide);
  await until(async()=>(await proof()).status==='delayed','No delayed proof');
  await until(()=>players.every(c=>c.frames>=20&&c.orders>1),'No combat frames');
  console.log('All seats playing during interruption');
  const restore=()=>writeFileSync(join(adapter,'available'),'ok',{flag:'wx'});
  let unavailable;
  if(!realtime){
    await drive('clock/advance',{seconds:cfg.preparationSeconds});
    for(const c of players.slice(1))await drive('matches/'+p.id+'/eliminate',{victim:c.wallet,eliminator:p.wallet});
    await drive('clock/advance',{seconds:1});
  }else{
    await until(()=>p.steps>=1000,'No second checkpoint opportunity',65);
    unavailable=await proof();
    await p.close();await pause(1700);await p.resume(decide);
    restore();
    await until(async()=>{
      const r=await proof();
      if(r.status==='held')throw Error('Probe entered hold '+r.reason);
      return r.status==='recording'&&r.proofs.some(j=>j.operation==='checkpoint:1');
    },'No mid-game recovery',100);
    console.log('Recovered the first checkpoint while still playing');
  }
  await until(()=>players.every(c=>c.result),'No automatic settlement',realtime?1250:12);
  const before=await balances();
  unavailable??=await proof();
  assert.equal(unavailable.status,'delayed');
  assert.equal(unavailable.reason,'PROGRAM_UNAVAILABLE');
  assert.ok(!unavailable.anchored&&!unavailable.ledgerUrl&&!unavailable.pendingAmount&&!unavailable.payout);
  const result=await p.api(p.url+'/settlement');
  const ledger=await p.api(p.url+'/ledger');
  await until(()=>players.every(c=>c.events.size===ledger.length),'Client missed events');
  for(const c of players)await c.close();
  console.log(realtime?'Settled after recovery':'Settled while disconnected',ledger.length,'events');
  if(!realtime)restore();
  const confirmed=await until(async()=>{
    const r=await proof();
    if(r.status==='held')throw Error('Probe entered hold '+r.reason);
    return r.anchored?r:null;
  },'No catch-up',180);
  assert.deepEqual(await balances(),before);
  assert.deepEqual(await p.api(p.url+'/settlement'),result);
  assert.deepEqual(await p.api(p.url+'/ledger'),ledger);
  const trace=readFileSync(join(adapter,'trace'),'utf8').trim().split('\n').map(line=>JSON.parse(line));
  const report=outageReport({database,trace,confirmed,unavailable,players,result,ledger,before,cfg,realtime});
  writeFileSync(out,JSON.stringify(report,null,2)+'\n',{flag:'wx'});
  console.log('Verified',report.events,report.checkpoints.length,'zero residual, no duplicate settlement');
}finally{
  for(const c of players)c.ws?.close();
  await stop();
}
