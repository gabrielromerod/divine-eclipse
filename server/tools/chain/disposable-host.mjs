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
export async function offlineHost(snapshot,out,realtime=false,roster=null){
  const funded=roster!==null;
  if(funded)assert.ok(!realtime&&roster.length===4);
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
  const server=spawn('dotnet',[api],{cwd:dir,env:{
    PATH:process.env.PATH,HOME:dir,DOTNET_ROOT:process.env.DOTNET_ROOT,
    DIVINE_HOST:'127.0.0.1',DIVINE_PORT:String(port),BotFillSeconds:'25',Wallet:funded?'solana':'simulated',Ledger:'magicblock',
    Clock:realtime?'system':'manual',Database:'Data Source='+database,SeedDemo:'false',OperatorKey:operator,
    PayoutKeyFile:'',LokiUrl:'',BridgePath:script,HTTPS_PROXY:'http://127.0.0.1:1',NO_PROXY:'127.0.0.1'
  },stdio:['ignore',log,log]});
  console.log('Disposable offline run',dir);
  async function drive(path,body){
    assert.equal(realtime,false);
    const r=await fetch(base+'/operator/'+path,{method:'POST',headers:{'Content-Type':'application/json',
      'X-Operator-Key':operator},body:JSON.stringify(body),redirect:'error',signal:AbortSignal.timeout(7000)});
    assert.equal(r.status,200,path);
  }

  async function stop(){
    if(server.exitCode===null&&server.signalCode===null){const stopped=once(server,'exit');server.kill('SIGTERM');await stopped;}
  }
  try{
    await until(()=>fetch(base+'/config',{redirect:'error'}).then(r=>r.ok).catch(()=>false),'Private API failed');
    return {base,database,adapter,drive,stop};
  }catch(e){await stop();throw e;}
}
