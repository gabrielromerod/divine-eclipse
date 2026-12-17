// Offline guards. No keys, RPCs or broadcasters.
import assert from 'node:assert/strict';
import {spawnSync} from 'node:child_process';
import {readFileSync} from 'node:fs';
import {digest} from './verify-run.mjs';
import {players,assertLogin} from './headless-players.mjs';
import {roots} from './accounts.mjs';
import {hash} from './layout.mjs';
assert.equal(typeof players,'function');
const demo='Sign in to Divine Eclipse: '+'e'.repeat(32)+' (Solana Devnet only)';
assertLogin(demo);
for(const invalid of [null,{},demo+'\n',demo.replace('ee','g0'),demo.replace('ee','ea '),
  demo.replace('Solana Devnet only','simulated'),demo.replace(': ',': arbitrary message ')])
  assert.throws(()=>assertLogin(invalid),/CHALLENGE_REJECTED/);
console.log('Exact Devnet authentication grammar accepted. Seven changed challenges rejected.');
for (let i=1;i<=8;i++){
  const path=new URL('../../../art/evidence/online/automated/A0'+i+'.json',import.meta.url);
  const data=JSON.parse(readFileSync(path,'utf8'));
  const q={mode:data.mode,id:hash(data.id).toString('hex'),players:data.entryValues.map(p=>p.wallet)};
  const rows=data.ledger.map(digest);
  const expected=roots(q,rows);
  assert.equal(expected.length,data.ledger.length+1);
  assert.throws(()=>roots(q,rows.concat(rows[0])));
  data.ledger[0].entries[0].amount+=1;
  assert.notEqual(expected.at(-1),roots(q,data.ledger.map(digest)).at(-1));
}
for (const argv of [[],['run','A00','hard'],['plan','A99','easy'],['run','A09','impossible']]){
  const p=spawnSync(process.execPath,['devnet-lab.mjs',...argv],{cwd:new URL('./',import.meta.url)});
  assert.equal(p.status,1);
  assert.match(p.stderr.toString(),/No verified result/);
}
console.log('8 captured journals checked. Altered values and duplicate IDs detected. Four malformed lab invocations refused.');
