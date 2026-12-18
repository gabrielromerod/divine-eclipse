// Explicit, simulated-only WSS rehearsal on the temporary project host. No signing keys.
import {Player,until} from './network.mjs';
import {decide} from './headless.mjs';
import {randomUUID} from 'node:crypto';
import {writeFileSync} from 'node:fs';
import {setTimeout as delay} from 'node:timers/promises';
import assert from 'node:assert/strict';

const host=process.env.DE_PUBLIC_HOST;
if(!host || !/^[a-z0-9-]+\.trycloudflare\.com$/.test(host)) throw Error('Set DE_PUBLIC_HOST to the assigned host');
const output=process.argv[2];
if(!output)throw Error('Set evidence output path');
const clients=['https://'+host,'http://127.0.0.1:'+Number(process.env.DE_API_PORT||5199)]
  .map(base=>new Player(base,'qa-'+randomUUID().slice(0,10),'simulated','normal',host));
const [edge,local]=clients;
const since=new Date();
try{
  for(const p of clients){
    const config=await p.api('/config');
    assert.deepEqual(config.modes,['simulated']);
    assert.equal(config.ticket,2000000);
    await p.login(async c=>'dev:'+p.wallet+':'+c);
    await p.api('/me/faucet',{});
  }
  await Promise.all(clients.map(p=>p.queue()));
  const rooms=await Promise.all(clients.map(p=>p.room()));
  assert.equal(edge.id,local.id);
  assert.equal(rooms[0].players.filter(x=>x.bot).length,2);
  for(const p of clients){
    const list=await p.api(p.url+'/champions');
    await p.api(p.url+'/pick',{champion:list.champions.find(c=>c.pantheonMine).champion});
    const intent=await p.api(p.url+'/payment-intent',{});
    assert.ok(!intent.chain);
    assert.equal(intent.amount,2000000);
    await p.api(p.url+'/payment-confirm',{signature:'sim:'+intent.reference});
  }
  await Promise.all(clients.map(p=>p.resume(decide)));
  console.log(edge.id,'both connected');
  await until(()=>edge.frames>=25 && local.frames>=25,'No movement',40);
  await edge.close();
  await delay(4300);
  await edge.resume(decide);
  console.log(edge.id,'resumed through WSS');
  const untilTime=Date.now()+1020000;
  let last;
  do{
    await delay(5000);
    const {state}=await local.api(local.url);
    if(last!==state) console.log(edge.id, state, edge.frames);
    last=state;
    if(state==='Cancelled')throw Error('Unexpected cancellation');
    if(state==='Settled')break;
    if(edge.ws.readyState===3)await edge.resume(decide);
  }while(Date.now()<untilTime);
  assert.equal(last,'Settled');
  const ledger=await edge.api(edge.url+'/ledger');
  const settlement=await edge.api(edge.url+'/settlement');
  const proof=await edge.api(edge.url+'/proof');
  assert.equal(proof.status,'local');
  assert.equal(new Set(ledger.map(e=>e.eventId)).size,ledger.length);
  assert.equal(ledger.filter(e=>e.type==='settle_payout').length,1);
  assert.equal(ledger.filter(e=>e.type==='join').length,4);
  const balance=new Map();
  for(const row of ledger)for(const {from,to,amount} of row.entries){
    assert.ok(Number.isSafeInteger(amount)&&amount>0);
    balance.set(from,(balance.get(from)||0)-amount);
    balance.set(to,(balance.get(to)||0)+amount);
  }
  for(const v of balance.values())assert.equal(v,0);
  const pot=ledger.filter(e=>e.type==='join').flatMap(e=>e.entries).reduce((sum,x)=>sum+x.amount,0);
  assert.equal(Object.values(settlement.payouts).reduce((a,b)=>a+b)+settlement.platformReserve,pot);
  for(const p of clients){
    await until(()=>p.result && p.events.size===ledger.length,'Final WebSocket delivery',20);
    for(const e of ledger)assert.equal(p.events.get(e.seq),e.eventId);
    assert.ok(p.frames>25 && p.orders>1);
    assert.deepEqual(p.errors,[]);
    assert.equal((await p.api('/me')).balance,18000000+(settlement.payouts[p.wallet]??0));
  }
  const report={id:edge.id,since,until:new Date(),mode:'simulated',anchor:proof.status,
    httpsWss:edge.report(),loopback:local.report(),pot,accountsClosed:balance.size,events:ledger.length,settlement};
  writeFileSync(output,JSON.stringify(report,null,2)+'\n');
  console.log(edge.id,'settled, zero residue',ledger.length);
}finally{
  await Promise.all(clients.map(p=>p.close()));
}
