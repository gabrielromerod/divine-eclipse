// Pure fixtures, no wallet interaction or remote calls.
import assert from 'node:assert/strict';
import {test} from 'node:test';
import {slots,slot,labType} from './acceptance.mjs';
import {spec} from './supply-plan.mjs';
import {select} from './audit-phone.mjs';

test('twenty unique slots, ten per mode, thirteen anchored and seven local',()=>{
  assert.equal(slots.length,20);
  assert.equal(new Set(slots.map(s=>s.id)).size,20);
  assert.equal(slots.filter(s=>s.anchored).length,13);
  assert.equal(slots.filter(s=>s.type==='phone'&&s.anchored).length,6);
  assert.equal(slots.filter(s=>s.type==='players').length,4);
  assert.throws(()=>slot('A08'));
  for(const mode of ['solana','simulated']){
    assert.equal(slots.filter(s=>s.mode===mode).length,10);
    assert.equal(slots.filter(s=>s.mode===mode&&s.type==='phone').length,3);
  }
  for(const s of slots){
    if(s.mode==='simulated')assert.throws(()=>spec(s.id));
    else assert.equal(spec(s.id).phone,s.type==='phone');
    for(const level of ['easy','normal','hard']){
      if(s.type==='players'||s.type==='bots'&&s.level===level)assert.equal(labType(s.id,level),s.type);
      else assert.throws(()=>labType(s.id,level));
    }
  }
  assert.deepEqual(['A13','A14','A15'].map(id=>slot(id).level),['easy','normal','hard']);
});

const transfer=(from,to,amount)=>({from,to,amount});
function sample(id){
  const players=['phone','web','mac','other'].map((wallet,i)=>({wallet,stake:i?0:1_000_000,
    abandoned:id==='D05'&&i===0,bot:i===3}));
  return {room:{id:'m8',players},mode:slot(id).mode,ledger:[]};
}

test('D02 requires the phone stake, web seat and actual credit to another seat',()=>{
  const r=sample('D02'),valid=()=>select('D02',r,'phone','web');
  const part=transfer('armor:phone','earnings:web',116666);
  r.ledger.push({type:'break_armor',entries:[part]});
  valid();
  assert.throws(()=>select('D02',r,'phone','other'));
  assert.throws(()=>select('D02',r,'phone','phone'));
  assert.throws(()=>select('D02',r,'web','phone'));
  for(const to of ['ascension','earnings:phone','earnings:unknown']){
    part.to=to;assert.throws(valid);
  }
  part.to='earnings:web';part.amount=0;assert.throws(valid);
  part.amount=1;r.room.players[0].stake=0;assert.throws(valid);
});

test('D05 requires intact armor, full earnings, exact proportions and final return',()=>{
  const r=sample('D05'),valid=()=>select('D05',r,'phone');
  r.receipt={payouts:{phone:1_000_000}};
  r.ledger=[{type:'join',entries:[transfer('external','armor:phone',1_000_000)]},
    {type:'contract',entries:[transfer('contracts','earnings:phone',550_000)]},
    {type:'forfeit',eventId:'m8:forfeit:phone',entries:[
      transfer('armor:phone','returned:phone',1_000_000),transfer('earnings:phone','forfeit',550_000),
      transfer('forfeit','earnings:web',183334),transfer('forfeit','earnings:mac',183333),
      transfer('forfeit','earnings:other',183333)]}];
  valid();
  const moves=r.ledger[2].entries;
  moves[2].amount--;moves[3].amount++;assert.throws(valid);
  moves[2].amount++;moves[3].amount--;
  r.receipt.payouts.phone--;assert.throws(valid);r.receipt.payouts.phone++;
  r.ledger[1].entries[0].amount=0;assert.throws(valid);
  r.ledger[1].entries[0].amount=550000;
  r.room.players[0].abandoned=false;assert.throws(valid);
});

test('D01 and D06 require Solana. D03 and D04 require simulated players',()=>{
  for(const id of ['D01','D03','D04','D06']){
    const r=sample(id),valid=()=>select(id,r,'phone','web');
    valid();
    if(id==='D03'){r.room.players[2].bot=true;assert.throws(valid);r.room.players[2].bot=false;}
    r.mode=r.mode==='solana'?'simulated':'solana';assert.throws(valid);
  }
});
