// Disposable simulated-only host. Never starts a test that can sign a token payment.
import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { mkdtempSync,writeFileSync } from 'node:fs';
import { randomUUID } from 'node:crypto';
import { tmpdir } from 'node:os';
import { join,resolve } from 'node:path';
import assert from 'node:assert/strict';
import { setTimeout as wait } from 'node:timers/promises';
import { createServer } from 'node:net';

const directory=mkdtempSync(join(tmpdir(),'de-restart-'));
writeFileSync(join(directory,'.env'),'');
const probe=createServer().listen(0,'127.0.0.1');
await once(probe,'listening');
const port=probe.address().port;
probe.close();
const api='127.0.0.1:'+port;
const binary=resolve(process.argv[2]||'src/Divine.Api/bin/Debug/net10.0/Divine.Api.dll');
const env={PATH:process.env.PATH,HOME:directory,DOTNET_ROOT:process.env.DOTNET_ROOT,
  DIVINE_HOST:'127.0.0.1',DIVINE_PORT:String(port),Wallet:'simulated',BotFillSeconds:'1',SeedDemo:'false',
  OperatorKey:randomUUID(),Database:'Data Source='+join(directory,'match.db'),Ledger:'local'};
let server;
async function call(path,body,token) {
  const r=await fetch('http://'+api+path,{headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},
    method:body?'POST':'GET',body:body?JSON.stringify(body):undefined,signal:AbortSignal.timeout(4000)});
  if(!r.ok) throw Error(path+' response '+r.status);
  return await r.json();
}
async function until(fn,msg) {
  for(let i=0;i<150;i++) {const v=await fn(); if(v)return v; await wait(100);}
  throw Error(msg);
}
async function start(){
  server=spawn('dotnet',[binary],{cwd:directory,env,stdio:'ignore'});
  await until(()=>call('/config').then(c=>c.walletMode==='simulated').catch(()=>false),'server startup');
}
async function login(wallet){
  const {challenge}=await call('/auth/challenge',{wallet,mode:'simulated'});
  const {token}=await call('/auth/verify',{wallet,mode:'simulated',challenge,signature:'dev:'+wallet+':'+challenge});
  await call('/me/faucet',{},token);
  await call('/queue',{stake:0,mode:'simulated'},token);
  return token;
}
function play(id,token,dx){
  const ws=new WebSocket('ws://'+api+'/ws/matches/'+id);
  const state={ws,frames:[]};
  ws.onopen=()=>ws.send(JSON.stringify({type:'Resume',lastSeq:0,token}));
  ws.onmessage=e=>{
    const m=JSON.parse(e.data);
    if(m.type==='Snapshot'){
      const u=m.units[m.you.unit];
      state.frames.push({tick:m.step,x:u.x,z:u.z});
      if(state.frames.length===1)ws.send(JSON.stringify({type:'Input',mx:dx,mz:0}));
    }
    if(m.type==='Error')state.error=m.code;
  };
  return state;
}
try{
  await start();
  const tokens=[await login('probe-one'),await login('probe-two')];
  const id=await until(()=>call('/me',null,tokens[0]).then(p=>p.openMatchId),'room missing');
  const match='/matches/'+id;
  const get=path=>call(match+path,null,tokens[0]);
  for(const token of tokens) {
    const i=await call(match+'/payment-intent',{},token);
    assert.equal(i.amount,2000000);
    await call(match+'/payment-confirm',{signature:'sim:'+i.reference},token);
  }
  const clients=tokens.map((t,i)=>play(id,t,i?1:-1));
  await until(()=>clients.every(c=>c.frames.length>=10),'no movement');
  const combat=process.argv.includes('--combat');
  if(combat) {
    for(const c of clients)c.ws.send(JSON.stringify({type:'Input',mx:0,mz:0}));
    const untilCombat=Date.now()+135000;
    while ((await get('')).state!=='Combat') {
      if(Date.now()>untilCombat)throw Error('missing combat phase');
      await wait(500);
    }
  }
  clients[1].ws.close();
  await wait(1400);
  const prior=clients[0].frames.at(-1);
  assert.notEqual(clients[0].frames[8].x,clients[0].frames[0].x);
  const original=await get('/ledger');
  const stopped=once(server,'exit');
  server.kill('SIGKILL');
  await stopped;
  await wait(1200);
  await start();
  const restored=await get('');
  assert.equal(restored.state,combat?'Combat':'Preparation');
  assert.deepEqual((await get('/ledger')).slice(0,original.length),original);
  const back=tokens.map(t=>play(id,t,0));
  await until(()=>back.every(c=>c.frames.length>=3),'missing resumed frame');
  const first=back[0].frames[0];
  assert.ok(first.tick>=prior.tick && first.tick-prior.tick<30);
  assert.ok(Math.abs(first.x-prior.x)<2);
  const after=await get('/ledger');
  assert.equal(after.filter(e=>e.type==='join').length,4);
  assert.equal(new Set(after.map(e=>e.eventId)).size,after.length);
  assert.equal((await call('/me',null,tokens[0])).balance,18000000);
  for (const c of back)c.ws.close();
  console.log(JSON.stringify({mode:'simulated',room:id,seats:4,networkClients:2,offlineBeforeCrash:1,
    termination:'SIGKILL',prior,first,phase:restored.state,ledgerPrefix:original.length,
    tickets:4,duplicates:0,clientBalance:18000000,restoredClients:2}));
}finally{
  if(server && server.exitCode===null && server.signalCode===null){
    const ended=once(server,'exit');server.kill('SIGTERM');await ended;
  }
}
