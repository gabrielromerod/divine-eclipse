// First installation only. Agave 4.1.2 loader v3, exact capacity, no upgrade or arbitrary instruction path.
import {SYSVAR_RENT_PUBKEY, SYSVAR_CLOCK_PUBKEY, SystemProgram, TransactionInstruction,
  ComputeBudgetProgram} from '@solana/web3.js';
import {check,program,treasury,u32,u64} from './layout.mjs';
import {binaryLength,binaryHash,loader,programData,checkBinary,checkProgram} from './program-identity.mjs';

export const chunk=944;
export const sizes=[37+binaryLength,36,45+binaryLength];
const meta=(pubkey,isWritable=false,isSigner=false)=>({pubkey,isWritable,isSigner});
const call=(keys,tag,...args)=>new TransactionInstruction({programId:loader,keys,data:Buffer.concat([u32(tag),...args])});
const allocate=(newAccountPubkey,space,lamports)=>SystemProgram.createAccount({
    fromPubkey:treasury,newAccountPubkey,space,lamports,programId:loader});
export const deploymentId='deploy-'+binaryHash.slice(0,16);
export function budget(rent){
  check(rent.length===3&&rent.every(v=>Number.isSafeInteger(v)&&v>0));
  const [buffer,id,data]=rent;
  check(buffer<=data&&data<1_700_000_000&&id<2_000_000,'REVIEW_RENT');
  // Loader refunds the temporary buffer to the authority just before creating ProgramData.
  const writes=Math.ceil(binaryLength/chunk);
  const fees=(writes+4)*10000; // fail closed if a signature exceeds this fee budget
  const reserve=180_000_000; // leave space for trial rooms and test accounts
  return {writes,fees,reserve,rent,required:id+data+fees+reserve};
}

export function deployment(key,bytes,rent){
  checkBinary(bytes);check(bytes.length===binaryLength,'SBF_SIZE');
  const cost=budget(rent);
  const plan=[{id:'buffer',purpose:'Allocate and initialize private loader buffer',instructions:[
    allocate(key,sizes[0],rent[0]),call([meta(key,true),meta(treasury)],0)]}];
  for(let i=0;i<bytes.length;i+=chunk){
    const slice=bytes.subarray(i,i+chunk);
    plan.push({id:'write-'+i,purpose:'Stage approved bytes at offset '+i,instructions:[
      call([meta(key,true),meta(treasury,false,true)],1,u32(i),u64(slice.length),slice)]});
  }
  plan.push({id:'install',purpose:'Install verified Devnet program with exact capacity',instructions:[
    ComputeBudgetProgram.setComputeUnitLimit({units:1_300_000}),
    allocate(program,sizes[1],rent[1]),
    call([meta(treasury,true,true),meta(programData,true),meta(program,true),meta(key,true),
      meta(SYSVAR_RENT_PUBKEY),meta(SYSVAR_CLOCK_PUBKEY),meta(SystemProgram.programId),
      meta(treasury,false,true)],2,u64(binaryLength))]});
  return {cost,plan};
}

// Reject a foreign program, foreign buffer or unexplained data on resume, including later offsets.
export function verifyStaged([id,data,buffer],bytes,written,done){
  checkBinary(bytes);
  if(done){
    checkProgram([id,data]);
    check(!buffer&&data.data.length===sizes[2],'UNEXPECTED_CAPACITY');
    return;
  }
  check(!id&&!data,'ALREADY_DEPLOYED');
  if(written<0){check(!buffer,'UNEXPECTED_BUFFER');return;}
  check(written<=binaryLength&&buffer&&!buffer.executable&&buffer.owner.equals(loader),'BUFFER_OWNER');
  const b=Buffer.from(buffer.data);
  check(b.length===sizes[0]&&b.readUInt32LE(0)===1&&b[4]===1&&b.subarray(5,37).equals(treasury.toBuffer()),
    'BUFFER_AUTHORITY');
  check(b.subarray(37,37+written).equals(bytes.subarray(0,written))&&!b.subarray(37+written).some(Boolean),
    'UNEXPECTED_BYTES');
}
