// Two isolated VMs. Real game program and pinned public delegation bytecode.
// A test-only receiver checks the ER request. This does not run a network validator.
import {readFileSync} from 'node:fs';
import assert from 'node:assert/strict';
import {AccountLayout} from '@solana/spl-token';
import * as sdk from '@magicblock-labs/ephemeral-rollups-sdk';
import {program,treasury,delegation,validator,ata,addresses,hash} from './layout.mjs';
import {canonical} from './transactions.mjs';
import {roomState,journalState} from './accounts.mjs';
import {sum} from './audit-book.mjs';
import {fixture,read,fake,sha256,sbf} from './journal-fixture.mjs';
import {validatorFixture} from './validator-fixture.mjs';
import {FixtureVM,FailedTransactionMetadata} from './fixture-vm.mjs';

assert.equal(process.argv.length,3,'Pass the path to the pinned public DLP snapshot');
const dlp=readFileSync(process.argv[2]);
const dlpHash=hash(dlp).toString('hex');
assert.equal(dlpHash,'8ec3eb6ada13b8796710f30c180bc732bbfc6283454469b8e16c7422155fb467');
const probe=readFileSync(new URL('../../secrets/checkpoint-probe/checkpoint_probe.so',import.meta.url));
const checkpoints=JSON.parse(readFileSync(new URL('../../../tests/fixtures/online/phone/m9/checkpoints.json',import.meta.url)));
assert.equal(checkpoints.room,'m9');
assert.equal(checkpoints.events.length,18);
assert.deepEqual(checkpoints.seconds,checkpoints.events.map((_,i)=>(i+1)*30));

