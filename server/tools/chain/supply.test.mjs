// Only generated public addresses and fictitious balances. There are no RPCs and no real signing.
import {test} from 'node:test';
import assert from 'node:assert/strict';
import {Keypair,SystemInstruction,Transaction} from '@solana/web3.js';
import {decodeTransferCheckedInstruction} from '@solana/spl-token';
import {ata,mint,treasury} from './layout.mjs';
import {spec,funding,plan} from './supply-plan.mjs';

const rent=2_039_280, order=['treasury','bot1','bot2','bot3','bot4','headless1','headless2','headless3','headless4',
  'android','browser'];
const accounts=order.map((name,i)=>{
  const publicKey=i?Keypair.generate().publicKey:treasury;
  return {name,address:String(publicKey),publicKey,lamports:i?0:250_000_000,units:i?0:20_000_000,exists:!i};
});
const state=(count=9)=>accounts.slice(0,count).map(w=>({...w}));
function apply(id,people){
  const next=plan(id,people,rent);
  const byAddress=p=>people.find(w=>w.address===p);
  const original=people.reduce((sum,w)=>sum+w.units,0);
  const ops=new Set();
  for(const row of next.rows){
    const src=byAddress(row.source),dst=byAddress(row.address);
    const op=funding(id,row);
    assert.ok(!ops.has(op.id));ops.add(op.id);
    const ix=op.instructions.slice();
    const tx=new Transaction({feePayer:treasury,recentBlockhash:String(mint)}).add(...ix);
    assert.ok(tx.serialize({requireAllSignatures:false,verifySignatures:false}).length<=1232);
    if(row.create){assert.ok(!dst.exists);assert.ok(ix.shift().keys[1].pubkey.equals(ata(dst.publicKey)));dst.exists=true;}
    if(row.lamports){
      const s=SystemInstruction.decodeTransfer(ix.shift());
      assert.ok(s.fromPubkey.equals(src.publicKey)&&s.toPubkey.equals(dst.publicKey));
      assert.equal(s.lamports,BigInt(row.lamports));
      src.lamports-=row.lamports;dst.lamports+=row.lamports;
    }
    if(row.units){
      const transfer=decodeTransferCheckedInstruction(ix.shift());
      assert.equal(transfer.data.amount,BigInt(Math.abs(row.units)));
      assert.ok(transfer.keys.mint.pubkey.equals(mint));assert.equal(transfer.data.decimals,6);
      const [a,b]=row.units<0?[dst,src]:[src,dst];
      assert.ok(transfer.keys.owner.pubkey.equals(a.publicKey)&&transfer.keys.source.pubkey.equals(ata(a.publicKey)));
      assert.ok(transfer.keys.destination.pubkey.equals(ata(b.publicKey)));
      assert.ok(!['android','browser'].includes(a.name));
      src.units-=row.units;dst.units+=row.units;
    }
    assert.equal(ix.length,0);
    assert.ok(people.every(w=>w.lamports>=0&&w.units>=0)&&people[0].units>=8_000_000);
  }
  assert.equal(people[0].units,next.remaining);
  assert.equal(people.reduce((s,w)=>s+w.units,0),original);
  return next;
}
test('two browser rooms use only the dedicated Phantom identity and three bots',()=>{
  const players=state();
  apply('bots-first',players);
  players.push({...accounts.at(-1)});
  const first=apply('W01',players);
  assert.equal(first.remaining,12_000_000);
  assert.equal(first.rows.at(-1).source,players[1].address);
  assert.equal(first.rows.at(-1).name,'browser');
  assert.equal(first.rows.at(-1).units,2_000_000);
  assert.deepEqual(players.slice(1,5).map(w=>w.units),[2_000_000,2_000_000,2_000_000,0]);
  assert.equal(players.at(-1).lamports,2_000_000);
  // Return the first room's 8 test USDC to the seats and the reserve before a new quote.
  players[0].units+=800_000;
  players[1].units=3_000_000;players[2].units=2_000_000;players[3].units=1_000_000;
  players.at(-1).units=1_200_000;
  const next=apply('W02',players);
  assert.equal(next.rows.at(-1).units,800_000);
  assert.equal(next.remaining,12_000_000);
  assert.throws(()=>plan('W01',state(10),rent),/WRONG_COHORT/);
  assert.throws(()=>spec('W03'));
});
test('four server bots first, four network seats next, then bot matches. Preserve one full room',()=>{
  const p=state();
  assert.equal(apply('bots-first',p).rows.length,4);
  assert.equal(apply('A09',p).rows.length,8);
  assert.equal(apply('A10',p).rows.length,0);
  p[5].units+=2_000_000;p[6].units=0;
  assert.equal(apply('A11',p).rows.length,2);
  assert.equal(apply('A12',p).rows.length,0);
  assert.equal(apply('A13',p).rows.length,8);
  assert.equal(apply('A14',p).remaining,12_000_000);
  assert.equal(apply('A15',p).remaining,12_000_000);
});

test('D01 and D02 route the exact shortfall through bot1 and allow only one test USDC of armor',()=>{
  const p=state(11);
  apply('bots-first',p.slice(0,9));
  const first=apply('D01',p.slice(0,10));
  assert.equal(first.remaining,12_000_000);
  assert.equal(first.rows.at(-1).source,p[1].address);
  assert.deepEqual(p.slice(1,5).map(w=>w.units),[2_000_000,2_000_000,2_000_000,0]);
  assert.equal(p[9].units,2_000_000);
  assert.equal(p[10].units,0);
  p[9].units=0;
  p[0].units=10_999_999;
  assert.throws(()=>plan('D02',p,rent),/INSUFFICIENT_FUNDS/);
  p[0].units=12_000_000;
  const second=apply('D02',p);
  assert.equal(second.remaining,9_000_000);
  assert.ok(second.rows.slice(-2).every(r=>r.source===p[1].address&&r.wallet));
  for(const w of [p[1],p[2],p[9],p[10]])assert.equal(w.lamports,2_000_000);
  assert.equal(p[9].units,3_000_000);
  assert.equal(p[10].units,2_000_000);
  assert.throws(()=>plan('D06',p.slice(0,10),rent),/INSUFFICIENT_FUNDS/);
  p[1].units+=1_000_000; // Test USDC returned to a server participant from a completed room.
  assert.equal(apply('D06',p.slice(0,10)).remaining,8_000_000);
});
test('refuse a reserve one unit short, insufficient fees and wrong cohort or input',()=>{
  const p=state();p[0].units=15_999_999;
  assert.throws(()=>plan('A09',p,rent),/INSUFFICIENT_FUNDS/);
  p[0].units++;p[0].lamports=80_000_000;
  assert.throws(()=>plan('A09',p,rent),/INSUFFICIENT_FUNDS/);
  assert.throws(()=>plan('D02',state(),rent),/WRONG_COHORT/);
  for(const id of ['D03','D04','D05','../A09','A08','A16','mainnet'])assert.throws(()=>spec(id));
  const changed=state();changed[2]=changed[1];
  assert.throws(()=>plan('A09',changed,rent));
  const r=plan('D01',state(10),rent).rows.at(-1);
  assert.throws(()=>funding('D01',{...r,units:-1}),/NO_PLAYER_DEBITS/);
});
