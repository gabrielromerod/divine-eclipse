import {test} from 'node:test';
import assert from 'node:assert/strict';
import {binaryHash} from './program-identity.mjs';
import {checkStamp} from './lab-build.mjs';

test('a funded run records the system clock, approved program and six compiled assemblies',()=>{
  const dlls=Object.fromEntries(['MatchLab','Api','Core','Combat','Persistence','Solana'].map(k=>[k,'ab'.repeat(32)]));
  const build={clock:'system',programSha256:binaryHash,dlls};
  checkStamp(build);
  assert.throws(()=>checkStamp({...build,clock:'manual'}));
  assert.throws(()=>checkStamp({...build,programSha256:'00'.repeat(32)}));
  assert.throws(()=>checkStamp({...build,dlls:{...dlls,Combat:'none'}}));
  for(const name of Object.keys(dlls)){
    const copy=structuredClone(build);
    delete copy.dlls[name];
    assert.throws(()=>checkStamp(copy));
  }
});