function exercise(mode,stress=false){
  const base=fixture(false),er=new FixtureVM();
  base.addProgram(delegation,dlp);
  er.addProgram(program,sbf);
  er.addProgram(sdk.MAGIC_PROGRAM_ID,probe);
  const {q,incoming,due,reserve,events,roots}=read('m9',mode);
  const {log,room,sim}=addresses(q);
  const d=validatorFixture(base,log);
  const token=w=>Number(AccountLayout.decode(base.getAccount(ata(w)).data).amount);
  const roomInfo=()=>roomState(base.getAccount(room),q);
  const journal=vm=>journalState(vm.getAccount(log),q);
  const maxUnits={},rejected=[];
  function run(vm,op,fields={},reject='',mutate){
    const packet=canonical({...q,op,...fields},vm.latestBlockhash());
    if(mutate)mutate(packet.instructions.at(-1));
    const result=vm.sendTransaction(packet);
    if(result instanceof FailedTransactionMetadata){
      if(reject){rejected.push(reject);return;}
      throw Error(op+' '+result.err()+' '+result.meta().logs().slice(-7));
    }
    assert.equal(reject,'');
    maxUnits[op]=Math.max(maxUnits[op]??0,Number(result.computeUnitsConsumed()));
  }
  run(base,'open');
  const rent=journal(base).lamports;
  if(!sim)incoming.forEach((amount,seat)=>run(base,'deposit',{amount,seat,until:60}));
  const before=base.getAccount(log);
  run(base,'delegate',{},'invalid delegation record',ix=>ix.keys[3].pubkey=fake[0]);
  assert.deepEqual(base.getAccount(log),before); // Includes rollback of the native fee transfer.
  assert.ok(!roomInfo().delegated && !base.getAccount(d.record));
  assert.equal(token(treasury),sim?0:sum(incoming));
  run(base,'delegate');
  assert.ok(roomInfo().delegated && !journal(base).owned);
  const record=base.getAccount(d.record);
  assert.ok(sdk.parseDelegationRecordAccount(record).validator.equals(validator));
  assert.ok(record.data.subarray(40,72).equals(program.toBuffer()));
  const original=base.getAccount(log);
  run(base,'delegate',{},'second delegation');
  assert.deepEqual(base.getAccount(log),original);
  assert.equal(original.lamports-rent,12_000_000);
  er.setAccount(log,{...original,owner:program});
  er.setAccount(treasury,base.getAccount(treasury));
  er.setAccount(sdk.MAGIC_CONTEXT_ID,{owner:sdk.MAGIC_PROGRAM_ID,data:Buffer.alloc(41),executable:false,lamports:3_000_000});
  er.setAccount(sdk.magicFeeVaultPdaFromValidator(validator),d.vault);
  const settlement={sequence:events.length,root:roots.at(-1),amounts:due,reserve,cancelled:false};
  // Stretch the last observed m9 prefix to the 16-minute boundary. Only this
  // synthetic schedule injects a published live fee from commit 26 onward.
  const extra=stress?Array(32-checkpoints.events.length).fill(checkpoints.events.at(-1)):[];
  const points=[...checkpoints.events,...extra,events.length];
  let modeledFees=0;
  let cursor=0;
  const commits=[];
  for(const [i,n] of points.entries()){
    const index=i+1,finish=index===points.length,op=finish?'return':'checkpoint';
    assert.ok(n>=cursor && n<=events.length);
    while(cursor<n){
      const rows=events.slice(cursor,Math.min(cursor+4,n));
      run(er,'write',{sequence:cursor,root:roots[cursor],rows});
      cursor+=rows.length;
    }
    const request={...q,op,sequence:n,root:roots[n],index,finish};
    if(i===0){
      const prior=er.getAccount(log);
      run(er,op,{...request,index:2},'skipped checkpoint');
      run(er,op,request,'wrong vault',ix=>ix.keys[2].pubkey=d.record);
      assert.deepEqual(er.getAccount(log),prior);
    }
    run(er,op,request);
    if(stress&&index>=26){
      const prior=er.getAccount(log);
      er.setAccount(log,{...prior,lamports:prior.lamports-1_000_000});
      modeledFees+=1_000_000;
    }
    const active=er.getAccount(log);
    assert.deepEqual(er.getAccount(sdk.MAGIC_CONTEXT_ID).data,active.data.subarray(73,114));
    const cost=i===0||i===9?d.split(request,active):{units:d.finalize(request,active)};
    const state=journal(base);
    assert.equal(state.lamports,active.lamports);
    assert.deepEqual([state.sequence,state.root,state.index,state.sealed,state.owned],[n,roots[n],index,finish,false]);
    commits.push({index,events:n,finish,...cost});
  }
  run(base,'settle',settlement,'before ownership returned');
  assert.equal(token(treasury),sim?0:sum(incoming));
  const returnUnits=d.undelegate();
  assert.equal(base.getAccount(d.record),null);
  assert.equal(base.getAccount(d.metadata),null);
  assert.ok(journal(base).owned && journal(base).sealed);
  assert.deepEqual(base.getAccount(log).data,er.getAccount(log).data);
  const unused=journal(base).lamports-rent;
  assert.equal(unused,12_000_000-modeledFees);
  if(stress)assert.equal(unused,4_000_000);
  run(base,'settle',settlement);
  run(base,'settle',settlement,'duplicate settlement');
  assert.equal(journal(base).lamports,rent);
  const result=roomInfo(),none=[0,0,0,0];
  assert.ok(result.closed&&!result.cancelled);
  assert.deepEqual(result.received,sim?none:incoming);
  assert.deepEqual(result.amounts,sim?none:due);
  assert.equal(result.reserve,sim?0:reserve);
  assert.equal(token(treasury),result.reserve);
  assert.deepEqual(fake.map(token),due.map((n,i)=>20_000_000+(sim?0:n-incoming[i])));
  const residual=sum(result.received)-sum(result.amounts)-result.reserve;
  assert.equal(residual,0);
  if(stress)return {mode,syntheticIntervals:extra.length,totalCommits:commits.length,modeledFees,
    unusedBeforeSettlement:unused,afterSettlement:journal(base).lamports-rent,residual,payouts:result.amounts,root:result.root};
  return {mode,room:'m9',rows:cursor,commits,returnUnits,maxUnits,rejected,root:result.root,received:result.received,
    payouts:result.amounts,reserve:result.reserve,residual};
}
console.log(JSON.stringify({scope:'Local only. No signatures, real tokens or validator. CPI probe replaces the native scheduler. No acceptance credit.',
  sha256,dlpHash,receiverHash:hash(probe).toString('hex'),runs:['simulated','solana'].map(m=>exercise(m)),
  stress:['simulated','solana'].map(m=>exercise(m,true))},null,2));
