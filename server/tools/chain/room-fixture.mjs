// In-memory LiteSVM pair for local integration tests. Never signs or submits a transaction.
import {readFileSync} from 'node:fs';
import {AccountLayout} from '@solana/spl-token';
import assert from 'node:assert/strict';
import * as sdk from '@magicblock-labs/ephemeral-rollups-sdk';
import {addresses,program,treasury,delegation,hash,validator,ata} from './layout.mjs';
import {roomState,journalState} from './accounts.mjs';
import {fixture,sbf} from './journal-fixture.mjs';
import {FixtureVM,FailedTransactionMetadata} from './fixture-vm.mjs';
import {validatorFixture} from './validator-fixture.mjs';
import {canonical,ephemeral} from './transactions.mjs';

export function vmRoom(snapshot,players){
  const dlp=readFileSync(snapshot);
  assert.equal(hash(dlp).toString('hex'),'8ec3eb6ada13b8796710f30c180bc732bbfc6283454469b8e16c7422155fb467');
  const base=fixture(false,players),er=new FixtureVM();
  base.addProgram(delegation,dlp);
  er.addProgram(program,sbf);
  er.addProgram(sdk.MAGIC_PROGRAM_ID,readFileSync(new URL('../../secrets/checkpoint-probe/checkpoint_probe.so',import.meta.url)));

  let validatorRole,session;
  function select(q){
    session??=q.id;
    assert.equal(q.id,session);
    const a=addresses(q);
    validatorRole??=validatorFixture(base,a.log);
    return a;
  }
  function inspect(q){
    const {log,room}=select(q);
    const account=base.getAccount(log),replica=er.getAccount(log);
    const active=account?.owner.equals(delegation)?journalState(replica,q):null;
    return {table:room.toString(),ledger:log.toString(),room:roomState(base.getAccount(room),q),active,
      committed:account?.data.some(Boolean)?journalState(account,q):null};
  }
  function transaction(q){
    const vm=ephemeral(q)?er:base;
    return canonical(q,vm.latestBlockhash());
  }
  const token=p=>Number(AccountLayout.decode(base.getAccount(ata(p)).data).amount);
  function apply(q){
    const {log,room,sim}=select(q);
    const vm=ephemeral(q)?er:base;
    const tx=transaction(q);
    const result=vm.sendTransaction(tx);
    assert.ok(!(result instanceof FailedTransactionMetadata),'VM instruction failed '+q.op);
    if(q.op==='delegate'){
      er.setAccount(log,{...base.getAccount(log),owner:program});
      er.setAccount(treasury,base.getAccount(treasury));
      er.setAccount(sdk.MAGIC_CONTEXT_ID,{owner:sdk.MAGIC_PROGRAM_ID,data:Buffer.alloc(41),executable:false,lamports:3_000_000});
      er.setAccount(sdk.magicFeeVaultPdaFromValidator(validator),validatorRole.vault);
    }else if(q.op==='checkpoint'||q.op==='return'){
      const data=er.getAccount(log);
      assert.deepEqual(er.getAccount(sdk.MAGIC_CONTEXT_ID).data,data.data.subarray(73,114));
      validatorRole.finalize(q,data);
      if(q.op==='return')validatorRole.undelegate();
      assert.deepEqual(base.getAccount(log).data,data.data);
    }else if(q.op==='settle'){
      const settled=roomState(base.getAccount(room),q);
      assert.ok(settled.closed&&settled.root===q.root);
      assert.equal(settled.cancelled,Boolean(q.cancelled));

      if(sim)assert.deepEqual([...settled.amounts,...settled.received,settled.reserve],Array(9).fill(0));
      else{
        assert.deepEqual(settled.amounts,q.amounts);
        assert.equal(settled.reserve,q.reserve);
        assert.equal(token(treasury),q.reserve);
        for(const [i,p] of players.entries())assert.equal(token(p),20_000_000+q.amounts[i]-settled.received[i]);
      }
    }
  }
  return {inspect,transaction,apply,token};
}
