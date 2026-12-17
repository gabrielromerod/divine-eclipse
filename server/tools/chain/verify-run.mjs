import assert from 'node:assert/strict';
import {base,guard,read} from './rpc.mjs';
import {ata,addresses,treasury} from './layout.mjs';
import {createHash} from 'node:crypto';
import {roots} from './accounts.mjs';

export function digest(row){
  const h=createHash('sha256');
  function int(n){const b=Buffer.alloc(4);b.writeInt32LE(n);h.update(b);}
  function text(s){const b=Buffer.from(s);int(b.length);h.update(b);}
  text('divine:event:v1');text(row.type);int(row.entries.length);
  for(const m of row.entries){
    text(m.from);text(m.to);assert.ok(Number.isSafeInteger(m.amount)&&m.amount>0);
    const b=Buffer.alloc(8);b.writeBigInt64LE(BigInt(m.amount));h.update(b);
  }
  return {id:row.eventId,digest:h.digest('hex')};
}
export async function verifyRun(report){
  assert.equal(report.mode,'solana');assert.equal(report.status,'confirmed');
  assert.equal(report.receipt.state,'Settled');
  assert.equal(report.ledger.filter(r=>r.type==='settle_payout').length,1);
  assert.ok(Object.values(report.balances).every(v=>v===0));
  assert.equal(report.proof.anchored,true);
  const q={id:report.modeKey,mode:report.mode,players:report.room.players.map(p=>p.wallet)};
  await guard(true);
  const {room,committed}=await read(q);
  assert.ok(room.closed&&committed.owned&&committed.sealed&&!room.cancelled);
  assert.deepEqual(room.received,[2_000_000,2_000_000,2_000_000,2_000_000]);
  assert.equal(committed.sequence,report.ledger.length);
  assert.equal(room.root,roots(q,report.ledger.map(digest)).at(-1));
  assert.equal(committed.root,room.root);
  assert.equal(report.proof.proofs.filter(p=>p.operation.startsWith('deposit:')).length,4);
  for(const name of ['open','delegate','return','settle'])assert.ok(report.proof.proofs.some(p=>p.operation===name));
  const jobs=report.proof.proofs;
  const commits=jobs.filter(p=>p.operation.startsWith('checkpoint:'));
  assert.ok(commits.length>0&&committed.index===commits.length+1);
  assert.ok([...commits,jobs.find(p=>p.operation==='return')].every(p=>p.baseSignature&&p.baseUrl));
  const sigs=jobs.map(p=>p.baseSignature||p.signature);
  assert.equal(new Set(sigs).size,sigs.length);
  const statuses=await base.getSignatureStatuses(sigs,{searchTransactionHistory:true});
  assert.ok(statuses.value.every(s=>s&&!s.err&&['confirmed','finalized'].includes(s.confirmationStatus)));
  const signature=report.proof.settlement;
  const tx=await base.getTransaction(signature,{commitment:'confirmed',maxSupportedTransactionVersion:0});
  assert.ok(tx?.meta&&!tx.meta.err);
  const keys=tx.transaction.message.getAccountKeys();
  const diff=p=>{
    const account=ata(p),sum=balances=>balances.filter(b=>keys.get(b.accountIndex).equals(account))
      .reduce((n,b)=>n+BigInt(b.uiTokenAmount.amount),0n);
    return Number(sum(tx.meta.postTokenBalances)-sum(tx.meta.preTokenBalances));
  };
  const players=addresses(q).players;
  assert.equal(room.amounts.reduce((a,b)=>a+b)+room.reserve,8_000_000);
  for(const [i,p] of players.entries()){
    assert.equal(diff(p),room.amounts[i]);
    assert.equal(room.amounts[i],report.receipt.payouts[p.toString()]);
  }
  assert.equal(-diff(treasury),8_000_000-room.reserve);
  assert.equal(report.linked.length,room.amounts.filter(n=>n>0).length);
  assert.ok(report.linked.every(t=>t.status==='paid'&&t.signature===signature));
  assert.equal(new Set(report.linked.map(t=>t.transferId)).size,report.linked.length);
  return {programRoot:room.root,received:players.map(diff),reserve:room.reserve,unallocated:0};
}
