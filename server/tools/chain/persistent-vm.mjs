// Keep one test VM alive across crashes of a disposable API. Unix socket in its private sandbox only.
import assert from 'node:assert/strict';
import {once} from 'node:events';
import {spawn} from 'node:child_process';
import {createServer} from 'node:net';
import {createInterface} from 'node:readline';
import {existsSync,lstatSync,writeFileSync} from 'node:fs';
import {join} from 'node:path';
import {until} from '../online/network.mjs';

export async function persistentVm(dir,adapter,fixture){
  assert.equal(adapter,join(dir,'tools/chain'));
  assert.ok(existsSync(join(adapter,'disposable.local'))&&!(lstatSync(dir).mode&0o077));
  assert.equal(fixture,join(adapter,'fixture.mjs'));
  const socket=join(dir,'vm.sock'),script=join(adapter,'forward.mjs');
  assert.ok(Buffer.byteLength(socket)<103);
  writeFileSync(script,`import {createConnection} from 'node:net';
if(process.argv[2]!=='devnet-stdio')process.exit(2);
const pipe=createConnection(${JSON.stringify(socket)});
pipe.on('error',()=>process.exit(1));
process.stdin.pipe(pipe).pipe(process.stdout);
process.stdin.on('end',()=>pipe.destroy());
`,{flag:'wx',mode:0o600});

  const worker=spawn(process.execPath,[fixture,'devnet-stdio'],{
    cwd:adapter,env:{PATH:process.env.PATH},stdio:['pipe','pipe','ignore']});
  const replies=createInterface({input:worker.stdout,terminal:false})[Symbol.asyncIterator]();
  let current=null,failed=false,lost=false;
  const relay=createServer(async peer=>{
    if(current){peer.destroy();failed=true;return;}
    current=peer;
    try{
      for await(const line of createInterface({input:peer,terminal:false})){
        assert.ok(line.length<65536&&worker.exitCode===null);
        worker.stdin.write(line+'\n');
        const {value,done}=await replies.next();
        assert.ok(!done&&value.length<=32000);
        // The VM already applied settlement. Simulate losing the response before the API can store it.
        if(JSON.parse(value).error==='BRIDGE_TIMEOUT'){
          assert.equal(JSON.parse(line).job.op,'settle');
          assert.ok(!lost);lost=true;continue;
        }
        if(!peer.destroyed)peer.write(value+'\n');
      }
    }catch{failed=true;peer.destroy();}
    finally{current=null;}
  });
  relay.listen(socket);await once(relay,'listening');
  return {script,lost:()=>lost,
    async idle(){
      await until(()=>!current,'Previous API bridge still open');
      assert.ok(!failed&&worker.exitCode===null);
    },
    async stop(){
      current?.destroy();
      relay.close();
      if(worker.exitCode===null&&worker.signalCode===null){
        const exit=once(worker,'exit');worker.stdin.end();await exit;
      }
      assert.ok(!failed&&worker.exitCode===0,'Independent VM failed');
    }};
}
