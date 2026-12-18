// Transport and ledger regression. All identities are disposable and exist only in RAM.
// No production signature, transfer or acceptance credit. This never loads a wallet file.
import assert from 'node:assert/strict';
import {Keypair,Transaction,PublicKey} from '@solana/web3.js';
import bs58 from 'bs58';
import {resolve,join} from 'node:path';
import {readFileSync,writeFileSync} from 'node:fs';
import {setTimeout as pause} from 'node:timers/promises';
import {addresses,treasury,mint,program} from './layout.mjs';
import {canonical,verify} from './transactions.mjs';
import {Player,until} from '../online/network.mjs';
import {decide} from '../online/headless.mjs';
import {signChallenge,offeredTicket} from './headless-players.mjs';
import {offlineHost} from './disposable-host.mjs';
import {extract} from './audit-db.mjs';
import {clientReceipts,checkObserved} from './seat-receipts.mjs';

import {freezeOne,combatCrash,settlementCrash} from './reboot-checks.mjs';
const crash=process.argv[4]==='--crash';
assert.equal(process.argv.length,crash?5:4);
const restarts=[];
const snapshot=resolve(process.argv[2]),out=resolve(process.argv[3]);
const keys=Array.from({length:4},()=>Keypair.generate());
const roster=keys.map(k=>k.publicKey.toBase58());
const host=await offlineHost(snapshot,out,false,roster,crash);
const {base,database,drive,adapter,stop}=host;
const users=roster.map(w=>new Player(base,w,'solana','normal'));
const p=users[0];
const stake=i=>i===0?1_000_000:0;
const proof=c=>c.api(c.url+'/proof');
const advance=seconds=>drive('clock/advance',{seconds});

async function deposit(c,i){
  const quote=await offeredTicket(c,stake(i));
  const {chain:t}=quote;
  const q={op:'deposit',mode:'solana',id:t.matchKey,players:roster,seat:i,amount:quote.amount,until:t.until};
  assert.equal(t.cluster,'devnet');
  assert.equal(t.treasury,treasury.toBase58());
  assert.equal(t.program,program.toBase58());
  assert.equal(t.mint,mint.toBase58());
  assert.equal(t.room,addresses(q).room.toBase58());
  const tx=Transaction.from(Buffer.from(t.wire,'base64'));
  assert.equal(tx.recentBlockhash,PublicKey.default.toBase58());
  assert.ok(tx.feePayer.equals(keys[i].publicKey)&&tx.verifySignatures(false));
  const expected=canonical(q,tx.recentBlockhash);
  const substitute=tx.signatures[1].publicKey;
  assert.ok(!substitute.equals(treasury));
  expected.instructions[0].keys[1]={...expected.instructions[0].keys[1],pubkey:substitute};
  assert.ok(expected.serializeMessage().equals(tx.serializeMessage()));
  tx.partialSign(keys[i]);
  const signedTransaction=tx.serialize().toString('base64');
  assert.throws(()=>verify(q,signedTransaction),/MESSAGE_MISMATCH/);
  const signature=bs58.encode(tx.signature);
  const body=i%2===0?{signedTransaction}:{signature};
  const confirm=()=>c.api(c.url+'/payment-confirm',body);
  assert.equal((await confirm()).signature,signature);
  assert.equal((await confirm()).signature,signature);
  return {signature,confirm};
}

try{
  const cfg=await p.api('/config');
  assert.equal(cfg.ledger,'magicblock');assert.equal(cfg.cluster,'devnet');
  assert.equal(cfg.treasury,treasury.toBase58());assert.ok(cfg.modes.includes('solana'));
  for(const [i,c] of users.entries()){
    await c.login(s=>signChallenge(keys[i],s));
    const response=await c.api('/queue',{mode:'solana',difficulty:'normal',stake:stake(i),pieces:[stake(i),0,0]});
    if(response.matchId)for(const guest of users)guest.id=response.matchId;
  }
  assert.ok(users.every(c=>c.id));
  for(const [i,c] of users.entries()){
    const r=await c.room();assert.deepEqual(r.players.map(s=>s.wallet),roster);assert.equal(c.me,i);
    const list=await c.api(c.url+'/champions');
    await c.api(c.url+'/pick',{champion:list.champions.filter(h=>h.pantheonMine)[i].champion});
    await c.api(c.url+'/loadout',{pieces:[stake(i),0,0]});
  }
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
