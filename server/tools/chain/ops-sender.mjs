// The caller fixes the instructions and verifies the ledger before the first call and after recovery.
// Persist before broadcast, reconcile by signature, and fail closed on expiry or uncertainty.
import {Transaction} from '@solana/web3.js';
import bs58 from 'bs58';
import {setTimeout as wait} from 'node:timers/promises';
import {join} from 'node:path';
import {existsSync} from 'node:fs';
import {read,save,summary} from './ops-io.mjs';
import {treasury,check,genesis} from './layout.mjs';

const build=(op,bh)=>new Transaction({feePayer:treasury,recentBlockhash:bh}).add(...op.instructions);
export function verifyAttempt(op,attempt){
  const {wire,height,signature,fee}=attempt;
  const tx=Transaction.from(Buffer.from(wire,'base64'));
  check(tx.serializeMessage().equals(build(op,tx.recentBlockhash).serializeMessage())&&tx.verifySignatures()
    &&tx.serialize().toString('base64')===wire&&bs58.encode(tx.signature)===signature,'INVALID_SIGNATURE');
  check(Number.isSafeInteger(fee)&&fee>0&&fee<=10000*tx.signatures.length&&Number.isSafeInteger(height)&&height>0,
    'INVALID_FEE');
  return tx;
}
async function prepare(connection,op,signers){
  const latest=await connection.getLatestBlockhash('confirmed');
  const tx=build(op,latest.blockhash);
  const message=tx.compileMessage();
  const {value:fee}=await connection.getFeeForMessage(message,'confirmed');
  check(Number.isSafeInteger(fee)&&fee>0&&fee<=10000*message.header.numRequiredSignatures,'REVIEW_FEES');
  tx.sign(...signers);
  const attempt={signature:bs58.encode(tx.signature),height:latest.lastValidBlockHeight,fee,
    wire:tx.serialize().toString('base64')};
  verifyAttempt(op,attempt);
  return attempt;
}

export async function lookup(connection,record){
  const query=async()=>(await connection.getSignatureStatuses([record.signature],
    {searchTransactionHistory:true})).value[0];
  let result=await query();
  if(!result&&await connection.getBlockHeight('finalized')>record.height){
    result=await query();
    check(result,'EXPIRED_REVIEW_REQUIRED');
  }
  if(result?.err)throw Error('CHAIN_REJECTED');
  return result;
}

function path(dir,op,kind){
  check(/^[a-z0-9-]+$/.test(op.id));
  return join(dir,op.id+'.'+kind+'.json');
}
export function prior(dir,op){
  const f=path(dir,op,'signed');
  if(!existsSync(f))return null;
  const a=read(f);
  check(a.id===op.id&&a.purpose===op.purpose,'INTENT_CHANGED');
  verifyAttempt(op,a);
  return a;
}

export async function execute(connection,dir,op,signers,ready,delay=1250){
  check(await connection.getGenesisHash()===genesis,'WRONG_CLUSTER');
  const saved=path(dir,op,'confirmed');
  const previous=prior(dir,op);
  check(!existsSync(saved)||previous,'MISSING_INTENT');
  let attempt=previous;
  if(!attempt){
    await ready();
    attempt=await prepare(connection,op,signers);
    save(path(dir,op,'signed'),{...attempt,id:op.id,purpose:op.purpose});
  }
  let status=previous?await lookup(connection,attempt):null;
  if(!status){
    check(!existsSync(saved),'LOST_RECEIPT');
    if(previous)await ready();
    check((await connection.getBlockHeight('confirmed'))<=attempt.height,'EXPIRED_REVIEW_REQUIRED');
    // Let the RPC relay these exact bytes until delivery or expiry. Never sign again here.
    const sent=await connection.sendRawTransaction(Buffer.from(attempt.wire,'base64'),
      {skipPreflight:false,preflightCommitment:'confirmed'});
    check(sent===attempt.signature,'SIGNATURE_MISMATCH');
  }
  for(let i=0;i<48;i++){
    if(status&&['confirmed','finalized'].includes(status.confirmationStatus)){
      const proof={...summary(op,attempt),slot:status.slot,fee:attempt.fee};
      if(existsSync(saved)){
        const stored=read(saved);
        check(JSON.stringify(stored)===JSON.stringify(proof),'RECEIPT_MISMATCH');
      }else save(saved,proof);
      return proof;
    }
    await wait(delay);status=await lookup(connection,attempt);
  }
  throw Error('CONFIRMATION_TIMEOUT');
}
