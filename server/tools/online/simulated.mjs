// Real loopback HTTP + WebSocket exercise. This executable never loads a key or permits a non-local ledger.
import {createGateway} from "./gateway.mjs";
import {Player,until} from './network.mjs';
import {decide} from './headless.mjs';
import {spawn} from 'node:child_process';
import {once} from 'node:events';
import {createServer} from 'node:net';
import {mkdtempSync, writeFileSync, openSync,readFileSync} from 'node:fs';
import {resolve,join} from 'node:path';
import {tmpdir} from 'node:os';
import {setTimeout as delay} from 'node:timers/promises';
import assert from 'node:assert/strict';
import {DatabaseSync} from 'node:sqlite';

const lab=resolve('tools/MatchLab/bin/Debug/net10.0/Divine.MatchLab.dll');
const dir=mkdtempSync(join(tmpdir(),'divine-local-'));
const listener=createServer().listen(0,'127.0.0.1');
await once(listener,'listening');
const port=listener.address().port;
listener.close();
const log=openSync(join(dir,'lab.log'),'w',0o600);
const gateway=process.argv.includes('--gateway')?createGateway({api:port}).listen(0,'127.0.0.1'):null;
if(gateway)await once(gateway,'listening');
const base='http://127.0.0.1:'+(gateway?.address().port??port);
const out=resolve(process.argv[2]||dir);
const count=Number(process.argv[3]||1);
const server=spawn('dotnet',[lab,'local',String(port),join(dir,'lab.db')],
  {cwd:dir,env:{PATH:process.env.PATH,HOME:dir,DOTNET_ROOT:process.env.DOTNET_ROOT},stdio:['ignore',log,log]});
console.log('Private simulated host',dir);
const groups=[];
async function openMatch(i) {
  const level=['normal','easy','hard'][i%3], clients=[];
  const n=[2,1,3,4][i%4];
  for(let j=0;j<n;j++){
    const wallet='guest-'+i+'-'+j;
    const p=new Player(base,wallet,'simulated',level);
    await p.login(async c=>'dev:'+wallet+':'+c);
    await p.api('/me/faucet',{});
    clients.push(p);
  }
  for(const p of clients)await p.queue(0);
  const rooms=await Promise.all(clients.map(p=>p.room()));
  assert.equal(new Set(rooms.map(r=>r.id)).size,1);
  const id=rooms[0].id, money=new Map();
  assert.equal(rooms[0].players.filter(s=>s.bot).length,4-n);
  for(const p of clients){
    const list=await p.api(p.url+'/champions');
    const group=list.champions.filter(c=>c.pantheonMine);
    const wanted=group[(i+p.me)%4];
    await p.api(p.url+'/pick',{champion:wanted.champion});
    const pieces=(i===4&&p.me===0)?[1000000,3000000,0]:[0,0,0];
    await p.api(p.url+'/loadout',{pieces});
    const intent=await p.api(p.url+'/payment-intent',{});
    assert.equal(intent.amount,2000000+pieces.reduce((a,b)=>a+b));
    money.set(p.wallet,intent.amount);
    assert.ok(!intent.chain);
    await p.api(p.url+'/payment-confirm',{signature:'sim:'+intent.reference});
  }
  for(const p of clients)await p.resume(decide);
  groups.push({id,level,clients,money,i});
  console.log(id,level,n,'network players');
}
async function finish({id,level,clients,money,i}){
  const p=clients[0];
  if(i%3===0){
    await until(()=>p.steps>250,'no movement');
    await p.close(); await delay(550);await p.resume(decide);
  }
  const result=await until(async()=>{
    const room=await p.api(p.url);
    if(room.state==='Cancelled')throw Error('Unexpected cancellation '+id);
    if(room.state!=='Settled')return false;
    return await p.api(p.url+'/settlement');
  },'no settlement '+id,210);
  const ledger=await p.api(p.url+'/ledger');
  assert.equal(new Set(ledger.map(e=>e.eventId)).size,ledger.length);
  assert.equal(ledger.filter(e=>e.type==='join').length,4);
  assert.equal(ledger.filter(e=>e.type==='settle_payout').length,1);
  const balances=new Map();
  for(const row of ledger)for(const {from,to,amount} of row.entries){
    assert.ok(Number.isSafeInteger(amount)&&amount>0);
    balances.set(from,(balances.get(from)||0)-amount);balances.set(to,(balances.get(to)||0)+amount);
  }
  for(const v of balances.values())assert.equal(v,0);
  const pot=[...money.values()].reduce((a,b)=>a+b)+2000000*(4-clients.length);
  assert.equal(Object.values(result.payouts).reduce((a,b)=>a+b,0)+result.platformReserve,pot);
  for(const c of clients){
    await until(()=>c.result && c.events.size===ledger.length,'missing final WebSocket events');
    for(const e of ledger)assert.equal(c.events.get(e.seq),e.eventId);
    assert.ok(c.frames>0 && c.orders>1);
    assert.equal(c.joins,c===p && i%3===0 ? 2:1);
    assert.deepEqual(c.errors,[]);
    const me=await c.api('/me');
    assert.equal(me.balance,20000000-money.get(c.wallet)+(result.payouts[c.wallet]??0));
    assert.deepEqual((await c.api(c.url+'/settlement')).payouts,result.payouts);
    assert.equal((await c.api('/me')).balance,me.balance);
    await c.close();
  }
  const db=new DatabaseSync(join(dir,'lab.db'),{readOnly:true});
  const proof=await p.api(p.url+'/proof');
  assert.equal(proof.status,'local');assert.ok(!proof.anchored&&!proof.ledgerUrl);
  const {snapshot}=db.prepare('select snapshot from room_snapshots where id=?').get(id);
  const saved=JSON.parse(snapshot);
  const entryValues=saved.Roster.map((w,i)=>{
    const stake=saved.Pieces[i].reduce((a,b)=>a+b,0);
    const row=ledger.find(e=>e.eventId===id+':join:'+w);
    assert.equal(row.entries.reduce((a,e)=>a+e.amount,0),2000000+stake);
    return {wallet:w,stake};
  });
  const totals=db.prepare("select count(*) n,sum(payout) paid from match_players where match_id=?").get(id);
  assert.equal(totals.n,4);assert.equal(totals.paid+result.platformReserve,pot);
  assert.equal(db.prepare('select count(*) n from ledger_witness where match_id=?').get(id).n,ledger.length);
  db.close();
  const report={...(gateway?{gateway:true}:{}),mode:'simulated',anchor:'local',id,level,clients:clients.map(c=>c.report()),pot,entryValues,ledger,
    allAccounts:[...balances],result};
  writeFileSync(join(out,id+'.json'),JSON.stringify(report,null,2)+'\n');
  console.log(id,'settled',ledger.length,'events, zero residue, errors',clients.flatMap(c=>c.errors));
}
try{
  await until(()=>fetch(base+'/config').then(r=>r.ok).catch(()=>false),'startup');
  const config=await (await fetch(base+'/config')).json();
  assert.deepEqual(config.modes,['simulated']);
  for(let i=0;i<count;i++)await openMatch(i);
  await Promise.all(groups.map(finish));
  assert.ok(!readFileSync(join(dir,'lab.log'),'utf8').includes('fail:'));
}finally{
  gateway?.close();
  if(server.exitCode===null){const stopped=once(server,'exit');server.kill('SIGTERM');await stopped;}
}
