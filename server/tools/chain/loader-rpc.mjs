// Long deployments make thousands of reads. Keep the game worker on its own retry schedule.
import {Connection} from '@solana/web3.js';
import {setTimeout as wait} from 'node:timers/promises';
import {baseUrl,check} from './layout.mjs';

const reads=new Set(['getGenesisHash','getLatestBlockhash','getFeeForMessage','getBlockHeight',
  'getSignatureStatuses','getMultipleAccounts','getSlot','getBalance','getMinimumBalanceForRentExemption']);

export async function request(url,args,pause=wait){
  check(url===baseUrl||url===baseUrl+'/','WRONG_CLUSTER');
  const {method}=JSON.parse(args.body);
  const read=reads.has(method);
  check(read||method==='sendTransaction','UNEXPECTED_RPC');
  for(let i=0;;i++){
    let res;
    try{
      res=await fetch(url,{...args,redirect:'error',signal:AbortSignal.timeout(9000)});
    }catch{
      if(!read||i===1)throw Error(read?'RPC_READ_FAILED':'CHECK_SIGNED_RECEIPT');
      await pause(2000);
      continue;
    }
    if(res.ok)return res;
    await res.body?.cancel();
    const throttled=res.status===429;
    const transient=[408,429,500,502,503,504].includes(res.status);
    if(!read||i===1||!transient)throw Error(throttled?'RPC_RATE_LIMIT':read?'RPC_READ_FAILED':'CHECK_SIGNED_RECEIPT');
    const hint=res.headers.get('retry-after');
    const ms=hint&&(/^\d+$/.test(hint)?Number(hint)*1000:Date.parse(hint)-Date.now());
    check(!ms||ms<=60000,'RPC_RATE_LIMIT');
    await pause(Math.max(throttled?10000:2000,ms||0));
  }
}

export const base=new Connection(baseUrl,{commitment:'confirmed',disableRetryOnRateLimit:true,fetch:request});
