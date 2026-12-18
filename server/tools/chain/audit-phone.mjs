// Usage: node audit-phone.mjs D03 lab/physical/room.db m3
// This verifies the ledger only. Android recordings, build IDs and scenario acceptance are separate.
import assert from 'node:assert/strict';
import {writeFileSync,lstatSync,readFileSync,existsSync,realpathSync} from 'node:fs';
import {fileURLToPath} from 'node:url';
import {resolve,sep} from 'node:path';
import {extract} from './audit-db.mjs';
import {verifyRun} from './verify-run.mjs';
import {treasury,program,check} from './layout.mjs';

import {slot} from './acceptance.mjs';

function forfeit({room,ledger,receipt},seat){
  const {wallet,stake}=seat;
  const recipients=room.players.filter(s=>s!==seat);
  check(seat.abandoned&&stake>0&&recipients.every(s=>!s.abandoned));
  const forfeits=ledger.filter(e=>e.type==='forfeit');
  check(forfeits.length===1&&forfeits[0].eventId===room.id+':forfeit:'+wallet);
  const event=forfeits[0],before=ledger.slice(0,ledger.indexOf(event)).flatMap(e=>e.entries);
  const balance=name=>before.reduce((n,e)=>n+(e.to===name?e.amount:e.from===name?-e.amount:0),0);
  const armor=balance('armor:'+wallet),earnings=balance('earnings:'+wallet);
  const back=Math.min(armor,stake),pool=armor-back+earnings;
  check(earnings>0&&back>0&&receipt.payouts[wallet]===back);
  const expected=[{from:'armor:'+wallet,to:'returned:'+wallet,amount:back}];
  if(armor>back)expected.push({from:'armor:'+wallet,to:'forfeit',amount:armor-back});
  expected.push({from:'earnings:'+wallet,to:'forfeit',amount:earnings});
  const part=BigInt(pool)/3n,extra=BigInt(pool)%3n;
  for(const [i,s] of recipients.entries()){
    const amount=Number(part+(BigInt(i)<extra?1n:0n));
    if(amount)expected.push({from:'forfeit',to:'earnings:'+s.wallet,amount});
  }
  assert.deepEqual(event.entries,expected);
}

export function select(scenario,report,phone,browser){
  const {type,mode,web}=slot(scenario);
  check(type==='phone'&&report.mode===mode);
  const seats=report.room.players;
  const humans=seats.filter(p=>!p.bot);
  check(seats.length===4&&humans.length>=(scenario==='D03'?3:web?2:1));
  const mobile=humans.find(p=>p.wallet===phone);
  check(mobile);
  if(web)check(phone!==browser&&humans.some(p=>p.wallet===browser));
  if(scenario==='D02'){
    check(mobile.stake===1_000_000);
    check(report.ledger.some(e=>e.type==='break_armor'&&e.entries.some(x=>
      x.from==='armor:'+phone&&x.amount>0&&seats.some(s=>s!==mobile&&x.to==='earnings:'+s.wallet))));
  }
  if(scenario==='D05')forfeit(report,mobile);
  else check(seats.every(s=>!s.abandoned));
}

async function main(args){
  process.umask(0o077);
  const [scenario,database,room,phone,browser]=args;
  const policy=slot(scenario);
  check(args.length===(policy.web?5:4)&&/^D0[1-6]$/.test(scenario)&&/^m[1-9][0-9]*$/.test(room));
  const home=fileURLToPath(new URL('../../secrets/',import.meta.url));
  const path=resolve(home,database);
  check(path.startsWith(home)&&path.endsWith('.db')&&realpathSync(path)===path);
  check(lstatSync(home).isDirectory()&&!(lstatSync(home).mode&0o077)&&lstatSync(path).isFile());
  check(!database.includes('..')&&!database.startsWith(sep));
  const target=resolve(home,'audited-'+scenario+'.json');
  const report=extract(path,room);
  if(policy.mode==='solana'){
    const marker=resolve(home,'android-ready.json');
    check(lstatSync(marker).isFile()&&realpathSync(marker)===marker);
    const ready=JSON.parse(readFileSync(marker,'utf8'));
    check(ready.devnet===true&&ready.freshInstall===true&&ready.address===phone);
    if(policy.web)check(browser==='12gbygii2vGBZwMccJSA7mQaj1YL4keGNHNMqB4FtY3H');
  }
  select(scenario,report,phone,browser);
  for(const s of ['D01','D02','D03','D04','D05','D06']){
    const previous=resolve(home,'audited-'+s+'.json');
    if(!existsSync(previous))continue;
    check(lstatSync(previous).isFile()&&realpathSync(previous)===previous);
    if(previous!==target)check(JSON.parse(readFileSync(previous,'utf8')).result.modeKey!==report.modeKey);
  }
  const verification=await verifyRun(report);
  const output={id:scenario,cluster:'devnet',scope:'ledger only',program:program.toString(),
    treasury:treasury.toString(),result:report,verification};
  if(existsSync(target))assert.deepEqual(JSON.parse(readFileSync(target,'utf8')),output);
  else writeFileSync(target,JSON.stringify(output,null,2)+'\n',{mode:0o600,flag:'wx'});
  console.log(scenario,report.mode,'receipt verification complete. Device and scenario evidence still required.');
}
if(process.argv[1]&&resolve(process.argv[1])===fileURLToPath(import.meta.url))
  main(process.argv.slice(2)).catch(()=>{console.error('No verified result. Review receipt status and evidence.');process.exitCode=1;});
