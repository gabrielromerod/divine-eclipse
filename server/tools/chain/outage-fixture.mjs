// Local test library only. There is no worker entry point or private key.
// The test-only harness gives this module a single four-guest simulated room.
// Signatures are deliberately invalid labels. No network requests or chain submission.
import {existsSync,appendFileSync} from 'node:fs';
import {createInterface} from 'node:readline';
import assert from 'node:assert/strict';
import {hash} from './layout.mjs';
import {vmRoom} from './room-fixture.mjs';
export async function isolated(snapshot){
  assert.equal(process.argv[2],'devnet-stdio');
  assert.ok(existsSync('disposable.local'));
  const vm=vmRoom(snapshot);
  const receipts=new Set();
  function respond({action,job:q,signature,wire}){
    assert.equal(q.mode,'simulated');
    assert.deepEqual(q.players.slice().sort(),[0,1,2,3].map(n=>'outage-'+n));
    const trace=(event)=>appendFileSync('trace',JSON.stringify({event,op:q.op,index:q.index,sequence:q.sequence})+'\n');
    if(!existsSync('available')){
      assert.equal(action,'inspect');
      trace('unavailable');
      return {error:'PROGRAM_UNAVAILABLE'};
    }
    if(action==='inspect')return vm.inspect(q);
    assert.ok(['open','delegate','write','checkpoint','return','settle'].includes(q.op));
    const tx=vm.transaction(q);
    const label='offline:'+hash(tx.serializeMessage()).toString('hex');
    if(action==='prepare')return {wire:label,height:100,signature:label};
    assert.equal(signature,label);
    if(action==='status')return {status:receipts.has(label)?'confirmed':'missing'};
    assert.equal(wire,label);
    if(action==='commit'||action==='evidence'){
      assert.ok(receipts.has(label));
      return {status:'confirmed',signature:label,landed:action==='commit'?'offline-base:'+label:''};
    }
    assert.equal(action,'broadcast');
    assert.ok(!receipts.has(label),'Worker repeated a landed transaction');
    vm.apply(q);
    receipts.add(label);
    trace('applied');
    if(q.op==='settle'){
      trace('lost-response');
      return {error:'BRIDGE_TIMEOUT'};
    }
    return {status:'pending'};
  }
  for await(const line of createInterface({input:process.stdin,terminal:false})){
    try{console.log(JSON.stringify(respond(JSON.parse(line))));}
    catch(e){
      // Limit diagnostics to a source line. Never persist wire or request data.
      const location=e.stack?.match(/outage-fixture\.mjs:(\d+)/)?.[1]??'?';
      appendFileSync('trace',JSON.stringify({event:'rejected',location})+'\n');
      console.log('{"error":"PROOF_MISMATCH"}');
    }
  }
}
