// Devnet first deployment. Fixed program, authority, binary and buffer. Never upgrades a program.
import {existsSync,readFileSync} from 'node:fs';
import {join} from 'node:path';
import {setTimeout as wait} from 'node:timers/promises';
import {base} from './loader-rpc.mjs';
import {program,treasury,genesis,check} from './layout.mjs';
import {binaryHash,binaryLength,checkBinary,programData} from './program-identity.mjs';
import {deployment,chunk,sizes,budget,deploymentId,verifyStaged} from './loader.mjs';
import {account,privateDir,directory,read,save,lease,stop} from './ops-io.mjs';
import {execute,prior} from './ops-sender.mjs';

async function install(action){
  lease();
  check(['check','plan','run','verify'].includes(action));
  check(await base.getGenesisHash()===genesis,'WRONG_CLUSTER');
  const bytes=readFileSync(join(privateDir,'sbf/divine_ledger.so'));
  checkBinary(bytes);
  const rent=[];
  for(const n of sizes)rent.push(await base.getMinimumBalanceForRentExemption(n,'finalized'));
  const cost=budget(rent);
  const lamports=await base.getBalance(treasury,'finalized');
  const installed=await base.getMultipleAccountsInfo([program,programData],'finalized');
  if(installed.some(Boolean))verifyStaged([...installed,null],bytes,bytes.length,true);
  console.log(JSON.stringify({cluster:'devnet',deploymentId,program:program.toString(),binaryHash,lamports,
      alreadyInstalled:!!installed[0],cost,at:new Date().toISOString()}));
  if(action==='check')return;
  if(action==='plan'){
    check(!installed[0]&&lamports>=cost.required,'INSUFFICIENT_FUNDS');
  }
  const dir=directory(deploymentId,action==='plan');
  const buffer=account('buffer',action==='plan');
  const {plan}=deployment(buffer.publicKey,bytes,rent);
  const file=join(dir,'plan.json');
  const manifest={deploymentId,cluster:'devnet',program:String(program),authority:String(treasury),
    buffer:String(buffer.publicKey),binaryHash,cost,operations:plan.map(({id,purpose})=>({id,purpose}))};
  const accounts=[program,programData,buffer.publicKey];
  if(action==='plan'&&!existsSync(file)){
    verifyStaged(await base.getMultipleAccountsInfo(accounts,'finalized'),bytes,-1,false);
    save(file,manifest);
  }
  check(JSON.stringify(read(file))===JSON.stringify(manifest),'REVIEW_PLAN');
  if(action==='plan'){console.log('Private plan recorded. No transaction signed.');return;}
  const receipts=[];
  const authority=account('treasury'),id=account('program');
  check(authority.publicKey.equals(treasury)&&id.publicKey.equals(program),'SIGNER_MISMATCH');
  let cursor=0;
  const done=op=>existsSync(join(dir,op.id+'.confirmed.json'));
  for(const op of plan){
    if(!done(op))break;
    const record=prior(dir,op),receipt=read(join(dir,op.id+'.confirmed.json'));
    check(record&&record.signature===receipt.signature&&receipt.id===op.id,'BAD_RECEIPT');
    receipts.push(receipt);cursor++;
  }
  check(!plan.slice(cursor+1).some(op=>prior(dir,op)||done(op)),'JOURNAL_GAP');
  async function checkSignatures(final){
    for(let i=0;i<receipts.length;i+=100){
      const part=receipts.slice(i,i+100);
      const result=await base.getSignatureStatuses(part.map(x=>x.signature),{searchTransactionHistory:true});
      check(result.value.length===part.length&&result.value.every((s,j)=>s&&!s.err&&s.slot===part[j].slot&&
        (s.confirmationStatus==='finalized'||(!final&&s.confirmationStatus==='confirmed'))),'CHECK_FINALITY');
    }
  }
  await checkSignatures(false);
  const inspect=async(count,commitment='confirmed')=>{
    const stage=await base.getMultipleAccountsInfo(accounts,commitment);
    verifyStaged(stage,bytes,count===0?-1:Math.min((count-1)*chunk,binaryLength),count===plan.length);
    const remaining=await base.getBalance(treasury,commitment);
    const required=count===0?cost.required:cost.required-rent[0]-(count+1)*10000;
    if(count!==plan.length)check(remaining>=required,'INSUFFICIENT_FUNDS');
  };
  if(action==='run'){
    const start=cursor;
    for(;cursor<plan.length;cursor++){
      const op=plan[cursor];
      const validate=async()=>{
        if(cursor===start||cursor%32===0||op.id==='install')await inspect(cursor);
      };
      const extra=cursor===0?[buffer]:op.id==='install'?[id]:[];
      receipts.push(await execute(base,dir,op,[authority,...extra],validate));
      if(cursor%32===0||op.id==='install')console.log('Confirmed through',op.id);
    }
  }
  check(cursor===plan.length&&new Set(receipts.map(p=>p.signature)).size===cursor,'INCOMPLETE');
  // A confirmed last write can take several slots to reach finality.
  for(let i=0;i<30;i++){
    if((await base.getSlot('finalized'))>=receipts.at(-1).slot)break;
    await wait(2000);
  }
  await checkSignatures(true);
  await inspect(cursor,'finalized');
  const report=join(dir,'verified.json');
  if(!existsSync(report))save(report,{deploymentId,binaryHash,receipts});
  console.log('Verified final deployment and all receipts',cursor);
}
install(process.argv[2]).catch(stop);
