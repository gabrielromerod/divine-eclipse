// A successful base receipt must concern this journal. DLP API 3.1.0 supports full and differential writes.
import {GetCommitmentSignature} from '@magicblock-labs/ephemeral-rollups-sdk';
import {check,addresses,delegation,validator} from './layout.mjs';
import {journalState} from './accounts.mjs';
import {verifyAttempt} from './evidence.mjs';

export function matchesJournal(q,j){
  return j?.sequence===q.sequence && j.root===q.root && j.index===q.index && j.sealed===q.finish;
}

export function matchesCommit(q,tx,fromSdk=false){
  if(!tx?.meta || tx.meta.err!==null)return false;
  const m=tx.transaction.message;
  const keys=m.getAccountKeys({accountKeysFromLookups:tx.meta.loadedAddresses});
  const {log}=addresses(q);
  for(const ix of m.compiledInstructions){
    if(!keys.get(ix.programIdIndex)?.equals(delegation))continue;
    const [signer,account]=ix.accountKeyIndexes;
    if(!keys.get(account)?.equals(log) || !keys.get(signer)?.equals(validator) || !m.isAccountSigner(signer))continue;
    const bytes=Buffer.from(ix.data);
    if(bytes.length<8)continue;
    const kind=Number(bytes.readBigUInt64LE(0));
    if(![1,2,13,16,17,21,22].includes(kind))continue;
    // An SDK-resolved differential/buffer instruction is bound by both the scheduled signature
    // and the separately read base state. Never guess a history link for an opaque diff.
    let payload;
    if(kind===21&&bytes.length>=32&&bytes[25]===0)payload=bytes.subarray(32);
    if(kind===1&&bytes.length>=29&&bytes.readUInt32LE(25)===114)payload=bytes.subarray(29);
    if(!payload)return fromSdk;
    if(payload.length!==114)continue;
    try{
      if(matchesJournal(q,journalState({owner:delegation,data:payload},q)))return true;
    }catch{ /* An earlier, unrelated commit is not proof. */ }
  }
  return false;
}

export async function locateCommit(base,q,signature=''){
  const {log}=addresses(q);
  const lookup=async s=>base.getTransaction(s,{commitment:'confirmed',maxSupportedTransactionVersion:0});
  if(signature){
    const tx=await lookup(signature);
    if(tx){
      check(tx.transaction.signatures[0]===signature && matchesCommit(q,tx,true),'COMMIT_MISMATCH');
      return signature;
    }
  }
  const recent=await base.getSignaturesForAddress(log,{limit:8},'confirmed');
  for(const row of recent){
    if(row.err)continue;
    const tx=await lookup(row.signature);
    if(tx?.transaction.signatures[0]===row.signature && matchesCommit(q,tx))return row.signature;
  }
  return '';
}

export async function baseCommit(base,er,read,q,signature,wire){
  verifyAttempt(q,wire,signature);
  const {committed}=await read({...q,baseOnly:true});
  if(!committed || committed.index<q.index)return {status:'pending'};
  check(matchesJournal(q,committed),'COMMIT_MISMATCH');
  // Prefer a full-state receipt. Missing ER transaction history need not block a returned journal.
  let landed=await locateCommit(base,q);
  if(!landed){
    const scheduled=await GetCommitmentSignature(signature,er);
    landed=await locateCommit(base,q,scheduled);
  }
  return {status:landed?'confirmed':'pending',landed};
}
