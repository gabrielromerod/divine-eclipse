// Verify confirmed, canonical transactions against their receipts, even after the status cache ages out.
import {Transaction} from '@solana/web3.js';
import bs58 from 'bs58';
import {check,treasury,mint,addresses,ata} from './layout.mjs';
import {verify,canonical} from './transactions.mjs';
import {roots} from './accounts.mjs';

const opts={commitment:'confirmed',maxSupportedTransactionVersion:0};
export function verifyAttempt(q,wire,signature){
  const tx=verify(q,wire);
  check(bs58.encode(tx.signature)===signature,'INVALID_SIGNATURE');
  return tx;
}

export function tokenDeltas(q,info){
  const {sim,players}=addresses(q);
  const {preTokenBalances:pre,postTokenBalances:post}=info.meta;
  if(sim){
    check(!pre?.length&&!post?.length,'TOKEN_MISMATCH');
    return;
  }
  if(q.op!=='deposit'&&q.op!=='settle')return;
  const keys=info.transaction.message.getAccountKeys();
  function amount(owner,rows){
    const matches=rows.filter(x=>keys.get(x.accountIndex)?.equals(ata(owner)));
    if(!matches.length)return null;
    const a=matches[0];
    check(matches.length===1 && a.owner===owner.toString() && a.mint===mint.toString() &&
      a.uiTokenAmount.decimals===6 && /^\d+$/.test(a.uiTokenAmount.amount),'TOKEN_MISMATCH');
    return BigInt(a.uiTokenAmount.amount);
  }
  check(Array.isArray(pre)&&Array.isArray(post),'TOKEN_MISMATCH');
  const values=q.op==='settle'?q.amounts:players.map((_,i)=>i===q.seat?-q.amount:0);
  check(values.length===4&&values.every(Number.isSafeInteger),'TOKEN_MISMATCH');
  const expected=values.map(x=>BigInt(x));
  expected.push(-expected.reduce((a,b)=>a+b,0n));
  for(const [i,p] of [...players,treasury].entries()){
    const a=amount(p,pre),b=amount(p,post);
    if(a===null&&b===null&&expected[i]===0n)continue;
    check(a!==null&&b!==null&&b-a===expected[i],'TOKEN_MISMATCH');
  }
}

export function verifyReceipt(q,signature,info){
  check(info?.meta && info.meta.err===null && info.version!==0 &&
    info.transaction.signatures[0]===signature,'TRANSACTION_MISMATCH');
  const tx=Transaction.populate(info.transaction.message,info.transaction.signatures);
  const intended=canonical(q,tx.recentBlockhash);
  check(tx.serializeMessage().equals(intended.serializeMessage())&&tx.verifySignatures(),'TRANSACTION_MISMATCH');
  tokenDeltas(q,info);
}

export async function evidence(c,q,signature,wire,read){
  verifyAttempt(q,wire,signature);
  if(q.op==='write'){
    // ER transaction history can be pruned. Independently re-read the signed batch's exact end root.
    const {active,committed}=await read(q);
    const state=active??committed;
    if(!state||state.sequence<q.sequence+q.rows.length)return {status:'missing'};
    check(state.sequence===q.sequence+q.rows.length &&
      state.root===roots(q,q.rows,q.root,q.sequence).at(-1),'PROOF_MISMATCH');
    return {status:'confirmed',signature};
  }
  const info=await c.getTransaction(signature,opts);
  if(!info)return lookup(c,q,[signature]);
  verifyReceipt(q,signature,info);
  return {status:'confirmed',signature};
}

// Recover a specific expected room instruction without accepting unrelated token transfers.
export async function lookup(c,q,signatures){
  const {room}=addresses(q);
  for(const row of await c.getSignaturesForAddress(room,{limit:64},'confirmed')){
    if(row.err||!signatures.includes(row.signature))continue;
    const result=await c.getTransaction(row.signature,opts);
    if(!result)continue;
    verifyReceipt(q,row.signature,result);
    return {status:'confirmed',signature:row.signature};
  }
  return {status:'missing'};
}
