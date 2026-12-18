// Four independent clients. They sign only this lab's quote. The serialized worker is the only broadcaster.
import assert from 'node:assert/strict';
import {setTimeout as delay} from 'node:timers/promises';
import {Keypair} from '@solana/web3.js';
import {createPrivateKey,sign} from 'node:crypto';
import {readFileSync,lstatSync} from 'node:fs';
import bs58 from 'bs58';
import {Player,until} from '../online/network.mjs';
import {decide} from '../online/headless.mjs';
import {program,treasury,mint,addresses} from './layout.mjs';
import {verify} from './transactions.mjs';
import {clientReceipts} from './seat-receipts.mjs';

export function headlessIdentities(){
  return Array.from({length:4},(_,i)=>{
    const path=new URL('../../secrets/headless'+(i+1)+'.key.json',import.meta.url);
    const info=lstatSync(path);
    if(!lstatSync(new URL('../../secrets/',import.meta.url)).isDirectory()||!info.isFile()||(info.mode&0o077)!==0)throw Error('SIGNER_PERMISSIONS');
    return Keypair.fromSecretKey(Uint8Array.from(JSON.parse(readFileSync(path,'utf8'))));
  });
}
// Lock the raw ed25519 signing input to the server's exact single-use Devnet message.
// In particular, a prefix and a suffix do not authorize arbitrary bytes between them.
export function assertLogin(value){
  const shape=/^Sign in to Divine Eclipse: [0-9a-f]{32} \(Solana Devnet only\)$/;
  if(typeof value!=='string'||!shape.test(value)||value.includes('\n'))throw Error('CHALLENGE_REJECTED');
}
export function signChallenge(key,challenge){
  assertLogin(challenge);
  const prefix=Buffer.from('302e020100300506032b657004220420','hex');
  const privateKey=createPrivateKey({key:Buffer.concat([prefix,key.secretKey.slice(0,32)]),format:'der',type:'pkcs8'});
  return bs58.encode(sign(null,Buffer.from(challenge,'utf8'),privateKey));
}
// A fresh host can serve /config before its first balance observation finishes.
// Allow a bounded startup grace only before this seat has a quote. Never retry a signature.
export async function offeredTicket(player,stake=0,sleep=delay){
  const grace=[200,400,800,1600,2400];
  let requested=false;
  return until(async()=>{
    let q;
    try{q=await player.api(player.url+'/payment-intent',{});}
    catch(e){
      if(requested||e.status!==409||e.code!=='TREASURY_RESERVE'||!grace.length)throw e;
      await sleep(grace.shift());return null;
    }
    requested=true;
    assert.equal(q.ticket,2_000_000);assert.equal(q.stake,stake);assert.equal(q.amount,q.ticket+stake);
    if(!['preparing','planned','offered'].includes(q.chain?.state))throw Error('NONRETRYABLE_QUOTE');
    return q.chain.state==='offered'?q:null;
  },'No payment quote',46);
}

async function ticket(player,key,room){
  const {chain:intent}=await offeredTicket(player);
  const q={op:'deposit',id:intent.matchKey,mode:'solana',players:room.players.map(p=>p.wallet),
    amount:2_000_000,seat:player.me,until:intent.until};
  assert.equal(intent.cluster,'devnet');
  assert.equal(intent.treasury,treasury.toString());
  assert.equal(intent.program,program.toString());
  assert.equal(intent.mint,mint.toString());
  assert.equal(intent.seat,player.me);assert.equal(intent.room,addresses(q).room.toString());
  assert.ok(intent.until>=Date.now()/1000 && intent.until<Date.now()/1000+62);
  const tx=verify(q,intent.wire,true);
  assert.equal(tx.feePayer.toString(),key.publicKey.toString());
  tx.partialSign(key);
  const signedTransaction=tx.serialize().toString('base64');
  verify(q,signedTransaction);
  const receipt=await player.api(player.url+'/payment-confirm',{signedTransaction});
  assert.equal(receipt.signature,bs58.encode(tx.signature));
  return receipt.signature;
}

export async function players(base,level,keys) {
  assert.ok(/^http:\/\/127\.0\.0\.1:[1-9]\d{3,4}$/.test(base)&&new URL(base).origin===base);
  assert.equal(new Set(keys.map(k=>k.publicKey.toString())).size,4);
  const cfg=await (await fetch(base+'/config',{redirect:'error'})).json();
  assert.equal(cfg.cluster,'devnet');assert.equal(cfg.ledger,'magicblock');
  assert.equal(cfg.treasury,treasury.toString());assert.equal(cfg.program,program.toString());
  assert.equal(cfg.mint,mint.toString());assert.equal(cfg.ticket,2_000_000);
  assert.ok(cfg.modes.includes('solana'));
  const users=keys.map(k=>new Player(base,k.publicKey.toString(),'solana',level));
  try{
    for(const [i,p] of users.entries())await p.login(c=>signChallenge(keys[i],c));
    for(const p of users)await p.queue(0);
    const rooms=await Promise.all(users.map(p=>p.room()));
    const roster=rooms[0].players.map(w=>w.wallet);
    assert.deepEqual([...roster].sort(),users.map(p=>p.wallet).sort());
    assert.ok(rooms.every((r,i)=>r.id===rooms[0].id&&r.players.every((w,j)=>!w.bot&&w.wallet===roster[j])
      &&roster[users[i].me]===users[i].wallet));
    const tickets=await Promise.all(users.map(async(p,i)=>{
      const list=await p.api(p.url+'/champions');
      const wanted=list.champions.filter(c=>c.pantheonMine)[i];
      await p.api(p.url+'/pick',{champion:wanted.champion});
      await p.api(p.url+'/loadout',{pieces:[0,0,0]});
      return ticket(p,keys[i],rooms[i]);
    }));
    assert.equal(new Set(tickets).size,4);
    const p=users[0];
    await until(async()=> (await p.api(p.url)).state==='Preparation','Payment timeout',64);
    for(const user of users)await user.resume(decide);
    await until(()=>p.steps>900,'No 30 Hz combat',70);
    await p.close();await new Promise(resolve=>setTimeout(resolve,2000));await p.resume(decide);
    await until(()=>users.every(c=>!!c.result),'No settlement',1350);
    const ledger=await p.api(p.url+'/ledger');
    await until(()=>users.every(u=>u.events.size===ledger.length),'Incomplete ledger replay');
    for(const u of users)for(const e of ledger)assert.equal(u.events.get(e.seq),e.eventId);
    assert.equal(p.joins,2);
    const observed=await clientReceipts(users,tickets);
    return {tickets,observed,clients:users.map(u=>u.report())};
  }finally{for(const p of users)await p.close();}
}
