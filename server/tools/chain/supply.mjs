// The maintenance lease prevents a running API on this host from opening another room.
// Confirm that the tracked lab has no active or unpaid rooms before using this command.
import {existsSync} from 'node:fs';
import {join} from 'node:path';
import {unpackAccount,ACCOUNT_SIZE} from '@solana/spl-token';
import {setTimeout as wait} from 'node:timers/promises';
import {base,guard} from './rpc.mjs';
import {ata,treasury,mint,check} from './layout.mjs';
import {account,privateDir,read,save,lease,directory,stop} from './ops-io.mjs';
import {execute,prior} from './ops-sender.mjs';
import {spec,plan,funding} from './supply-plan.mjs';

const first='bots-first';
const encode=u=>JSON.stringify(u.map(({publicKey,...rest})=>rest));
function group(id){
  const names=['treasury','bot1','bot2','bot3','bot4','headless1','headless2','headless3','headless4'];
  if(spec(id).phone){
    names.push('android');
    if(spec(id).web)names.push('browser');
  }
  return names.map(name=>{
    const publicKey=account(name).publicKey;
    if(name==='treasury')check(publicKey.equals(treasury),'TREASURY_MISMATCH');
    if(name==='browser')check(String(publicKey)==='12gbygii2vGBZwMccJSA7mQaj1YL4keGNHNMqB4FtY3H');
    if(name==='android'){
      const ready=read(join(privateDir,'android-ready.json'));
      check(ready.address===String(publicKey)&&ready.devnet===true&&ready.freshInstall===true,'PHONE_IDENTITY');
    }
    return {name,publicKey,address:String(publicKey)};
  });
}

async function observe(group,commitment='confirmed'){
  const states=await base.getMultipleAccountsInfo(group.flatMap(p=>[p.publicKey,ata(p.publicKey)]),commitment);
  return group.map((w,i)=>{
    const info=states[2*i+1];
    let units=0;
    if(info){
      const a=unpackAccount(ata(w.publicKey),info);
      check(a.isInitialized&&!a.isFrozen&&a.mint.equals(mint)&&a.owner.equals(w.publicKey));
      units=Number(a.amount);check(Number.isSafeInteger(units));
    }
    return {...w,units,lamports:states[2*i]?.lamports??0,exists:!!info};
  });
}

function compare(before,now,rows){
  const original=new Map(before.map(w=>[w.address,{...w}]));
  for(const r of rows){
    const src=original.get(r.source),dest=original.get(r.address);
    src.units-=r.units;dest.units+=r.units;src.lamports-=r.lamports;dest.lamports+=r.lamports;
  }
  for(const w of now){
    const expected=original.get(w.address);
    check(expected&&w.units===expected.units,'UNEXPECTED_USDC_BALANCE');
    if(w.name==='treasury')check(w.lamports>=80_000_000,'INSUFFICIENT_FUNDS');
    else check(w.lamports===expected.lamports,'UNEXPECTED_SOL_BALANCE');
  }
}

async function run(action,id){
  lease();spec(id);
  await guard(true);
  check(id===first||existsSync(join(privateDir,'supply-'+first,'verified.json')),'FUND_BOTS_FIRST');
  const people=group(id),rent=await base.getMinimumBalanceForRentExemption(ACCOUNT_SIZE);
  if(action==='check'){
    const budget=plan(id,await observe(people,'finalized'),rent);
    console.log(id,budget.rows.length,'operations, remaining test USDC units',budget.remaining);
    return;
  }
  const folder=directory('supply-'+id.toLowerCase(),action==='plan'),path=join(folder,'plan.json');
  const journal=join(folder,'verified.json');
  if(action==='plan'&&!existsSync(path)){
    const balances=await observe(people,'finalized');
    const work=plan(id,balances,rent);
    save(path,{before:JSON.parse(encode(balances)),work});
  }
  const saved=read(path);
  const before=people.map((p,i)=>({...saved.before[i],...p}));
  check(encode(before)===JSON.stringify(saved.before),'CHANGED_RECIPIENTS');
  const work=plan(id,before,rent);
  check(JSON.stringify(saved.work)===JSON.stringify(work),'CHANGED_BUDGET');
  if(action==='plan'){console.log(JSON.stringify(work));return;}
  if(action==='verify'||existsSync(journal)){
    const report=read(journal);
    check(report.id===id&&report.receipts.length===work.rows.length&&JSON.stringify(report.rows)===JSON.stringify(work.rows));
    for(const [i,r] of report.receipts.entries()){
      const op=funding(id,work.rows[i]);
      const signed=prior(folder,op);
      check(signed&&r.id===op.id&&r.signature===signed.signature&&r.purpose===op.purpose);
      check(JSON.stringify(read(join(folder,r.id+'.confirmed.json')))===JSON.stringify(r));
    }
    check(new Set(report.receipts.map(r=>r.signature)).size===work.rows.length);
    if(report.receipts.length){
      const ss=await base.getSignatureStatuses(report.receipts.map(s=>s.signature),{searchTransactionHistory:true});
      check(ss.value.every((s,i)=>s&&!s.err&&s.confirmationStatus==='finalized'&&s.slot===report.receipts[i].slot));
    }
    console.log(id,'historical receipts finalized',report.receipts.length);return;
  }
  check(action==='run');
  const receipts=[];
  for(const [i,row] of work.rows.entries()){
    const op=funding(id,row);
    const signers=[account('treasury')];
    if(row.wallet)signers.push(account('bot1'));
    else if(row.units<0)signers.push(account(row.name));
    const ready=async()=>{
      await guard(true);
      compare(before,await observe(people),work.rows.slice(0,i));
    };
    receipts.push(await execute(base,folder,op,signers,ready));
  }
  check(new Set(receipts.map(r=>r.signature)).size===receipts.length);
  for(let i=0;receipts.length&&i<30;i++){
    if(await base.getSlot('finalized')>=receipts.at(-1).slot)break;
    await wait(2000);
  }
  const after=await observe(people,'finalized');
  compare(before,after,work.rows);
  check(after[0].lamports>=work.minLamports&&after[0].units===work.remaining,'RESERVE_MISMATCH');
  if(receipts.length){
    const ss=await base.getSignatureStatuses(receipts.map(s=>s.signature),{searchTransactionHistory:true});
    check(ss.value.every((s,i)=>s&&!s.err&&s.confirmationStatus==='finalized'&&s.slot===receipts[i].slot));
  }
  save(journal,{id,rows:work.rows,receipts});
  console.log(id,'funding verified',receipts.length);
}
run(process.argv[2],process.argv[3]).catch(stop);
