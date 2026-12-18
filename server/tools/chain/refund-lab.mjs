// Test an interrupted funding window using the release API and two private in-memory VMs.
import assert from 'node:assert/strict';
import {join,resolve} from 'node:path';
import {existsSync,readFileSync,writeFileSync} from 'node:fs';
import {until} from '../online/network.mjs';
import {offlineHost} from './disposable-host.mjs';
import {offeredTicket} from './headless-players.mjs';
import {cohort} from './disposable-seats.mjs';
import {refundReport} from './refund-report.mjs';

assert.equal(process.argv.length,4);
const file=resolve(process.argv[3]);
const {roster,enter,deposit}=cohort();
const {base,stop,adapter,database,drive}=await offlineHost(resolve(process.argv[2]),file,false,roster);
const once=(name)=>writeFileSync(join(adapter,name),'test',{flag:'wx',mode:0o600});
const proof=u=>u.api(u.url+'/proof');
try{
  once('delay-second-receipt');
  const {cfg,users}=await enter(base);
  const [early,late,expired,absent]=users;
  const room=()=>early.api(early.url);
  const outcome=u=>u.api(u.url+'/settlement');
  const trace=()=>readFileSync(join(adapter,'trace'),'utf8').trim().split('\n').map(JSON.parse);
  const active=async()=>{
    const p=await proof(early);
    if(p.status==='held')throw Error('Unexpected hold '+p.reason);
    return p;
  };
  assert.equal(cfg.fundingSeconds,60);
  const a=await deposit(early,0);
  await until(async()=>(await room()).players[0].paid,'Initial payment missing',25);
  console.log('First ticket plus 1.00 test stake accepted');
  await offeredTicket(expired);
  const b=await deposit(late,1);
  assert.notEqual(a.signature,b.signature);
  await until(()=>existsSync(join(adapter,'trace'))&&trace().some(t=>t.event==='defer-second'),
    'No landing for the second ticket',25);
  await until(async()=>(await active()).status==='delayed','No interrupted proof',20);
  assert.equal((await room()).state,'Funding');
  assert.deepEqual((await room()).players.map(p=>p.paid),[true,false,false,false]);
  await drive('clock/advance',{seconds:cfg.fundingSeconds});
  assert.equal((await room()).state,'Cancelled');
  assert.deepEqual((await outcome(early)).payouts,{[early.wallet]:3_000_000});
  const pending=await active();
  assert.equal(pending.pendingAmount,3_000_000);
  assert.ok(!pending.anchored&&!pending.payout&&!pending.settlement);
  assert.equal((await proof(absent)).pendingAmount,0);
  assert.equal((await proof(late)).pendingAmount,0);
  await assert.rejects(()=>expired.api(expired.url+'/payment-confirm',{signature:'expired'}),
    e=>e.code==='PAYMENT_EXPIRED');
  console.log('Cancelled at the funding deadline. No transfer while proof is delayed.');
  once('available');
  await until(async()=>(await active()).anchored,'Refund not verified',75);
  assert.equal((await a.confirm()).payment,'Collected');
  assert.equal((await b.confirm()).payment,'Collected');
  const snapshots=[];
  for(const u of users)snapshots.push({result:await outcome(u),proof:await proof(u)});
  const ledger=await early.api(early.url+'/ledger');
  const output=refundReport(database,roster,ledger,snapshots,[a.signature,b.signature],trace());
  const edits=[
    ({snapshots:s})=>s[0].result.payouts[late.wallet]++,
    ({snapshots:s})=>s[1].proof.ticket=s[0].proof.ticket,
    ({snapshots:s})=>s[2].proof.payout=s[1].proof.payout,
    ({snapshots:s})=>s[3].result.platformReserve++,
    ({ledger:l})=>l[2].entries[0].amount++,
    ({trace:t})=>t.push({event:'applied',op:'settle'})
  ];
  for(const change of edits){
    const altered=structuredClone({ledger,snapshots,trace:trace()});
    change(altered);
    assert.throws(()=>refundReport(database,roster,altered.ledger,altered.snapshots,[a.signature,b.signature],altered.trace),
      e=>e.code==='ERR_ASSERTION');
  }
  output.invalidEvidenceRejected=edits.length;
  writeFileSync(file,JSON.stringify(output,null,2)+'\n',{flag:'wx'});
  console.log('Late deposit returned once. Four seat views verified.',output.events,output.refunds);
}finally{await stop();}
