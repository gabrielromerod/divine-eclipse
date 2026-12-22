import {checkDatabase} from './audit-db.test.mjs';
// Ledger and proof regressions. Read only the already collected simulated reports, never a wallet.
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {hash,addresses} from './layout.mjs';
import {replay} from './audit-book.mjs';
import {select} from './audit-phone.mjs';
import {plan,verifyState,explorer} from './audit-plan.mjs';
import bs58 from 'bs58';

function fromLocal(n){
  const a=JSON.parse(readFileSync(new URL('../../../tests/fixtures/online/automated/A0'+n+'.json',import.meta.url)));
  const {mode,ledger,id,allAccounts,entryValues,result}=a;
  const room={id,mode,state:'Settled',players:entryValues.map(s=>({...s,paid:true}))};
  return {mode,room,modeKey:hash(id).toString('hex'),ledger,receipt:{...result,mode},balances:Object.fromEntries(allAccounts)};
}
const change=(obj,modify)=>{const copy=structuredClone(obj);modify(copy);return copy;};
for(let i=1;i<=8;i++){
  const local=fromLocal(i);
  replay(local);
  for(const edit of [
    x=>x.ledger[0].entries[0].amount++,x=>x.ledger[0].seq++,x=>x.ledger.splice(2,0,x.ledger[2]),
    x=>x.ledger.pop(),x=>x.room.players[1].stake+=1_000_000,x=>x.receipt.platformReserve--,
    x=>x.receipt.rows[1].payout++,x=>delete x.balances.pot,x=>x.receipt.mode='solana',
    x=>x.ledger.at(-1).entries[0].to='other',x=>x.room.players[2].paid=false])
    assert.throws(()=>replay(change(local,edit)));
}
console.log('Eight settled local journals replayed, including armor. 88 changed reports refused.');

function trial(mode,sample=fromLocal(5)){
  const sol=mode==='solana';
  // Use deterministic fictional public identifiers for fixtures. No private keys or wallet calls.
  let data=JSON.stringify(sample);
  if(sol)for(const {wallet} of sample.room.players)
    data=data.replaceAll(wallet,bs58.encode(hash('synthetic',wallet)));
  const r=JSON.parse(data);
  r.mode=r.receipt.mode=r.room.mode=mode;
  const book=replay(r),{log,room}=addresses(book.q);
  const make=name=>bs58.encode(Buffer.concat([hash(name),hash('test',name)]));
  const proof=(operation,er=false)=>{
    const signature=make(operation),baseSignature=er?make(operation+':base'):'';
    return {operation,signature,url:explorer(signature,er),baseSignature,baseUrl:er?explorer(baseSignature):''};
  };
  r.status='confirmed';r.checkpoints=[{index:1,elapsed:30,sequence:5}];
  const deposits=sol?book.q.players.map((_,i)=>proof('deposit:'+i)):[];
  r.payments=deposits.map((p,i)=>({wallet:book.q.players[i],until:60,amount:book.incoming[i],signature:p.signature}));
  const finish=proof('return',true),settle=proof('settle');
  r.proof={ledgerAddress:log.toString(),roomAddress:room.toString(),status:r.status,anchored:true,
    proofs:[proof('open'),...deposits,proof('delegate'),proof('checkpoint:1',true),finish,settle],
    settlement:settle.signature,settlementUrl:settle.url,ledgerUrl:finish.url};
  r.linked=sol?book.q.players.map((wallet,i)=>({wallet,transferId:r.room.id+':payout:'+wallet,
    amount:book.due[i],signature:settle.signature,status:'paid'})).filter(t=>t.amount):[];
  return r;
}
// The phone's public local journal contains actual earnings and intact stake.
const exit=JSON.parse(readFileSync(new URL('../../../tests/fixtures/online/phone/m6/audit.json',import.meta.url))).exitJournal;
const departure=exit.room.players.find(s=>s.abandoned);
assert.equal(replay(exit).due[exit.room.players.indexOf(departure)],1_000_000);
for(const edit of [
  x=>x.room.players[0].abandoned=false,
  x=>x.room.players[2].abandoned=true,
  x=>x.ledger.find(e=>e.type==='forfeit').eventId+=':extra',
  x=>x.receipt.rows[0].place=0,
  x=>x.receipt.rows.pop(),
  x=>x.receipt.payouts[departure.wallet]--,
  x=>{x.receipt.standings[0]=x.receipt.rows[0].wallet=departure.wallet;x.receipt.rows[0].payout=x.receipt.payouts[departure.wallet]}
])assert.throws(()=>replay(change(exit,edit)));
checkDatabase(trial('simulated',exit));
select('D05',exit,departure.wallet);
const broken=JSON.parse(readFileSync(new URL('../../../tests/fixtures/online/phone/m7/audit.json',import.meta.url))).exitJournal;
const index=broken.room.players.findIndex(s=>s.abandoned);
assert.equal(replay(broken).due[index],0);
assert.throws(()=>select('D05',broken,broken.room.players[index].wallet));
console.log('A fully broken armor exit cannot qualify as a return of intact stake.');
console.log('One phone exit reconciled as four paid seats and three ranked seats. Seven false reports refused.');
for(const mode of ['simulated','solana']){
  const r=trial(mode),a=plan(r),root=a.roots.at(-1),zero=[0,0,0,0];
  const state={room:{closed:true,delegated:true,cancelled:false,received:a.sim?zero:a.incoming,
    amounts:a.sim?zero:a.due,reserve:a.sim?0:a.reserve,root},
    committed:{owned:true,sealed:true,index:2,sequence:r.ledger.length,root}};
  verifyState(a,state);checkDatabase(r);
  const edits=[x=>x.proof.proofs.pop(),x=>x.proof.proofs.push(x.proof.proofs[0]),
    x=>x.proof.ledgerUrl=x.proof.settlementUrl,x=>x.proof.anchored=false,x=>x.status='held',
    x=>x.proof.proofs[0].url+='a',x=>x.checkpoints[0].elapsed=25,x=>x.checkpoints[0].sequence+=500,
    x=>x.checkpoints.length=0,x=>x.proof.proofs.at(-2).baseSignature='',
    x=>x.proof.ledgerAddress=x.proof.roomAddress,x=>x.proof.proofs[1].signature=x.proof.proofs[0].signature];
  if(!a.sim)edits.push(x=>x.linked[0].amount++,x=>x.linked[0].transferId+='_',
    x=>x.linked[0].signature=x.payments[0].signature,x=>x.payments[0].amount--,x=>x.payments.pop());
  else edits.push(x=>x.payments.push({}),x=>x.linked.push({}));
  for(const edit of edits)assert.throws(()=>plan(change(r,edit)));
  const alters=[x=>x.committed.index++,x=>x.room.root='',x=>x.committed.sequence--,x=>x.committed.owned=false,
    x=>x.committed.sealed=false,x=>x.room.amounts[0]++,x=>x.room.received[0]++,x=>x.room.reserve++,x=>x.room.cancelled=true];
  for(const edit of alters)assert.throws(()=>verifyState(a,change(state,edit)));
  console.log(mode,edits.length+alters.length,'invalid proof fixtures rejected. No network.');
}
