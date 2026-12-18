// Offline-only mirrors of the DLP 3.1.0 full-state builder and undelegation account order.
// LiteSVM supplies the validator role. No signing, no RPC and no submission outside that VM.
import {PublicKey,SystemProgram,Transaction,TransactionInstruction} from '@solana/web3.js';
import * as sdk from '@magicblock-labs/ephemeral-rollups-sdk';
import {key,writable,u32,u64,validator,program,treasury,delegation} from './layout.mjs';
import {matchesCommit} from './commit-proof.mjs';
import {FailedTransactionMetadata} from './fixture-vm.mjs';
import assert from 'node:assert/strict';

export function validatorFixture(vm,log){
  const pda=(name,k)=>PublicKey.findProgramAddressSync([Buffer.from(name),k.toBuffer()],delegation);
  const [record,r]=pda('delegation',log),[metadata,m]=pda('delegation-metadata',log);
  const [fees,f]=pda('v-fees-vault',validator),protocol=sdk.feesVaultPda();
  assert.ok(fees.equals(sdk.validatorFeesVaultPdaFromValidator(validator)));
  assert.ok(record.equals(sdk.delegationRecordPdaFromDelegatedAccount(log)));
  assert.ok(metadata.equals(sdk.delegationMetadataPdaFromDelegatedAccount(log)));
  const system=key(SystemProgram.programId);
  const signer=key(validator,true,true);
  const vault={owner:delegation,data:Buffer.alloc(8),lamports:1_000_000,executable:false};
  vm.setAccount(protocol,vault);
  vm.setAccount(fees,vault);
  vm.setAccount(validator,{...vault,owner:SystemProgram.programId,data:Buffer.alloc(0),lamports:200_000_000});
  function tx(keys,...fields){
    return new Transaction({feePayer:validator,recentBlockhash:vm.latestBlockhash()})
      .add(new TransactionInstruction({programId:delegation,keys,data:Buffer.concat(fields)}));
  }
  function send(t){
    const res=vm.sendTransaction(t);
    if(res instanceof FailedTransactionMetadata)throw Error(res.err()+' '+res.meta().logs().slice(-5));
    return Number(res.computeUnitsConsumed());
  }
  function split(request,info){
    const state=writable(sdk.commitStatePdaFromDelegatedAccount(log));
    const receipt=writable(sdk.commitRecordPdaFromDelegatedAccount(log));
    const config=key(pda('p-conf',program)[0]);
    const prepared=tx([signer,key(log),state,receipt,key(record),writable(metadata),key(fees),config,system],
      u64(1),u64(request.index),u64(info.lamports),Buffer.of(+request.finish),u32(info.data.length),Buffer.from(info.data));
    const previous=vm.getAccount(log).data;
    const prepareCost=send(prepared);
    assert.deepEqual(vm.getAccount(log).data,previous);
    assert.ok(matchesCommit(request,{transaction:{message:prepared.compileMessage()},meta:{err:null}}));
    const landed=tx([signer,writable(log),state,receipt,writable(record),writable(metadata),writable(fees),system],u64(2));
    const finalizeCost=send(landed);
    const finalReceipt={transaction:{message:landed.compileMessage()},meta:{err:null}};
    assert.equal(matchesCommit(request,finalReceipt),false);
    assert.equal(matchesCommit(request,finalReceipt,true),true);
    return {prepareCost,finalizeCost};
  }
  function finalize(request,info){
    const {index,finish}=request;
    const t=tx([signer,writable(log),writable(record),writable(metadata),writable(fees),system],
      u64(21),u64(index),u64(info.lamports),Buffer.from([+finish,0,r,m,f,0,0,0]),Buffer.from(info.data));
    const units=send(t);
    const receipt={transaction:{message:t.compileMessage()},meta:{err:null}};
    assert.ok(matchesCommit(request,receipt));
    assert.equal(matchesCommit({...request,index:index+1},receipt),false);
    return units;
  }
  function undelegate(){
    return send(tx([signer,writable(log),key(program),writable(sdk.undelegateBufferPdaFromDelegatedAccount(log)),
      key(sdk.commitStatePdaFromDelegatedAccount(log)),key(sdk.commitRecordPdaFromDelegatedAccount(log)),
      writable(record),writable(metadata),writable(treasury),writable(protocol),writable(fees),system],u64(3)));
  }
  return {record,metadata,vault,finalize,split,undelegate};
}
