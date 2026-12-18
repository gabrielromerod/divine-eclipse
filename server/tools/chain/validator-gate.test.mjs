// Transport failures must never become proof of an incorrect validator, or vice versa.
import {test} from 'node:test';
import assert from 'node:assert/strict';
import {base,guard} from './rpc.mjs';
import {erUrl,genesis,treasury,validator} from './layout.mjs';

const ok={jsonrpc:'2.0',id:1,result:{identity:String(validator)}};
const unavailable={jsonrpc:'2.0',id:1,error:{code:-32005,message:'service unavailable'}};
const wrong={...ok,result:{identity:String(treasury)}};

test('validator gate retries unavailable RPCs and never caches an unsuccessful check',async t=>{
  t.mock.method(base,'getGenesisHash',async()=>genesis);
  let current,count=0,now=Date.now();
  t.mock.method(Date,'now',()=>now);
  t.mock.method(globalThis,'fetch',async (url,options)=>{
    assert.equal(url,erUrl);assert.equal(options.redirect,'error');
    assert.deepEqual(JSON.parse(options.body),{jsonrpc:'2.0',id:1,method:'getIdentity',params:[]});
    count++;
    return current;
  });
  const replies=[
    Response.json(unavailable,{status:429}),
    Response.json(unavailable),
    Response.json(ok,{status:503}),
    new Response('unavailable',{status:502}),
    new Response('truncated data'),
    Response.json(null),
    Response.json({...ok,result:{}}),
    Response.json({...ok,result:{identity:''}})
  ];
  for(const r of replies){
    current=r;
    await assert.rejects(guard(true,false),/VALIDATOR_UNAVAILABLE/);
  }
  for(const value of [wrong,{...ok,id:2},{...ok,jsonrpc:'1.0'},{...ok,error:{code:-32005}}]){
    current=Response.json(value);
    await assert.rejects(guard(true,false),/WRONG_VALIDATOR|PROOF_MISMATCH/);
  }
  for(const relative of [true,false]){
    const when=relative?'12':new Date(now+12500).toUTCString();
    current=Response.json(unavailable,{status:429,headers:{'Retry-After':when}});
    await assert.rejects(guard(true,false),/VALIDATOR_UNAVAILABLE/);
    const before=count;
    now+=11000;
    await assert.rejects(guard(true,false),/VALIDATOR_UNAVAILABLE/);
    assert.equal(count,before);
    now+=2500;
  }
  current=Response.json(ok);
  await guard(true,false);
  assert.equal(count,replies.length+7);
  await guard(true,false);
  assert.equal(count,replies.length+7);
  now+=21000;
  current=Response.json(wrong);
  await assert.rejects(guard(true,false),/WRONG_VALIDATOR/);
  assert.equal(count,replies.length+8);
});
