// Isolated test process. No configuration from an existing .env or database.
import assert from 'node:assert/strict';
import {spawn} from 'node:child_process';
import {once} from 'node:events';
import {mkdirSync,mkdtempSync,existsSync,openSync,writeFileSync} from 'node:fs';
import {tmpdir} from 'node:os';
import {randomBytes} from 'node:crypto';
import {createServer} from 'node:net';
import {join} from 'node:path';
import {fileURLToPath} from 'node:url';
import {until} from '../online/network.mjs';
import {persistentVm} from './persistent-vm.mjs';
export async function offlineHost(snapshot,out,realtime=false,roster=null,crash=false){
  const funded=roster!==null;
  if(funded)assert.ok(!realtime&&roster.length===4);
  if(crash)assert.ok(funded&&!realtime);
  const api=fileURLToPath(new URL('../../src/Divine.Api/bin/Release/net10.0/Divine.Api.dll',import.meta.url));
  assert.ok(existsSync(api)&&existsSync(snapshot)&&!existsSync(out)&&out.endsWith('.json'));
  const dir=mkdtempSync(join(tmpdir(),'divine-outage-'));
  const adapter=join(dir,'tools/chain');
  const database=join(dir,'probe.db');
  mkdirSync(adapter,{recursive:true});
  mkdirSync(join(dir,'secrets'),{mode:0o700});
  for(const f of [join(dir,'.env'),join(adapter,'disposable.local')])writeFileSync(f,'',{flag:'wx'});

  const moduleUrl=new URL(funded?'./tickets-fixture.mjs':'./outage-fixture.mjs',import.meta.url).href;
  const fn=funded?'disposableTickets':'isolated';
  const script=join(adapter,'fixture.mjs');
  const setup='import {'+fn+'} from '+JSON.stringify(moduleUrl)+';await '+fn+'('+JSON.stringify(snapshot)+','+JSON.stringify(roster)+');';
  writeFileSync(script,setup,{flag:'wx',mode:0o600});
  const listener=createServer().listen(0,'127.0.0.1');
  await once(listener,'listening');
  const port=listener.address().port;
  listener.close();
  const operator=randomBytes(32).toString('hex');
  const log=openSync(join(dir,'local.log'),'wx',0o600);
  const base='http://127.0.0.1:'+port;
  const vm=crash?await persistentVm(dir,adapter,script):null;
  const launch=()=>spawn('dotnet',[api],{cwd:dir,env:{
    PATH:process.env.PATH,HOME:dir,DOTNET_ROOT:process.env.DOTNET_ROOT,
    DIVINE_HOST:'127.0.0.1',DIVINE_PORT:String(port),BotFillSeconds:'25',Wallet:funded?'solana':'simulated',Ledger:'magicblock',
    Clock:realtime?'system':'manual',Database:'Data Source='+database,SeedDemo:'false',OperatorKey:operator,
    PayoutKeyFile:'',LokiUrl:'',BridgePath:vm?.script??script,HTTPS_PROXY:'http://127.0.0.1:1',NO_PROXY:'127.0.0.1'
  },stdio:['ignore',log,log]});
  let server=launch();
  const ready=()=>until(()=>fetch(base+'/config',{redirect:'error'}).then(r=>r.ok).catch(()=>false),'Private API failed');
  console.log('Disposable offline run',dir);
  async function drive(path,body,expectedStatus=200){
    assert.equal(realtime,false);
    const r=await fetch(base+'/operator/'+path,{method:'POST',headers:{'Content-Type':'application/json',
      'X-Operator-Key':operator},body:JSON.stringify(body),redirect:'error',signal:AbortSignal.timeout(7000)});
    assert.equal(r.status,expectedStatus,path);
  }

  async function restart(capture){
    assert.ok(crash&&vm&&server.exitCode===null&&server.signalCode===null);
    const exit=once(server,'exit');
    assert.ok(server.kill('SIGKILL'));
    assert.equal((await exit)[1],'SIGKILL');
    await vm.idle();
    const before=capture(database);
    server=launch();
    await ready();
    return before;
  }
  async function stop(){
    if(server.exitCode===null&&server.signalCode===null){const stopped=once(server,'exit');server.kill('SIGTERM');await stopped;}
    await vm?.stop();
  }
  try{
    await ready();
    return {base,database,adapter,drive,stop,restart,lost:vm?.lost};
  }catch(e){await stop();throw e;}
}
