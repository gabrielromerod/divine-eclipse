// Plan each lab group separately. Rebalance only disposable server test identities.
// The two Phantom accounts are receive-only, never sources of funding here.
import {PublicKey,SystemProgram} from '@solana/web3.js';
import {createAssociatedTokenAccountIdempotentInstruction,createTransferCheckedInstruction} from '@solana/spl-token';
import {ata,mint,check,treasury} from './layout.mjs';

const ticket=2_000_000;
export const minReserve=4*ticket;
const automated=/^A(09|1[0-4])$/;
const realPhone=/^D0[125]$/;
export function spec(id){
  check(automated.test(id)||realPhone.test(id)||id==='bots-first','BAD_BATCH_ID');
  const clients=automated.test(id)&&Number(id.slice(1))<=12;
  return {clients,phone:realPhone.test(id),armor:id==='D02'};
}
export function plan(id,inventory,ataRent){
  const {clients,phone,armor}=spec(id);
  check(Number.isSafeInteger(ataRent)&&ataRent>0&&ataRent<5_000_000);
  check(inventory.length>=9&&new Set(inventory.map(a=>a.address)).size===inventory.length);
  for(const w of inventory){
    check(w.units<=1_000_000_000&&w.lamports<=50_000_000_000,'REVIEW_TEST_LIMITS');
    check(w.publicKey.toBase58()===w.address&&Number.isSafeInteger(w.lamports)&&w.lamports>=0&&
      Number.isSafeInteger(w.units)&&w.units>=0);
    check(w.exists||w.units===0);
  }
  const [vault,...rest]=inventory;
  check(vault.units>=minReserve,'INSUFFICIENT_FUNDS');
  check(vault.publicKey.equals(treasury)&&vault.name==='treasury'&&vault.exists,'TREASURY_MISMATCH');
  const names=['bot1','bot2','bot3','bot4','headless1','headless2','headless3','headless4'];
  if(phone)names.push('android');
  if(id==='D01')names.push('browser');
  check(rest.length===names.length&&rest.every((w,i)=>w.name===names[i]),'WRONG_COHORT');
  const distributor=rest[0];
  const forPhones=rest.slice(8).reduce((total,w)=>total+Math.max(0,ticket+
    (armor&&w.name==='android'?1_000_000:0)-w.units),0);
  const feesForPhones=rest.slice(8).reduce((total,w)=>total+Math.max(0,2_000_000-w.lamports),0);
  const ordered=rest.map(w=>{
    const bot=w.name.startsWith('bot'),network=w.name.startsWith('headless');
    const botsNeeded=id==='D01'?2:phone?3:4;
    const active=clients?network:bot&&Number(w.name.at(-1))<=botsNeeded;
    const wallet=!bot&&!network;
    const target=wallet?(w.name==='android'&&armor?ticket+1_000_000:ticket):active?ticket:0;
    const through=w===distributor?forPhones:0;
    const feeThrough=w===distributor?feesForPhones:0;
    const units=wallet?Math.max(target-w.units,0):target+through-w.units;
    const lamports=target>0?Math.max(0,2_000_000+feeThrough-w.lamports):0;
    return {name:w.name,address:w.address,before:w.units,beforeSol:w.lamports,units,lamports,
      create:!w.exists&&units>0,wallet,source:wallet?distributor.address:vault.address};
  }).filter(r=>r.units||r.lamports);
  // Collect unused server balances first. Phone funding follows both server cohorts.
  ordered.sort((a,b)=>Number(a.wallet)-Number(b.wallet)||Number(b.units<0)-Number(a.units<0));
  let free=vault.units,lamports=vault.lamports;
  for(const row of ordered){
    if(!row.wallet){free-=row.units;lamports-=row.lamports;}
    lamports-=(row.create?ataRent:0)+(row.units<0||row.wallet?20_000:10_000);
    check(free>=minReserve&&lamports>=80_000_000,'INSUFFICIENT_FUNDS');
  }
  check(free>=minReserve&&lamports>=80_000_000,'INSUFFICIENT_FUNDS');
  return {id,cluster:'devnet',mint:String(mint),treasury:String(treasury),start:vault.units,ataRent,
    rows:ordered,remaining:free,minLamports:lamports};
}

export function funding(id,row){
  spec(id);
  check(Number.isSafeInteger(row.units)&&Number.isSafeInteger(row.lamports)&&row.lamports>=0);
  const p=new PublicKey(row.address);
  check(row.units>=0||/^(bot|headless)[1-4]$/.test(row.name),'NO_PLAYER_DEBITS');
  const sender=new PublicKey(row.source);
  check(row.wallet!==sender.equals(treasury)&&!sender.equals(p),'INVALID_SOURCE');
  const ix=[];
  if(row.create)ix.push(createAssociatedTokenAccountIdempotentInstruction(treasury,ata(p),p,mint));
  if(row.lamports)ix.push(SystemProgram.transfer({fromPubkey:sender,toPubkey:p,lamports:row.lamports}));
  if(row.units){
    const [from,to]=row.units<0?[p,treasury]:[sender,p];
    ix.push(createTransferCheckedInstruction(ata(from),mint,ata(to),from,BigInt(Math.abs(row.units)),6));
  }
  return {id:'supply-'+id.toLowerCase()+'-'+row.name,instructions:ix,
    purpose:(row.units<0?'Return unused server test funds from ':'Supply test funds to ')+row.name};
}
