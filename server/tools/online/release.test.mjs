import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {runInNewContext} from 'node:vm';
import {createGateway} from './gateway.mjs';
import {sameOrigin} from './routes.mjs';
test('only the configured HTTPS game origin can use the gateway remotely',()=>{
  const host='solareclipse.website';
  const g=createGateway({host});
  assert.throws(()=>g.acceptHost(host+'.example.org'));
  for(const origin of ['https://'+host,'http://'+host,'https://other.example'])
    assert.equal(sameOrigin({headers:{host,origin}},8174,host),origin==='https://'+host);
});
function socket(){
  const api={}, Module={};
  class Socket {
    readyState=1;
    close(){this.readyState=3;}
  }
  runInNewContext(readFileSync(new URL('../../../client/Divine Eclipse/Assets/Plugins/WebGL/JourneyWebSocket.jslib',import.meta.url),'utf8'),
    {mergeInto:Object.assign, LibraryManager:{library:api},Module,WebSocket:Socket,UTF8ToString:x=>x,
     lengthBytesUTF8:x=>Buffer.byteLength(x),_malloc:()=>({}),stringToUTF8:(s,p)=>p.raw=s});
  const id=api.JourneyOpen('local'),r=Module.journeySockets[id];
  return {r,send:data=>r.socket.onmessage({data}),read:()=>api.JourneyRead(id),state:()=>api.JourneyState(id)};
}
test('steady backlog preserves order and releases consumed slots',()=>{
  const {r,send,read}=socket();
  send('0');
  for(let i=1;i<=2000;i++){
    send(String(i));assert.equal(read().raw,String(i-1));assert.ok(r.pending.length<=257);
  }
  assert.equal(read().raw,'2000');assert.equal(r.units,0);
});
test('resume required instead of replaying incomplete deltas after overflow',()=>{
  for(const msg of ['a','x'.repeat(524289)]){
    const {r,send,state}=socket();
    for(let i=0;i<257&&state()===1;++i)send(msg);
    assert.equal(state(),3);assert.equal(r.pending.length,0);assert.equal(r.units,0);
  }
});
