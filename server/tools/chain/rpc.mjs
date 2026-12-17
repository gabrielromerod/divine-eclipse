import {Connection,Transaction} from '@solana/web3.js';
import {GetCommitmentSignature} from '@magicblock-labs/ephemeral-rollups-sdk';
import {AccountLayout, TOKEN_PROGRAM_ID} from '@solana/spl-token';
import {addresses,ata,check,baseUrl,erUrl,genesis,program,mint,validator,treasury,delegation} from './layout.mjs';
import {canonical,bots} from './transactions.mjs';
import {roomState,journalState} from './accounts.mjs';

const settings={commitment:'confirmed',disableRetryOnRateLimit:true,
  fetch:(url,args)=>fetch(url,{...args,redirect:'error',signal:AbortSignal.timeout(9000)})};
export const base=new Connection(baseUrl,settings);
export const rollup=new Connection(erUrl,settings);
let last=0,erChecked=0;
export async function guard(needEr=false,executable=true){
  if(Date.now()-last>20000){
    check(await base.getGenesisHash()===genesis,'WRONG_CLUSTER');
    if(executable){
      const info=await base.getAccountInfo(program,'confirmed');
      check(info?.executable,'PROGRAM_UNAVAILABLE');
      last=Date.now();
    }
  }
  if(needEr&&Date.now()-erChecked>20000){
    const res=await fetch(erUrl,{method:'POST',headers:{'Content-Type':'application/json'},redirect:'error',
      body:JSON.stringify({jsonrpc:'2.0',id:1,method:'getIdentity',params:[]}),signal:AbortSignal.timeout(8000)});
    check((await res.json()).result?.identity===validator.toString(),'WRONG_VALIDATOR');
    erChecked=Date.now();
  }
}
export async function read(q){
  const {room,log}=addresses(q);
  const [r,l]=await base.getMultipleAccountsInfo([room,log],'confirmed');
  check(!!r===!!l,'INCOMPLETE_ACCOUNTS');
  const receipts=roomState(r,q);
  const committed=l&&l.owner.equals(delegation)&&!l.data.some(Boolean)?null:journalState(l,q);
  let active=null;
  if(l?.owner.equals(delegation)&&!q.baseOnly){
    await guard(true);
    const info=await rollup.getAccountInfo(log,'confirmed');
    if(info&&info.owner.equals(program))active=journalState(info,q);
  }
  return {room:receipts,committed,active,ledger:log.toString(),table:room.toString()};
}
export async function funds(){
  const people=[treasury,...bots().map(b=>b.publicKey)];
  const infos=await base.getMultipleAccountsInfo(people.flatMap(p=>[p,ata(p)]),'confirmed');
  const wallets=people.map((p,i)=>{
    const coin=infos[2*i+1];
    let amount=0;
    if(coin){
      check(coin.owner.equals(TOKEN_PROGRAM_ID));
      const a=AccountLayout.decode(coin.data);
      check(a.mint.equals(mint)&&a.owner.equals(p)&&a.state===1);
      amount=Number(a.amount);check(Number.isSafeInteger(amount));
    }
    return {wallet:p.toString(),amount,lamports:infos[2*i]?.lamports??0};
  });
  return {wallets};
}
export async function receipt(c,signature,height){
  const options={searchTransactionHistory:true};
  const fetchStatus=async()=>(await c.getSignatureStatuses([signature],options)).value[0];
  let value=await fetchStatus();
  if(!value && Number.isSafeInteger(height)&&height>0&&await c.getBlockHeight('finalized')>height){
    value=await fetchStatus();
    if(!value)return 'expired';
  }
  if(!value)return 'missing';
  if(value.confirmationStatus!=='finalized'&&value.confirmationStatus!=='confirmed')return 'pending';
  return value.err?'failed':'confirmed';
}
export async function baseCommit(signature){
  const landed=await GetCommitmentSignature(signature,rollup);
  const status=await receipt(base,landed,0);
  return {status,landed};
}

// Only accept the double-signed program instruction for this exact match and seat.
export async function findDeposit(q){
  check(q.op==='deposit'&&q.mode==='solana');
  const {room}=addresses(q);
  for(const row of await base.getSignaturesForAddress(room,{limit:24},'confirmed')){
    if(row.err)continue;
    const info=await base.getTransaction(row.signature,{commitment:'confirmed',maxSupportedTransactionVersion:0});
    if(!info||info.meta?.err||info.version===0)continue;
    const tx=Transaction.populate(info.transaction.message,info.transaction.signatures);
    const ix=tx.instructions[0];
    if(!ix?.programId.equals(program)||ix.data.length!==25)continue;
    const until=Number(ix.data.readBigInt64LE(17));
    const expected=canonical({...q,until},tx.recentBlockhash);
    if(tx.serializeMessage().equals(expected.serializeMessage())&&tx.verifySignatures())
      return {signature:row.signature};
  }
  return {signature:''};
}
