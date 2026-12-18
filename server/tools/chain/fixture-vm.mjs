// Translate web3.js transactions and accounts only at the offline VM boundary.
// The production transaction builder and message bytes are identical to the release runner.
import {LiteSVM as KitVM,FailedTransactionMetadata} from 'litesvm';
import {getTransactionDecoder} from '@solana/kit';
import {PublicKey} from '@solana/web3.js';
import assert from 'node:assert/strict';

export {FailedTransactionMetadata};
const decoder=getTransactionDecoder();

export class FixtureVM {
  #vm=new KitVM().withSigverify(false).withTransactionHistory(0n);
  addProgram(key,bytes){this.#vm.addProgram(key.toBase58(),bytes);}
  getAccount(key){
    const a=this.#vm.getAccount(key.toBase58());
    if(!a.exists)return null;
    const lamports=Number(a.lamports);
    assert.ok(Number.isSafeInteger(lamports));
    return {data:Buffer.from(a.data),owner:new PublicKey(a.programAddress),executable:a.executable,lamports};
  }
  setAccount(key,{owner,data,executable,lamports}){
    assert.ok(Number.isSafeInteger(lamports)&&lamports>=0);
    this.#vm.setAccount({address:key.toBase58(),programAddress:owner.toBase58(),
      data,executable,lamports:BigInt(lamports),space:BigInt(data.length)});
  }
  latestBlockhash(){return this.#vm.latestBlockhash();}
  minimumBalanceForRentExemption(len){return this.#vm.minimumBalanceForRentExemption(len);}
  sendTransaction(tx){
    const wire=tx.serialize({requireAllSignatures:false,verifySignatures:false});
    const decoded=decoder.decode(wire);
    assert.deepEqual(Buffer.from(decoded.messageBytes),tx.serializeMessage());
    return this.#vm.sendTransaction(decoded);
  }
}
