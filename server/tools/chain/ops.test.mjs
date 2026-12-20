// node --experimental-test-module-mocks --test ops.test.mjs
// The sender uses generated synthetic identities and an in-memory RPC only.
import assert from 'node:assert/strict';
import {mock,test} from 'node:test';
import {Keypair,PublicKey,SystemProgram} from '@solana/web3.js';
import {mkdtempSync,existsSync,readFileSync} from 'node:fs';
import {tmpdir} from 'node:os';
import {join} from 'node:path';

const fee=Keypair.generate(),dest=Keypair.generate().publicKey;
const check=(v,code)=>{if(!v)throw Error(code??"ASSERT");};
mock.module('./layout.mjs',{namedExports:{treasury:fee.publicKey,genesis:'fixture',check}});
const {execute,lookup,prior,verifyAttempt}=await import('./ops-sender.mjs');
function setup(){
  const dir=mkdtempSync(join(tmpdir(),'divine-unfunded-'));
  const op={id:'test-ticket',purpose:'in-memory receipt only',instructions:[
    SystemProgram.transfer({fromPubkey:fee.publicKey,toPubkey:dest,lamports:1})]};
  const c={
    submits:0,checks:0,reads:0,ok:null,height:20,network:'fixture',
    async getGenesisHash(){return this.network;},
    async getLatestBlockhash(){return {blockhash:PublicKey.default.toString(),lastValidBlockHeight:30};},
    async getFeeForMessage(){return {value:5000};},
    async getBlockHeight(){return this.height;},
    async getSignatureStatuses([signature],cfg){
      this.reads++;
      assert.ok(cfg.searchTransactionHistory);
      assert.equal(signature,prior(dir,op).signature);
      return {value:[this.ok]};
    },
    async sendRawTransaction(b,cfg){
      const live=JSON.parse(readFileSync(join(dir,op.id+'.signed.json')));
      assert.equal(live.wire,b.toString('base64'));
      assert.equal(live.purpose,op.purpose);
      assert.equal(cfg.skipPreflight,false);
      assert.equal(cfg.preflightCommitment,'confirmed');
      assert.equal(cfg.maxRetries,undefined,'permit RPC delivery retries of these same bytes');
      this.submits++;
      if(this.missing)throw Error('NO_RESPONSE');
      this.ok={slot:123,err:null,confirmationStatus:'confirmed'};
      if(this.lost)throw Error('NO_RESPONSE');
      return live.signature;
    }
  };
  return {c,dir,op,run:()=>execute(c,dir,op,[fee],async()=>{c.checks++;},1)};
}

test('lost reply reconciles on a fresh read and cannot resubmit',async()=>{
  const {c,dir,op,run}=setup();
  c.lost=true;
  await assert.rejects(run(),/NO_RESPONSE/);
  assert.ok(!existsSync(join(dir,op.id+'.confirmed.json')));
  const result=await run();
  assert.ok(result.link.endsWith('?cluster=devnet'));
  assert.deepEqual(await run(),result);
  assert.equal(c.submits,1);
  assert.equal(c.checks,1);
  assert.ok(c.reads>=2);
});

test('absent receipt checks chain first and retries the identical wire',async()=>{
  const {c,dir,op,run}=setup();
  c.missing=true;await assert.rejects(run(),/NO_RESPONSE/);
  const before=prior(dir,op);c.missing=false;
  const ok=await run();
  assert.equal(before.signature,ok.signature);
  assert.equal(before.wire,prior(dir,op).wire);
  assert.ok(c.reads>=2&&c.checks===2);
  assert.throws(()=>verifyAttempt(op,{...before,signature:'other'}),/INVALID_SIGNATURE/);
});

test('never sign for a different cluster or send after expiry',async()=>{
  const {c,dir,op,run}=setup();
  c.network='unexpected';
  await assert.rejects(run(),/WRONG_CLUSTER/);
  assert.equal(prior(dir,op),null);
  c.network='fixture';c.height=31;
  await assert.rejects(run(),/EXPIRED_REVIEW_REQUIRED/);
  await assert.rejects(run(),/EXPIRED_REVIEW_REQUIRED/);
  assert.equal(c.submits,0);
  assert.equal(c.reads,2);
});

test('failed, changed and disappearing receipts block rather than pay again',async()=>{
  const {c,run}=setup();
  await run();c.ok.err={failure:1};
  await assert.rejects(run(),/CHAIN_REJECTED/);
  c.ok.err=null;c.ok.slot++;
  await assert.rejects(run(),/RECEIPT_MISMATCH/);
  c.ok=null;
  await assert.rejects(run(),/LOST_RECEIPT/);
  assert.equal(c.submits,1);
});

test('late observed signature is checked again after block expiry',async()=>{
  const {c,dir,op,run}=setup();
  await run();
  let tries=0;
  c.height=32;
  c.getSignatureStatuses=async()=>({value:[++tries===1?null:c.ok]});
  assert.equal((await lookup(c,prior(dir,op))).slot,123);
  assert.equal(tries,2);
});
