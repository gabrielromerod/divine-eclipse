// An isolated loader rehearsal with synthetic accounts. No RPC and no persistent keys.
import assert from 'node:assert/strict';
import {LiteSVM,FailedTransactionMetadata} from 'litesvm';
import {Transaction, PublicKey, SystemProgram} from '@solana/web3.js';
import {readFileSync} from 'node:fs';
import {hash,program,treasury} from './layout.mjs';
import {binaryHash,programData} from './program-identity.mjs';
import {chunk,sizes,deployment,verifyStaged} from './loader.mjs';

const vm=new LiteSVM().withSigverify(false).withTransactionHistory(0n);
// Reproduce observed Devnet rent. The VM default uses an older, more expensive schedule.
const terms=vm.getRent();terms.lamportsPerByteYear=2575n;terms.exemptionThreshold=1;vm.setRent(terms);
const bytes=readFileSync(new URL('../../secrets/sbf/divine_ledger.so',import.meta.url));
const buffer=new PublicKey(hash('in-memory deployment fixture'));
const rents=sizes.map(n=>Number(vm.minimumBalanceForRentExemption(BigInt(n))));
const {plan,cost}=deployment(buffer,bytes,rents);
const account=k=>{
  const v=vm.getAccount(k);
  return v&&{...v,data:Buffer.from(v.data)};
};
const read=()=>[program,programData,buffer].map(account);
vm.setAccount(treasury,{owner:SystemProgram.programId,data:Buffer.alloc(0),executable:false,lamports:cost.required});
let size=0;
assert.equal(plan.length,cost.writes+2);
assert.equal(new Set(plan.map(p=>p.id)).size,plan.length);
assert.throws(()=>deployment(buffer,Buffer.alloc(bytes.length),rents),/PROGRAM_MISMATCH/);
verifyStaged(read(),bytes,-1,false);
for(const [i,op] of plan.entries()){
  const tx=new Transaction({feePayer:treasury,recentBlockhash:vm.latestBlockhash()}).add(...op.instructions);
  const wire=tx.serialize({requireAllSignatures:false,verifySignatures:false});
  assert.ok(wire.length<=1232);
  size=Math.max(size,wire.length);
  const res=vm.sendTransaction(tx);
  if(res instanceof FailedTransactionMetadata)throw Error(op.id+' '+res.err()+' '+res.meta().logs().slice(-5));
  if(i===1){
    const a=read();a[2].data[45]^=1;
    assert.throws(()=>verifyStaged(a,bytes,chunk,false),/UNEXPECTED_BYTES/);
    const b=read();b[2].data[5]^=1;
    assert.throws(()=>verifyStaged(b,bytes,chunk,false),/BUFFER_AUTHORITY/);
  }
  if([0,1,Math.floor(plan.length/2),plan.length-2].includes(i))
    verifyStaged(read(),bytes,Math.min(i*chunk,bytes.length),false);
}
verifyStaged(read(),bytes,bytes.length,true);
assert.ok(account(treasury).lamports>=cost.reserve);
assert.throws(()=>verifyStaged(read(),bytes,bytes.length,false),/ALREADY_DEPLOYED/);
console.log('LiteSVM loader v3 fixture. Synthetic rent and balances. No external submission.');
console.log(JSON.stringify({binaryHash,bytes:bytes.length,writes:cost.writes,transactions:plan.length,
  largestWire:size,capacity:sizes[2]-45,bufferReclaimed:!account(buffer),programVerified:true}));
