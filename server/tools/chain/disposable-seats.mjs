// Transport and ledger regression. All identities are disposable and exist only in RAM.
// No production signature, transfer or acceptance credit. This never loads a wallet file.
import assert from 'node:assert/strict';
import {Keypair,Transaction,PublicKey} from '@solana/web3.js';
import bs58 from 'bs58';
import {addresses,treasury,mint,program} from './layout.mjs';
import {canonical,verify} from './transactions.mjs';
import {Player} from '../online/network.mjs';
import {signChallenge,offeredTicket} from './headless-players.mjs';

// Only a runtime-generated disposable roster on the private offline host can enter this path.
export function cohort(){
  const keys=Array.from({length:4},()=>Keypair.generate());
  const roster=keys.map(k=>k.publicKey.toBase58());
  const stake=i=>i===0?1_000_000:0;
  async function enter(base){
    assert.match(base,/^http:\/\/127\.0\.0\.1:[0-9]{4,5}$/);
    const users=roster.map(w=>new Player(base,w,'solana','normal'));
    const p=users[0];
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
    return {users,cfg};
  }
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
  return {roster,enter,deposit};
}
