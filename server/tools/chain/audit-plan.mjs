// Bind all links, wallets, scopes and amounts before making any read-only RPC request.
import assert from 'node:assert/strict';
import bs58 from 'bs58';
import {addresses,erUrl} from './layout.mjs';
import {replay} from './audit-book.mjs';

export function explorer(sig,er=false){
  assert.equal(typeof sig,'string');assert.ok(sig.length>=64&&sig.length<=88);
  assert.equal(bs58.decode(sig).length,64);
  return 'https://explorer.solana.com/tx/'+sig+
    (er?'?cluster=custom&customUrl='+encodeURIComponent(erUrl):'?cluster=devnet');
}
export function plan(report){
  const book=replay(report);
  const {q,roots,incoming,due,reserve}=book;
  const {sim,log,room}=addresses(q);
  const {proof,linked,checkpoints,payments}=report;
  assert.equal(report.status,'confirmed');assert.equal(proof.status,'confirmed');assert.equal(proof.anchored,true);
  assert.equal(proof.ledgerAddress,log.toString());assert.equal(proof.roomAddress,room.toString());
  const byId=new Map(proof.proofs.map(p=>[p.operation,p]));
  const seen=new Set(),jobs=[];
  function job(operation,op,rest={}){
    const p=byId.get(operation);assert.ok(p);
    const er=op==='checkpoint'||op==='return';
    assert.equal(p.url,explorer(p.signature,er));
    for(const sig of er?[p.signature,p.baseSignature]:[p.signature]){
      assert.ok(!seen.has(sig));seen.add(sig);
    }
    if(er)assert.equal(p.baseUrl,explorer(p.baseSignature));
    else {assert.equal(p.baseSignature,'');assert.equal(p.baseUrl,'');}
    jobs.push({proof:p,request:{...q,op,...rest}});
    return p;
  }
  const n=roots.length-1,root=roots[n];
  job('open','open');
  assert.equal(payments.length,sim?0:4);
  if(!sim){
    q.players.forEach((wallet,seat)=>{
      const p=payments.find(row=>row.wallet===wallet);
      assert.equal(p.amount,incoming[seat]);assert.ok(Number.isSafeInteger(p.until)&&p.until>0);
      const j=job('deposit:'+seat,'deposit',{seat,amount:p.amount,until:p.until});
      assert.equal(j.signature,p.signature);
    });
  }
  job('delegate','delegate');
  assert.ok(checkpoints.length>0);
  let last=0;
  checkpoints.forEach(({index,elapsed,sequence},i)=>{
    assert.equal(index,i+1);assert.ok(Number.isSafeInteger(elapsed)&&Math.floor(elapsed/30)===index);
    assert.ok(Number.isSafeInteger(sequence)&&sequence>=last&&sequence<=n);last=sequence;
    job('checkpoint:'+index,'checkpoint',{index,sequence,root:roots[sequence],finish:false});
  });
  const terminal=job('return','return',{index:checkpoints.length+1,sequence:n,root,finish:true});
  assert.equal(proof.ledgerUrl,terminal.url);
  const settlement=job('settle','settle',{sequence:n,root,amounts:due,reserve,cancelled:false});
  assert.equal(proof.settlement,settlement.signature);assert.equal(proof.settlementUrl,settlement.url);
  assert.equal(proof.proofs.length,jobs.length);
  const positive=q.players.filter((_,i)=>due[i]>0);
  assert.equal(linked.length,sim?0:positive.length);
  if(!sim)for(const wallet of positive){
    const t=linked.find(row=>row.wallet===wallet);
    assert.equal(t.amount,due[q.players.indexOf(wallet)]);assert.equal(t.status,'paid');
    assert.equal(t.signature,settlement.signature);assert.equal(t.transferId,report.room.id+':payout:'+wallet);
  }
  return {...book,sim,jobs};
}

export function verifyState(audit,{room,committed}){
  const {roots,sim,due,incoming,jobs,reserve}=audit;
  assert.ok(room.closed&&room.delegated&&!room.cancelled&&committed.owned&&committed.sealed);
  assert.equal(room.root,roots.at(-1));assert.equal(committed.root,room.root);
  assert.equal(committed.sequence,roots.length-1);
  assert.equal(committed.index,jobs.filter(j=>j.proof.baseSignature).length);
  assert.deepEqual(room.received,sim?[0,0,0,0]:incoming);
  assert.deepEqual(room.amounts,sim?[0,0,0,0]:due);
  assert.equal(room.reserve,sim?0:reserve);
}
