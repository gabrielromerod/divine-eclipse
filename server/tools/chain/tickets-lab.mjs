// Transport and ledger regression. All identities are disposable and exist only in RAM.
// No production signature, transfer or acceptance credit. This never loads a wallet file.
import assert from 'node:assert/strict';
import {resolve,join} from 'node:path';
import {readFileSync,writeFileSync} from 'node:fs';
import {until} from '../online/network.mjs';
import {decide} from '../online/headless.mjs';
import {offlineHost} from './disposable-host.mjs';
import {extract} from './audit-db.mjs';
import {clientReceipts,checkObserved} from './seat-receipts.mjs';
import {freezeOne,combatCrash,settlementCrash} from './reboot-checks.mjs';
import {cohort} from './disposable-seats.mjs';
const crash=process.argv[4]==='--crash';
assert.equal(process.argv.length,crash?5:4);
const restarts=[];
const snapshot=resolve(process.argv[2]),out=resolve(process.argv[3]);
const {roster,enter,deposit}=cohort();
const host=await offlineHost(snapshot,out,false,roster,crash);
const {base,database,drive,adapter,stop}=host;
const proof=c=>c.api(c.url+'/proof');
const advance=seconds=>drive('clock/advance',{seconds});
let users=[];
try{
  const room=await enter(base);
  users=room.users;
  const p=users[0],cfg=room.cfg;
  const offers=await Promise.all(users.map(deposit));
  await until(async()=>(await p.api(p.url)).state==='Preparation','Room not funded',40);
  assert.equal(new Set(offers.map(q=>q.signature)).size,4);
  for(const offer of offers)assert.equal((await offer.confirm()).payment,'Collected');
  for(const user of users)await user.resume(decide);
  await until(()=>users.every(c=>c.frames>16),'Snapshots missing');
  console.log('Four signed pairs collected and checked on retry');
  await advance(cfg.preparationSeconds);
  await p.close();
  if(crash)await freezeOne(database);
  await advance(2);
  if(crash)restarts.push(await combatCrash(host,users,decide));
  else await p.resume(decide);
  await until(async()=>(await proof(p)).status==='delayed','Missing interruption',40);
  await advance(cfg.combatEndSeconds+cfg.suddenDeathSeconds+1);
  await until(()=>users.every(c=>!!c.result),'No automatic finish');
  const receipt=await p.api(p.url+'/settlement');
  const ledger=await p.api(p.url+'/ledger');
  for(const c of users){
    const r=await proof(c);
    assert.equal(r.status,'delayed');assert.ok(!r.anchored&&!r.ledgerUrl&&!r.payout);
    assert.equal(r.pendingAmount,receipt.payouts[c.wallet]??0);
    assert.equal(r.ticket,offers[c.me].signature);
    await until(()=>c.events.size===ledger.length,'Missing replay');
    await c.close();
  }
  console.log('Offline settlement held back for all seats',ledger.length,'events');
  writeFileSync(join(adapter,'available'),'ok',{flag:'wx'});
  if(crash)restarts.push(await settlementCrash(host,p));
  await until(async()=>{
    const r=await proof(p);
    if(r.status==='held')throw Error('Fixture hold '+r.reason);
    return r.anchored;
  },'No recovery',145);
  const report=extract(database,p.id);
  const observed=await clientReceipts(users,offers.map(o=>o.signature));
  users.forEach((u,i)=>checkObserved(observed[i],report,u.wallet));
  const trace=readFileSync(join(adapter,'trace'),'utf8').trim().split('\n').map(line=>JSON.parse(line));
  const count=op=>trace.filter(e=>e.event==='applied'&&e.op===op).length;
  assert.equal(count('deposit'),4);assert.equal(count('settle'),1);
  assert.equal(count('return'),1);assert.equal(count('checkpoint'),report.checkpoints.length);
  assert.equal(trace.filter(e=>e.event==='lost-response').length,1);
  assert.equal(trace.filter(e=>e.event==='rejected').length,0);
  for(const c of users){
    const r=await proof(c);assert.ok(r.anchored&&r.pendingAmount===0);
    if(receipt.payouts[c.wallet]>0)assert.ok(r.payout&&r.payout===r.settlement);
    assert.deepEqual((await c.api(c.url+'/settlement')).payouts,receipt.payouts);
    assert.deepEqual(c.errors,[]);
  }
  const paid=Object.values(receipt.payouts).reduce((a,b)=>a+b,0);
  assert.equal(paid+receipt.platformReserve,9_000_000);
  const output={scope:'Loopback only. Four disposable player keys and a substitute second signer. Manual clock, local VM replay without signature checks. No Devnet or acceptance credit.',
    ...(crash?{restarts}:{}),confirmedClientReceipts:observed.length,releaseVerifierRejectedAllTestEnvelopes:true,players:users.map(c=>c.report()),deposits:4,retries:8,
    checkpoints:report.checkpoints,events:ledger.length,writes:count('write'),lostSettlementReplies:1,settlements:1,
    transfers:report.linked.length,stake:1_000_000,paid,reserve:receipt.platformReserve,residual:0};
  writeFileSync(out,JSON.stringify(output,null,2)+'\n',{flag:'wx'});
  console.log('Verified after outage',report.checkpoints.length,'checkpoints',paid,receipt.platformReserve);
}finally{
  for(const c of users)c.ws?.close();
  await stop();
}
