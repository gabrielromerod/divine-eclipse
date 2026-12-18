// Exercise the standalone lab with its real clock. No network signer, wallet file or RPC.
import assert from 'node:assert/strict';
import {once} from 'node:events';
import {spawn} from 'node:child_process';
import {createServer} from 'node:net';
import {tmpdir} from 'node:os';
import {DatabaseSync} from 'node:sqlite';
import {fileURLToPath} from 'node:url';
import {join,resolve} from 'node:path';
import {mkdtempSync,mkdirSync,existsSync,openSync,cpSync,writeFileSync,readFileSync} from 'node:fs';
import {until} from '../online/network.mjs';
import {directory,stamp} from './lab-build.mjs';
import {disposableClients} from './lab-clients.mjs';
import {compareLab} from './verify-lab.mjs';
import {extract} from './audit-db.mjs';
import {plan} from './audit-plan.mjs';
import {analyze} from '../online/action-analysis.mjs';

process.umask(0o077);
assert.equal(process.argv.length,6);
const kind=process.argv[5],bot=kind==='bots';
assert.ok(bot||kind==='players');
const client=bot?null:disposableClients();
const level=process.argv[2],snapshot=resolve(process.argv[3]),output=resolve(process.argv[4]);
assert.ok(['easy','normal','hard'].includes(level)&&existsSync(snapshot)&&!existsSync(output)&&output.endsWith('.json'));
const relative=directory;
const source=fileURLToPath(new URL('../../'+relative+'/',import.meta.url));
const dir=mkdtempSync(join(tmpdir(),'divine-offline-'+kind+'-'));
const bridge=join(dir,'tools/chain'),bin=join(dir,relative);
const report=join(dir,'report.json'),dbFile=join(dir,'lab.db'),trace=join(bridge,'trace');
const dll=join(bin,'Divine.MatchLab.dll');
const read=p=>JSON.parse(readFileSync(p,'utf8'));

mkdirSync(bridge,{recursive:true});
mkdirSync(join(dir,'secrets'));
cpSync(source,bin,{recursive:true,filter:p=>!p.endsWith('.env')&&!p.endsWith('.pdb')});
const build=stamp(bin);
assert.deepEqual(build,stamp(source));
assert.equal(resolve(bin,'../../../../../tools/chain'),bridge);
const fixture=new URL('./tickets-fixture.mjs',import.meta.url).href;
writeFileSync(join(bridge,'disposable.local'),'',{flag:'wx'});
const start=bot?'disposableBots':'disposableMatchLab';
writeFileSync(join(bridge,'worker.mjs'),
  'import {'+start+'} from '+JSON.stringify(fixture)+';await '+start+'('+JSON.stringify(snapshot)+','+
  JSON.stringify(client?.roster??null)+');',{flag:'wx'});
const listener=createServer().listen(0,'127.0.0.1');await once(listener,'listening');
const port=listener.address().port;listener.close();
const log=openSync(join(dir,'private.log'),'wx',0o600);
console.log('Offline '+(bot?'bot':'player')+' rehearsal',level,dir);
const child=spawn('dotnet',[dll,'isolated-devnet',String(port),dbFile,kind,level,report],{
  cwd:dir,env:{PATH:process.env.PATH,HOME:dir,DOTNET_ROOT:process.env.DOTNET_ROOT,DIVINE_LAB:'devnet-only',
    HTTPS_PROXY:'http://127.0.0.1:1',NO_PROXY:'127.0.0.1'},stdio:['ignore',log,log]});
let network=null;
try{
  const get=path=>fetch('http://127.0.0.1:'+port+path,{redirect:'error',signal:AbortSignal.timeout(2000)});
  await until(()=>get('/config').then(r=>r.status===(bot?404:200)).catch(()=>false),'Unexpected public endpoint');
  assert.equal((await get('/operator/logs')).status,404);
  if(bot){
    for(const path of ['/rankings','/matches/m1'])assert.equal((await get(path)).status,404);
  }else{
    const authority=join(bridge,'authority.txt');
    await until(()=>existsSync(authority),'Missing disposable worker');
    network=await client.drive('http://127.0.0.1:'+port,level,authority);
  }
  await until(()=>{
    assert.equal(child.exitCode,null);
    if(existsSync(trace))assert.ok(!readFileSync(trace,'utf8').includes('rejected'),'VM rejected a job');
    return existsSync(report);
  },'Incomplete VM match',1170);
}finally{
  if(child.exitCode===null&&child.signalCode===null){const exit=once(child,'exit');child.kill('SIGTERM');await exit;}
}
const result=read(report);
assert.equal(result.status,'confirmed');
assert.equal(result.clock,'SystemClock');
const recorded=extract(dbFile,'m1');
compareLab(result,recorded,network,bot,level);
const audit=plan(recorded);
const db=new DatabaseSync(dbFile,{readOnly:true,allowExtension:false});
const all=q=>db.prepare(q).all();
const seats=all('SELECT * FROM bot_seats');
assert.equal(seats.length,bot?4:0);
assert.ok(seats.every(s=>s.stake===0&&s.reason==='test-zero'&&s.difficulty===level));
const choices=all('SELECT seat,role,intent,count(*) AS n FROM bot_decisions GROUP BY seat,role,intent ORDER BY seat,role,intent');
assert.equal(new Set(choices.map(d=>d.seat)).size,bot?4:0);
assert.equal(all("SELECT * FROM chain_jobs WHERE state!='complete' OR wire!=''").length,0);
assert.equal(all('PRAGMA integrity_check')[0].integrity_check,'ok');
const cps=all("SELECT changed FROM chain_jobs WHERE kind='checkpoint' ORDER BY rowid");
const completed=cps.map(r=>r.changed-cps[0].changed);
assert.ok(completed.length>=4&&completed.at(-1)>=(completed.length-1)*30-5);
const actions=bot?[]:analyze(db);
db.close();
const logs=readFileSync(trace,'utf8').trim().split('\n').map(JSON.parse);
const count=op=>logs.filter(row=>row.event==='applied'&&row.op===op).length;
assert.equal(count('deposit'),4);assert.equal(count('settle'),1);assert.equal(count('delegate'),1);
assert.equal(count('checkpoint'),recorded.checkpoints.length);
assert.equal(count('return'),1);assert.equal(logs.filter(l=>l.event==='lost-response').length,1);
const residue=audit.incoming.reduce((n,v,i)=>n+v-audit.due[i],-audit.reserve);
assert.equal(residue,0);
const evidence={scope:'Offline only. MatchLab, two in-memory VMs, disposable signers. No Devnet or acceptance credit.',
  level,kind,build,actions,configStatus:bot?404:200,operatorStatus:404,checkpointOffsetsSeconds:completed,
  network:network?.clients??[],confirmedClientReceipts:network?.observed.length??0,releaseRejectedSyntheticWires:bot?null:true,
  events:audit.events.length,checkpoints:count('checkpoint'),deposits:count('deposit'),lostSettlementReplies:1,
  settlements:count('settle'),receipts:recorded.linked.length,incoming:audit.incoming,payout:audit.due,reserve:audit.reserve,
  accounts:Object.keys(recorded.balances).length,residue,stakes:recorded.room.players.map(s=>s.stake),decisions:choices};
writeFileSync(output,JSON.stringify(evidence,null,2)+'\n',{flag:'wx'});
console.log('Settled in VMs',level,evidence.events,'events,',evidence.checkpoints,'checkpoints, residue',residue);
