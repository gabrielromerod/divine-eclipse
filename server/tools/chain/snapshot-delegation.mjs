// One explicit read-only operation. Keep the public Devnet binary outside source control.
import {writeFileSync} from 'node:fs';
import {Connection,PublicKey} from '@solana/web3.js';
import {genesis,baseUrl,delegation,check,hash} from './layout.mjs';
import {loader} from './program-identity.mjs';

const destination=process.argv[2];
check(process.argv.length===3 && destination.endsWith('.so'),'EXPECTED_UNUSED_SO_PATH');
const c=new Connection(baseUrl,{commitment:'finalized',disableRetryOnRateLimit:true,
  fetch:(u,a)=>fetch(u,{...a,redirect:'error',signal:AbortSignal.timeout(25000)})});
check(await c.getGenesisHash()===genesis,'WRONG_CLUSTER');
const d=PublicKey.findProgramAddressSync([delegation.toBuffer()],loader)[0];
const {context,value:[ex,storage]}=await c.getMultipleAccountsInfoAndContext([delegation,d],'finalized');
check(ex?.executable && ex.owner.equals(loader) && ex.data.length===36 && ex.data.readUInt32LE(0)===2 &&
  ex.data.subarray(4).equals(d.toBuffer()),'UNEXPECTED_LOADER');
check(storage && storage.owner.equals(loader) && !storage.executable &&
  storage.data.readUInt32LE(0)===3,'UNEXPECTED_PROGRAM_DATA');
const bytes=storage.data.subarray(45);
check(bytes.subarray(0,4).toString('hex')==='7f454c46','BAD_ELF');
const meta={cluster:'devnet',at:new Date().toISOString(),slot:context.slot,account:delegation.toString(),
  programData:d.toString(),upgradeSlot:Number(storage.data.readBigUInt64LE(4)),elfDataBytes:bytes.length,
  sha256:hash(bytes).toString('hex')};
writeFileSync(destination,bytes,{mode:0o600,flag:'wx'});
console.log(JSON.stringify(meta,null,2));
