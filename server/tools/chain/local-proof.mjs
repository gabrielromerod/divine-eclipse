// Public local-only proof. Network and handset evidence require their own independent checks.
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {resolve} from 'node:path';
import {fileURLToPath} from 'node:url';
import {slots} from './acceptance.mjs';
import {replay,sum} from './audit-book.mjs';
import {hash} from './layout.mjs';

const source='b5ae7ff8549fcd64be2507f102b5d674f3a62b12';
const directory=new URL('../../../tests/fixtures/online/',import.meta.url);
function readSlot({id,mode},ids){
  const path='automated/'+id+'.json';
  const content=readFileSync(new URL(path,directory));
  const r=JSON.parse(content), n=Number(id.slice(1))-1;
  assert.equal(r.anchor,'local');assert.equal(r.mode,mode);
  assert.equal(r.id,'m'+(n+1));assert.ok(!ids.has(r.id));ids.add(r.id);
  assert.equal(r.level,['normal','easy','hard'][n%3]);
  const players=r.entryValues.map(p=>({...p,paid:true}));
  assert.equal(players.length,4);assert.equal(r.clients.length,[2,1,3,4][n%4]);
  assert.equal(players.filter(p=>p.wallet.startsWith('bot-')).length,4-r.clients.length);
  assert.equal(new Set(r.clients.map(c=>c.seat)).size,r.clients.length);
  for(const c of r.clients){
    assert.ok(players[c.seat].wallet.startsWith('guest-'+n+'-'));
    assert.equal(c.resumes,c.seat===0&&n%3===0?2:1);
    assert.equal(c.observedLedgerEvents,r.ledger.length);assert.deepEqual(c.errors,[]);
    assert.ok(c.frames>0&&c.steps>0&&c.orders>0);
  }
  const a=replay({mode,modeKey:hash(r.id).toString('hex'),room:{id:r.id,mode,state:'Settled',players},
    receipt:{...r.result,mode},balances:Object.fromEntries(r.allAccounts),ledger:r.ledger});
  assert.equal(r.pot,sum(a.incoming));
  assert.equal(a.events.length,new Set(a.events.map(e=>e.id)).size);
  assert.equal(r.ledger.filter(e=>e.type==='settle_payout').length,1);
  const residue=r.pot-a.reserve-sum(a.due);assert.equal(residue,0);
  return {id,mode,path,sha256:hash(content).toString('hex'),room:r.id,difficulty:r.level,
    events:a.events.length,pot:r.pot,reserve:a.reserve,residue,
    participants:players.map((p,i)=>({alias:p.wallet,entry:a.incoming[i],payout:a.due[i]}))};
}
export function localProof(){
  const ids=new Set();
  const local=slots.filter(s=>s.type==='local').map(row=>readSlot(row,ids));
  const network=slots.filter(s=>s.anchored).map(s=>s.id);
  assert.equal(local.length,7);assert.equal(network.length,13);
  return {scope:'Local ledger only. All units are simulated. Excludes supplemental A08.',
    sourceCommit:source,lab:'server/tools/MatchLab',driver:'server/tools/online/simulated.mjs',local,
    requiresSeparateAnchoredVerification:network};
}
if(process.argv[1]&&resolve(process.argv[1])===fileURLToPath(import.meta.url))
  console.log(JSON.stringify(localProof(),null,2));
