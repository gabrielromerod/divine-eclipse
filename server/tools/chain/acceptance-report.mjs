// Check the 20 distinct allocated matches, without planning, signing or sending any transaction.
// Only --devnet may re-read the public chain. A phone receipt still requires device review.
import assert from 'node:assert/strict';
import {existsSync,lstatSync,realpathSync,readFileSync} from 'node:fs';
import {resolve} from 'node:path';
import {fileURLToPath} from 'node:url';
import {slots,labType} from './acceptance.mjs';
import {localProof} from './local-proof.mjs';
import {program,treasury} from './layout.mjs';
import {checkStamp} from './lab-build.mjs';
import {extract} from './audit-db.mjs';
import {plan} from './audit-plan.mjs';
import {compareLab} from './verify-lab.mjs';
import {verifyRun} from './verify-run.mjs';
import {select} from './audit-phone.mjs';

const privateRoot=fileURLToPath(new URL('../../secrets/',import.meta.url));
const localFile=new URL('../../../tests/fixtures/online/automated/local-proof.json',import.meta.url);
function checked(path){
  assert.ok(path.startsWith(privateRoot)&&lstatSync(path).isFile()&&realpathSync(path)===path);
  assert.ok(lstatSync(privateRoot).isDirectory()&&!(lstatSync(privateRoot).mode&0o077));
  return path;
}
const json=path=>JSON.parse(readFileSync(checked(path),'utf8'));

// A fresh database may reuse the display name m1. The program key and payment signatures must be unique.
// One atomic payout transaction can appear on several seats within the same match.
export function guardReuse(){
  const seen=new Set();
  return report=>{
    const tokens=[report.modeKey,report.proof.roomAddress,report.proof.ledgerAddress,
      ...report.proof.proofs.flatMap(p=>p.baseSignature?[p.signature,p.baseSignature]:[p.signature])];
    assert.equal(new Set(tokens).size,tokens.length);
    assert.ok(tokens.every(key=>typeof key==='string'&&key.length>0&&!seen.has(key)));
    tokens.forEach(t=>seen.add(t));
  };
}

function validateLab(row,data){
  const folder=resolve(privateRoot,'lab',row.id);
  const load=name=>json(resolve(folder,name+'.json'));
  const start=load('started'),level=start.level,bot=row.type==='bots';
  assert.equal(labType(row.id,level),row.type);
  assert.equal(start.id,row.id);assert.equal(start.type,row.type);
  checkStamp(data.build);assert.deepEqual(data.build,start.build);
  const db=extract(checked(resolve(folder,'room.db')),'m1');
  assert.deepEqual(data.result,db);
  const result=load('report');
  assert.equal(result.clock,'SystemClock');
  assert.equal(result.bots,bot);
  assert.equal(result.difficulty,level);
  if(!bot)assert.deepEqual(load('clients'),data.clients);
  compareLab(result,db,data.clients,bot,level);
}

function validatePhone(row,data){
  assert.equal(data.scope,'ledger only');
  assert.equal(data.program,String(program));assert.equal(data.treasury,String(treasury));
  assert.equal(data.cluster,'devnet');
  const seats=data.result.room.players;
  const phone=seats[data.phoneSeat].wallet,web=row.web?seats[data.webSeat].wallet:undefined;
  select(row.id,data.result,phone,web);
}

export async function progress(online=false){
  const local=localProof();
  assert.deepEqual(JSON.parse(readFileSync(localFile,'utf8')),local);
  const claim=guardReuse(),runs=[];
  for(const row of slots){
    const {id,mode,type}=row;
    const summary={id,mode,type};
    runs.push(summary);
    if(!row.anchored){
      const {events,pot,residue}=local.local.find(r=>r.id===id);
      Object.assign(summary,{status:'verified local',events,pot,residue});
      continue;
    }
    const path=resolve(privateRoot,type==='phone'?'audited-'+id+'.json':'lab/'+id+'/verified.json');
    if(!existsSync(path)){summary.status='awaiting MagicBlock receipt';continue;}
    const data=json(path);
    assert.equal(data.id,id);
    const report=data.result;
    assert.equal(report.mode,mode);
    const audit=plan(report);
    if(type==='phone')validatePhone(row,data);
    else validateLab(row,data);
    claim(report);
    if(!online){summary.status='requires Devnet recheck';continue;}
    const checkedProof=await verifyRun(report);
    assert.deepEqual(checkedProof,data.verification);
    Object.assign(summary,{
      status:type==='phone'?'verified ledger, phone review required':'verified network',
      events:audit.events.length,pot:audit.incoming.reduce((a,b)=>a+b,0),residue:checkedProof.unallocated,
      ledger:report.proof.ledgerUrl,settlement:report.proof.settlementUrl
    });
  }
  const verified=runs.filter(r=>r.residue===0);
  return {scope:'Ledger checks only. Separately review physical recordings, device metrics and scenario evidence.',
    allocated:runs.length,verifiedLedgers:verified.length,
    verifiedAutomatic:verified.filter(r=>r.type!=='phone').length,
    verifiedAnchored:verified.filter(r=>r.type!=='local').length,
    verifiedPhoneLedgers:verified.filter(r=>r.type==='phone').length,
    localSource:local.sourceCommit,runs};
}

if(process.argv[1]&&resolve(process.argv[1])===fileURLToPath(import.meta.url)){
  try{
    assert.ok(process.argv.length===2||(process.argv.length===3&&process.argv[2]==='--devnet'));
    console.log(JSON.stringify(await progress(process.argv[2]==='--devnet'),null,2));
  }catch{
    console.error('Evidence check failed. Review the individual slot records before reporting totals.');
    process.exitCode=1;
  }
}
