import {test} from 'node:test';
import assert from 'node:assert/strict';
import {policy,validatePhone} from './phone-policy.mjs';
import {slots} from './acceptance.mjs';
import {program,treasury,mint} from './layout.mjs';

test('handset QA uses the slot allocation and the deployed program pins',()=>{
  for(const row of slots){
    if(row.type!=='phone')assert.throws(()=>policy(row.id));
    else assert.deepEqual(policy(row.id),{
      mode:row.mode,program:String(program),treasury:String(treasury),mint:String(mint)
    });
  }
  assert.throws(()=>policy("D07"));
});

test('the dedicated phone marker must name the test account and a fresh Devnet installation',()=>{
  const valid={address:'dedicated',freshInstall:true,devnet:true};
  validatePhone(valid,'dedicated');
  for(const patch of [{address:'different'},{devnet:1},{freshInstall:'true'},{devnet:false},{freshInstall:false}]){
    assert.throws(()=>validatePhone({...valid,...patch},'dedicated'),/PHONE_IDENTITY/);
  }
});
