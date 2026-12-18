// Outside the deployable API. No automatic retry. Re-verify a run without starting its host.
import {spawn} from 'node:child_process';
import {once} from 'node:events';
import {createServer} from 'node:net';
import {fileURLToPath} from 'node:url';
import {resolve} from 'node:path';
import {existsSync,openSync,mkdirSync,readFileSync,writeFileSync,lstatSync} from 'node:fs';
import {until} from '../online/network.mjs';
import {headlessIdentities,players} from './headless-players.mjs';
import {labType} from './acceptance.mjs';
import {stamp,checkStamp,directory} from './lab-build.mjs';
import {verifyLab} from './verify-lab.mjs';
import {ata,treasury,check,mint,program} from './layout.mjs';
import {base,guard,funds} from './rpc.mjs';
import {unpackAccount} from '@solana/spl-token';

const [command,id,level]=process.argv.slice(2);
const root=fileURLToPath(new URL('../../',import.meta.url));
const dir=resolve(root,'secrets/lab');
let type,bot;
const folder=resolve(dir,id||'');
const path=name=>resolve(folder,name);
const report=path('report.json');
const read=file=>JSON.parse(readFileSync(file,'utf8'));
const save=(file,value)=>writeFileSync(file,JSON.stringify(value,null,2)+'\n',{flag:'wx',mode:0o600});
async function readiness(){
  await guard(true);
  const {wallets}=await funds();
  check(wallets[0].wallet===treasury.toString()&&wallets[0].amount>=8_000_000&&wallets[0].lamports>=80_000_000);
  if(bot){
    check(wallets.slice(1).every(w=>w.lamports>=40_000&&w.amount>=2_000_000));return [];
  }
  const keys=headlessIdentities();
  const info=await base.getMultipleAccountsInfo(keys.flatMap(k=>[k.publicKey,ata(k.publicKey)]));
  keys.forEach(({publicKey:p},i)=>{
    const account=unpackAccount(ata(p),info[2*i+1]);
    check(info[2*i]?.lamports>=40_000&&account.isInitialized&&!account.isFrozen&&account.mint.equals(mint)
      &&account.owner.equals(p)&&account.amount>=2_000_000n);
  });
  return keys;
}
async function execute(){
  const keys=await readiness();
  const listener=createServer().listen(0,'127.0.0.1');await once(listener,'listening');
  const port=listener.address().port;listener.close();
  const log=openSync(path('private.log'),'wx',0o600);
  save(path('started.json'),{id,level,utc:new Date(),type,build:stamp()});
  const dll=directory+'/Divine.MatchLab.dll';
  const child=spawn('dotnet',[dll,'isolated-devnet',String(port),path('room.db'),type,level,report],{
    cwd:root,env:{PATH:process.env.PATH,DOTNET_ROOT:process.env.DOTNET_ROOT,DOTNET_CLI_HOME:process.env.DOTNET_CLI_HOME,
      DIVINE_LAB:'devnet-only'},stdio:['ignore',log,log]});
  const url='http://127.0.0.1:'+port;
  let error=false;
  try{
    if(!bot){
      await until(()=>fetch(url+'/config',{redirect:'error'}).then(r=>r.ok).catch(()=>false),'STARTUP');
      try{save(path('clients.json'),await players(url,level,keys));}
      catch{error=true;console.error('Client stopped. Waiting for the existing match and any refunds.');}
    }
    await until(()=>{check(child.exitCode===null);return existsSync(report);},'REVIEW_REQUIRED',2100);
    check(!error);
  }finally{
    if(child.exitCode===null){
      const exit=once(child,'exit');child.kill('SIGTERM');await exit;
    }
  }
}
async function main(){
  check(process.argv.length===5&&['plan','run','verify'].includes(command));
  type=labType(id,level);
  bot=type==='bots';
  process.umask(0o077);
  const secrets=resolve(root,'secrets');
  check(lstatSync(secrets).isDirectory()&&!(lstatSync(secrets).mode&0o077));
  const plan={id,type,level,cluster:'devnet',treasury:treasury.toString(),program:program.toString(),
    purpose:'Four test USDC tickets at zero stake, ER checkpoints and one verified settlement',
    operations:['m1/open','m1/deposit:0..3','m1/delegate','m1/write:<seq>','m1/checkpoint:<index>','m1/return','m1/settle']};
  if(command==='plan'){
    mkdirSync(dir,{recursive:true,mode:0o700});check(lstatSync(dir).isDirectory());mkdirSync(folder,{mode:0o700});
    save(path('plan.json'),plan);console.log(id,'planned. No chain calls.');return;
  }
  check(lstatSync(dir).isDirectory()&&lstatSync(folder).isDirectory());
  check(JSON.stringify(read(path('plan.json')))===JSON.stringify(plan));
  if(command==='run'){
    check(!existsSync(path('started.json'))&&!existsSync(path('room.db'))&&!existsSync(report));
    await execute();
  }
  const result=read(report);
  const start=read(path('started.json'));
  check(start.id===id&&start.type===type&&start.level===level);
  checkStamp(start.build);
  check(result.bots===bot&&result.difficulty===level&&result.clock==='SystemClock');
  const clients=bot?null:read(path('clients.json'));
  const verification=await verifyLab(result,path('room.db'),clients,bot,level);
  const reviewed={id,build:start.build,clients,...verification};
  if(!existsSync(path('verified.json')))save(path('verified.json'),reviewed);
  else check(JSON.stringify(read(path('verified.json')))===JSON.stringify(reviewed));
  console.log(id,'confirmed with zero residue');
}
main().catch(()=>{console.error('No verified result. Check readiness and existing receipts before any further operation.');process.exitCode=1;});
