// Read-only proof of settlement for both modes. Refuse missing, ambiguous or unrelated signatures.
import assert from 'node:assert/strict';
import {setTimeout as pause} from 'node:timers/promises';
import {GetCommitmentSignature} from '@magicblock-labs/ephemeral-rollups-sdk';
import {base,rollup,guard,read} from './rpc.mjs';
import {matchesCommit,commitTransaction} from './commit-proof.mjs';
import {verifyReceipt} from './evidence.mjs';
import {plan,verifyState} from './audit-plan.mjs';
export {digest} from './audit-book.mjs';

export async function verifyRun(report){
  const audit=plan(report);
  await guard(true);
  const state=await read({...audit.q,baseOnly:true});
  verifyState(audit,state);
  const signatures=audit.jobs.map(({proof:p})=>p.baseSignature||p.signature);
  const {value}=await base.getSignatureStatuses(signatures,{searchTransactionHistory:true});
  assert.equal(value.length,signatures.length);
  assert.ok(value.every(s=>s&&s.err===null&&['confirmed','finalized'].includes(s.confirmationStatus)));
  for(const [i,{request:q,proof:p}] of audit.jobs.entries()){
    // Public Devnet advertised a ten-read budget for getTransaction in the Blitz audit.
    // Pace only the offline receipt scan, leaving the live settlement worker independent.
    if(i>0)await pause(1250);
    const tx=p.baseSignature?await commitTransaction(base,signatures[i]):
      await base.getTransaction(signatures[i],{commitment:'confirmed',maxSupportedTransactionVersion:0});
    assert.ok(tx?.meta&&tx.meta.err===null&&tx.transaction.signatures[0]===signatures[i]);
    if(!p.baseSignature)verifyReceipt(q,p.signature,tx);
    else if(!matchesCommit(q,tx)){
      // Opaque commits need an independent binding to the scheduled transaction.
      assert.equal(await GetCommitmentSignature(p.signature,rollup),p.baseSignature);
      assert.ok(matchesCommit(q,tx,true));
    }
  }
  const {room}=state;
  return {mode:audit.q.mode,programRoot:room.root,received:room.amounts,reserve:room.reserve,
    credits:audit.due,ledgerReserve:audit.reserve,unallocated:0,events:audit.events.length,
    checkpoints:report.checkpoints.length,verifiedBaseSignatures:signatures.length};
}
