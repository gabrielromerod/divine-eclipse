// Test-only library. A disposable authority signs a non-broadcastable envelope for each
// ephemeral player. The unsigned program replay is separate. No user or project keys.
import assert from 'node:assert/strict';
import {existsSync,appendFileSync,writeFileSync} from 'node:fs';
import {createInterface} from 'node:readline';
import {createHash} from 'node:crypto';
import {Keypair,PublicKey,Transaction} from '@solana/web3.js';
import bs58 from 'bs58';
import {treasury} from './layout.mjs';
import {vmRoom} from './room-fixture.mjs';

export async function disposableBots(snapshot){
  const bots=Array.from({length:4},()=>Keypair.generate());
  const aliases=new Map(bots.map(k=>[String(k.publicKey),k]));
  const roster=[...aliases.keys()].sort();
  return disposableTickets(snapshot,roster,roster.map(w=>aliases.get(w)));
}

export async function disposableMatchLab(snapshot,roster){
  return disposableTickets(snapshot,roster,null,true);
}

export async function disposableTickets(snapshot,roster,bots=null,zeroStake=false){
  assert.equal(process.argv[2],'devnet-stdio');
  assert.equal(new Set(roster).size,4);
  assert.ok(existsSync('disposable.local'));
  const authority=Keypair.generate();
  if(zeroStake)writeFileSync('authority.txt',authority.publicKey.toBase58(),{flag:'wx',mode:0o600});
  const players=roster.map(p=>new PublicKey(p));
  const vm=vmRoom(snapshot,players);
  const applied=new Map();
  const tag=(op,bytes)=>bs58.encode(createHash('sha512').update('vm-only:'+op).update(bytes).digest());
  let interrupted=false,room='';
  function respond({action,job:q,wire,signature}){
    assert.equal(q.mode,'solana');
    if(action==='funds')return {wallets:[
      {wallet:treasury.toBase58(),lamports:120_000_000,amount:20_000_000+vm.token(treasury)},
      ...(bots?players.map(p=>({wallet:p.toBase58(),lamports:90_000,amount:vm.token(p)})):[])
    ]};
    assert.deepEqual(q.players,roster);
    room||=q.id;
    assert.equal(q.id,room);
    const trace=event=>appendFileSync('trace',JSON.stringify({event,op:q.op,sequence:q.sequence,index:q.index})+'\n');
    if(action==='inspect'){
      if(interrupted&&!existsSync('available')){
        trace('outage');return {error:'CHAIN_UNAVAILABLE'};
      }
      const state=vm.inspect(q);
      // Change the reply only. Preserve the actual VM checkpoint for the operator's recheck.
      if(interrupted&&existsSync('wrong-checkpoint')&&!existsSync('corrected-checkpoint')){
        assert.ok(state.committed&&state.committed.index>0);
        state.committed.root='00'.repeat(32);
      }
      return state;
    }
    assert.ok(['open','deposit','delegate','write','checkpoint','return','settle'].includes(q.op));
    const label=tag(q.op,vm.transaction(q).serializeMessage());
    let tx;
    if(q.op==='deposit'){
      assert.equal(Boolean(q.bot),Boolean(bots));
      assert.equal(q.amount,!bots&&!zeroStake&&q.seat===0?3_000_000:2_000_000);
      // Explicitly separate the disposable second signer and blockhash from the
      // actual program's pinned authority. The release verifier must reject this wire.
      tx=vm.transaction(q);
      tx.instructions[0].keys[1]={...tx.instructions[0].keys[1],pubkey:authority.publicKey};
      tx.recentBlockhash=PublicKey.default.toBase58();
      tx.partialSign(authority);
      if(bots){
        assert.ok(tx.feePayer.equals(bots[q.seat].publicKey));
        tx.partialSign(bots[q.seat]);
        if(action==='prepare')return {wire:tx.serialize().toString('base64'),height:100,signature:bs58.encode(tx.signature)};
      }
      if(action==='prepare')return {wire:tx.serialize({requireAllSignatures:false}).toString('base64'),height:100};
    }else if(action==='prepare')return {wire:label,height:100,signature:label};
    if(action==='status')return {status:applied.has(label)?'confirmed':'missing'};
    if(q.op==='deposit'){
      const offered=Transaction.from(Buffer.from(wire,'base64'));
      assert.ok(offered.serializeMessage().equals(tx.serializeMessage())&&offered.verifySignatures());
      assert.equal(bs58.encode(offered.signature),signature);
    }else assert.ok(signature===label&&wire===label);
    if(action==='commit'||action==='evidence'){
      assert.equal(applied.get(label),signature);
      return {status:'confirmed',signature,landed:action==='commit'?tag('base',label):''};
    }
    assert.equal(action,'broadcast');
    assert.ok(!applied.has(label));
    if(q.op==='deposit')assert.ok(q.until>=Date.now()/1000);
    vm.apply(q);
    applied.set(label,signature);
    trace('applied');
    // The deposit landed before expiry. Withhold only the receipt until the host has cancelled.
    if(!bots&&!zeroStake&&q.op==='deposit'&&q.seat===1&&existsSync('delay-second-receipt')){
      interrupted=true;
      trace('defer-second');return {error:'CHAIN_UNAVAILABLE'};
    }
    if(!bots&&!zeroStake&&q.op==='checkpoint'&&q.index===1){
      interrupted=true;
      trace('pause');return {error:'CHAIN_UNAVAILABLE'};
    }
    if(q.op==='settle'){
      trace('lost-response');
      return {error:'BRIDGE_TIMEOUT'};
    }
    return {status:'pending'};
  }
  for await(const line of createInterface({input:process.stdin,terminal:false})){
    try{console.log(JSON.stringify(respond(JSON.parse(line))));}
    catch(e){
      const location=e.stack?.match(/(tickets-fixture|room-fixture)\.mjs:(\d+)/)?.slice(1)??[];
      appendFileSync('trace',JSON.stringify({event:'rejected',location})+'\n');
      console.log('{"error":"PROOF_MISMATCH"}');
    }
  }
}
