// Test process only. The four identities never leave memory. The stub accepts solely this
// disposable host's alternate signer and zero blockhash, which the release verifier must reject.
import {mock} from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {Keypair,Transaction,PublicKey} from '@solana/web3.js';
import {canonical,verify as releaseVerify} from './transactions.mjs';
import {treasury} from './layout.mjs';

export function disposableClients(){
  const keys=Array.from({length:4},()=>Keypair.generate());
  const roster=keys.map(k=>k.publicKey.toBase58());
  async function drive(base,level,authorityFile){
    const identity=new PublicKey(readFileSync(authorityFile,'utf8'));
    assert.ok(!identity.equals(treasury));
    const calls=new Set();
    function verify(q,wire,partial=false){
      assert.equal(q.op,'deposit');
      assert.equal(q.amount,2_000_000);
      assert.deepEqual(q.players,roster);
      assert.throws(()=>releaseVerify(q,wire,partial),/MESSAGE_MISMATCH/);
      const tx=Transaction.from(Buffer.from(wire,'base64'));
      const expected=canonical(q,PublicKey.default.toBase58());
      expected.instructions[0].keys[1]={...expected.instructions[0].keys[1],pubkey:identity};
      assert.ok(tx.serializeMessage().equals(expected.serializeMessage()));
      assert.ok(tx.signatures.some(s=>s.publicKey.equals(identity)&&s.signature));
      assert.equal(tx.signatures[0].signature===null,partial);
      assert.ok(tx.verifySignatures(!partial));
      calls.add(q.seat+':'+partial);
      return tx;
    }
    const module=mock.module('./transactions.mjs',{namedExports:{verify}});
    try{
      const {players}=await import('./headless-players.mjs');
      const outcome=await players(base,level,keys);
      assert.equal(calls.size,8);
      return outcome;
    }finally{module.restore();}
  }
  return {roster,drive};
}
