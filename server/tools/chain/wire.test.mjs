import {strict as assert} from 'node:assert';
import {Keypair} from '@solana/web3.js';
import {hash,treasury,addresses,validator} from './layout.mjs';
import {canonical,verify} from './transactions.mjs';
import {roots} from './accounts.mjs';
const players=[0,1,2,3].map(i=>Keypair.fromSeed(hash('offline-'+i)).publicKey.toString());
const q={mode:'solana',players,id:hash('m1').toString('hex'),amount:2_000_000,seat:0,
  until:64,sequence:0,index:1,root:hash('root').toString('hex'),cancelled:false,
  amounts:[1,2,3,4],reserve:0,rows:[0,1,2,3].map(i=>({id:'x'.repeat(135)+i,digest:hash(''+i).toString('hex')}))};
for(const op of ['open','deposit','delegate','write','checkpoint','return','settle']){
  const tx=canonical({...q,op,finish:op==='return'},validator.toString());
  const wire=tx.serialize({requireAllSignatures:false});
  assert(wire.length<=1232);
  assert.throws(()=>verify({...q,op,finish:op==='return'},wire.toString('base64')));
  if(op==='deposit'){
    assert.equal(tx.feePayer.toString(),players[0]);
    assert.equal(tx.signatures.length,2);
    assert.equal(tx.signatures[1].publicKey.toString(),treasury.toString());
  }
  console.log(op,'bytes',wire.length);
}
assert.notDeepEqual(addresses(q).log,addresses({...q,id:hash('m2').toString('hex')}).log);
assert.throws(()=>canonical({...q,mode:'simulated',op:'deposit'},validator.toString()));
assert.throws(()=>roots(q,[...q.rows,q.rows[0]]));
assert.notDeepEqual(roots(q,q.rows),roots(q,[...q.rows].reverse()));
console.log('Wrong mode, repeated event, wrong signature and ordering guards passed.');
