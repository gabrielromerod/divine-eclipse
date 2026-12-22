import {test} from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {guardReuse} from './acceptance-report.mjs';
import {localProof} from './local-proof.mjs';

const run=tag=>({modeKey:'key'+tag,room:{id:'m1'},proof:{roomAddress:'addr'+tag,ledgerAddress:'log'+tag,
  proofs:['open','ticket','delegate','checkpoint','return','settle'].map(op=>({operation:op,signature:op+tag,
    baseSignature:op==='checkpoint'?'base'+tag:''}))}});

test('isolated database names may repeat, program rooms and payments cannot',()=>{
  const first=run('first'),second=run('second'),claim=guardReuse();
  claim(first);
  assert.throws(()=>claim(first));
  for(const edit of [
    r=>r.modeKey=first.modeKey,
    r=>r.proof.roomAddress=first.proof.roomAddress,
    r=>r.proof.ledgerAddress=first.proof.ledgerAddress,
    r=>r.proof.proofs[1].signature=first.proof.proofs[1].signature,
    r=>r.proof.proofs[3].baseSignature=first.proof.proofs[3].baseSignature,
    r=>r.proof.proofs[5].signature=first.proof.proofs[5].signature,
    r=>r.proof.proofs[5].signature=r.proof.proofs[1].signature]){
    const modified=structuredClone(second);
    edit(modified);
    assert.throws(()=>claim(modified));
  }
  claim(second);
});

test('independent replay matches the seven saved journals and excludes A08 and every rehearsal',()=>{
  const saved=JSON.parse(readFileSync(new URL('../../../tests/fixtures/online/automated/local-proof.json',import.meta.url)));
  const first=localProof();
  assert.deepEqual(first,saved);
  assert.deepEqual(localProof(),first);
  assert.equal(first.local.length,7);
  assert.ok(first.local.every(r=>r.participants.length===4&&r.residue===0&&r.mode==='simulated'));
  assert.equal(first.requiresSeparateAnchoredVerification.length,13);
  assert.ok(!first.local.some(r=>r.id==='A08'));
});
