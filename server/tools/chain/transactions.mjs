import {Keypair,Transaction,ComputeBudgetProgram,SystemProgram} from '@solana/web3.js';
import {statSync,readFileSync,lstatSync} from 'node:fs';
import bs58 from 'bs58';
import {addresses,check,treasury,open,deposit,delegate,write,commit,settle} from './layout.mjs';

const keys=new Map();
function account(name){
  if(!keys.has(name)){
    check(/^treasury$|^bot[1-4]$/.test(name),'SIGNER_FORBIDDEN');
    const folder=new URL('../../secrets/',import.meta.url);
    const file=new URL(name+'.key.json',folder);
    check(lstatSync(file).isFile()&&lstatSync(folder).isDirectory()&&(statSync(file).mode&0o077)===0,'SIGNER_PERMISSIONS');
    const data=JSON.parse(readFileSync(file,'utf8'));
    check(data.length===64&&data.every(n=>Number.isInteger(n)&&n>=0&&n<=255),'INVALID_SIGNER');
    keys.set(name,Keypair.fromSecretKey(Uint8Array.from(data)));
  }
  return keys.get(name);
}
export const bots=()=>[1,2,3,4].map(n=>account('bot'+n));
export const ephemeral=q=>q.op==='write'||q.op==='checkpoint'||q.op==='return';
export function canonical(q,blockhash){
  const {players,log}=addresses(q);
  const payer=q.op==='deposit'?players[q.seat]:treasury;
  const tx=new Transaction({feePayer:payer,recentBlockhash:blockhash});
  switch(q.op){
    case 'open': tx.add(open(q));break;
    case 'deposit':tx.add(deposit(q));break;
    case 'delegate':
      tx.add(ComputeBudgetProgram.setComputeUnitLimit({units:500000}),
        SystemProgram.transfer({fromPubkey:treasury,toPubkey:log,lamports:12_000_000}),delegate(q));break;
    case 'write':tx.add(write(q));break;
    case 'checkpoint':case 'return':
      check(q.finish===(q.op==='return'));
      tx.add(commit(q));break;
    case 'settle':tx.add(ComputeBudgetProgram.setComputeUnitLimit({units:450000}),settle(q));break;
    default:throw Error('UNSUPPORTED_JOB');
  }
  return tx;
}
export function verify(q,wire,partial=false){
  check(typeof wire==='string'&&wire.length<=1644,'INVALID_WIRE');
  const tx=Transaction.from(Buffer.from(wire,'base64'));
  const expected=canonical(q,tx.recentBlockhash);
  check(tx.serializeMessage().equals(expected.serializeMessage()),'MESSAGE_MISMATCH');
  check(tx.verifySignatures(!partial)&&tx.signatures.some(s=>s.publicKey.equals(treasury)&&s.signature),'INVALID_SIGNATURE');
  return tx;
}
export async function prepare(c,q){
  const {blockhash,lastValidBlockHeight}=await c.getLatestBlockhash('confirmed');
  const tx=canonical(q,blockhash),key=account('treasury');
  check(key.publicKey.equals(treasury),'TREASURY_MISMATCH');
  const quote=q.op==='deposit'&&!q.bot;
  if(q.op==='deposit'){
    check(q.until>=Date.now()/1000-2 && q.until<=Date.now()/1000+62,'TICKET_EXPIRED');
    if(q.bot){
      const seat=bots().find(b=>b.publicKey.equals(tx.feePayer));
      check(seat,'SIGNER_FORBIDDEN');
      tx.partialSign(seat);
    }
  }
  tx.partialSign(key);
  const wire=tx.serialize({requireAllSignatures:!quote}).toString('base64');
  verify(q,wire,quote);
  return {wire,height:lastValidBlockHeight,signature:quote?'':bs58.encode(tx.signature)};
}
export function complete(q,quote,response){
  check(q.op==='deposit'&&!q.bot,'SIGNER_FORBIDDEN');
  const a=verify(q,quote,true);
  const b=verify(q,response);
  check(a.serializeMessage().equals(b.serializeMessage()),'MESSAGE_MISMATCH');
  return {signature:bs58.encode(b.signature),wire:response};
}
