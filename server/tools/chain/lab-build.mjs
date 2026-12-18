// Identify the actual tools used by each network rehearsal or submitted automated receipt.
import {readFileSync} from 'node:fs';
import {join} from 'node:path';
import {fileURLToPath} from 'node:url';
import assert from 'node:assert/strict';
import {hash} from './layout.mjs';
import {binaryHash} from './program-identity.mjs';

export const directory='tools/MatchLab/bin/Debug/net10.0';
const names=['MatchLab','Api','Core','Combat','Persistence','Solana'];
export function stamp(bin=fileURLToPath(new URL('../../'+directory,import.meta.url))){
  const dlls=Object.fromEntries(names.map(name=>[name,hash(readFileSync(join(bin,'Divine.'+name+'.dll'))).toString('hex')]));
  return {clock:'system',programSha256:binaryHash,dlls};
}
export function checkStamp(build){
  assert.equal(build.clock,'system');
  assert.equal(build.programSha256,binaryHash);
  assert.deepEqual(Object.keys(build.dlls).sort(),[...names].sort());
  for(const name of names)assert.match(build.dlls[name],/^[0-9a-f]{64}$/);
}
