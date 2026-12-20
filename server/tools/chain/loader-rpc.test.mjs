import {test} from 'node:test';
import assert from 'node:assert/strict';
import {request} from './loader-rpc.mjs';
import {baseUrl} from './layout.mjs';

test('loader obeys retry-after only on known read operations',async t=>{
  const pauses=[];
  const call=method=>request(baseUrl,{body:JSON.stringify({method})},ms=>pauses.push(ms));
  let calls=0;
  t.mock.method(globalThis,'fetch',async(_,options)=>{
    assert.equal(options.redirect,'error');
    if(++calls===2)return Response.json({ok:true});
    return new Response('',{status:429,headers:{'retry-after':'15'}});
  });
  assert.equal((await call('getBlockHeight')).status,200);
  assert.deepEqual(pauses,[15000]);
  await assert.rejects(call('sendTransaction'),/RPC_RATE_LIMIT/);
  await assert.rejects(call('unknown'),/UNEXPECTED_RPC/);
  assert.equal(calls,3);
  await assert.rejects(call('getBalance'),/RPC_RATE_LIMIT/);
  assert.equal(calls,5);
});

test('a connection drop never resends a signed transaction or exposes response data',async t=>{
  let calls=0;
  t.mock.method(globalThis,'fetch',async()=>{calls++;throw Error('opaque payload');});
  for(const [method,code] of [['sendTransaction','CHECK_SIGNED_RECEIPT'],['getFeeForMessage','RPC_READ_FAILED']])
    await assert.rejects(request(baseUrl,{body:JSON.stringify({method})},()=>{}),{message:code});
  assert.equal(calls,3);
  await assert.rejects(request('https://invalid.example',{}),/WRONG_CLUSTER/);
  assert.equal(calls,3);
});
