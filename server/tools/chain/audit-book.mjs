// Replay the authenticated report independently of the server's materialized account balances.
import assert from 'node:assert/strict';
import {createHash} from 'node:crypto';
import {addresses} from './layout.mjs';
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

export const sum=ns=>ns.reduce((a,b)=>a+b,0);
export function replay({room,receipt,mode,modeKey,balances,ledger}){
  assert.ok(/^m[1-9][0-9]*$/.test(room.id));
  for(const r of [room,receipt]){
    assert.equal(r.id,room.id);assert.equal(r.state,'Settled');assert.equal(r.mode,mode);
  }
  const players=room.players.map(p=>p.wallet);
  const q={id:modeKey,mode,players};
  addresses(q);
  const incoming=room.players.map(({paid,stake,wallet})=>{
    assert.equal(paid,true);
    assert.ok(Number.isSafeInteger(stake)&&stake>=0&&stake<=15_000_000);
    const joins=ledger.filter(e=>e.eventId===room.id+':join:'+wallet);
    assert.equal(joins.length,1);
    assert.equal(joins[0].type,'join');
    const required=[{from:'external',to:'pot',amount:2_000_000}];
    if(stake)required.push({from:'external',to:'armor:'+wallet,amount:stake});
    assert.deepEqual(joins[0].entries,required);
    return stake+2_000_000;
  });
  assert.equal(ledger.filter(e=>e.type==='join').length,4);
  assert.equal(ledger.filter(e=>e.type==='settle_payout').length,1);
  assert.equal(ledger.at(-1).eventId,room.id+':settle:payout');
  assert.equal(ledger.at(-1).type,'settle_payout');
  const cash=new Map(),due=players.map(()=>0);
  let reserve=0;
  const move=(name,n)=>{
    assert.ok(typeof name==='string'&&name.length>0);
    const next=(cash.get(name)??0)+n;
    assert.ok(Number.isSafeInteger(next));
    cash.set(name,next);
  };
  const events=ledger.map((row,i)=>{
    assert.equal(row.seq,i+1);assert.ok(row.eventId.startsWith(room.id+':'));
    const proof=digest(row);
    for(const {from,to,amount} of row.entries){
      assert.notEqual(from,to);
      assert.equal(from==='external',row.type==='join');
      assert.equal(to==='external',row.type==='settle_payout');
      move(from,-amount);move(to,amount);
      if(to!=='external')continue;
      if(from==='reserve'){reserve+=amount;continue;}
      const seat=players.findIndex(w=>['armor:','earnings:','returned:'].some(s=>from===s+w));
      assert.ok(seat>=0);due[seat]+=amount;
    }
    for(const [k,n] of cash)assert.ok(n>=0||k==='external');
    return proof;
  });
  assert.deepEqual(Object.fromEntries(cash),balances);
  assert.ok([...cash.values()].every(n=>n===0));
  assert.equal(sum(incoming),sum(due)+reserve);
  assert.equal(receipt.platformReserve,reserve);
  assert.deepEqual(receipt.payouts,Object.fromEntries(players.map((p,i)=>[p,due[i]])));
  // All four seats pay and reconcile. Only participants who stayed can be ranked.
  const out=room.players.filter(p=>p.abandoned===true).map(p=>p.wallet);
  const forfeits=ledger.filter(e=>e.type==='forfeit').map(e=>e.eventId);
  assert.deepEqual(forfeits.sort(),out.map(w=>room.id+':forfeit:'+w).sort());
  const eligible=players.filter(w=>!out.includes(w));
  assert.equal(receipt.rows.length,eligible.length);
  assert.deepEqual(receipt.rows.map(r=>r.wallet),receipt.standings);
  assert.deepEqual(new Set(receipt.standings),new Set(eligible));
  for(const [i,r] of receipt.rows.entries()){
    assert.equal(r.payout,receipt.payouts[r.wallet]);
    // Tied players share the previous rank. The next distinct rank skips the tied seats.
    assert.ok(r.place===i+1||(i>0&&r.place===receipt.rows[i-1].place));
  }
  return {q,incoming,due,reserve,events,roots:roots(q,events)};
}
