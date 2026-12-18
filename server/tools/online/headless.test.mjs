import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {decide} from './headless.mjs';
import {clear,route,steering} from './surface.mjs';
import {commandIntervals} from './action-analysis.mjs';

const sites=JSON.parse(readFileSync(new URL('../../data/layout.json',import.meta.url))).sites;
const middle={x:0,z:0};
const gap=(a,b)=>Math.hypot(a.x-b.x,a.z-b.z);
test('every static site has a clear path, treating the two collapse locations as closed',()=>{
  let detours=0;
  for(const s of sites){
    const path=route(middle,s.point);
    for(const [i,node] of path.entries())assert.ok(clear(i?path[i-1]:middle,node),s.id);
    assert.ok(gap(path.at(-1)??middle,s.point)<=(s.kind==='Pass'?2:1.5),s.id);
    if(!clear(middle,s.point))detours++;
  }
  assert.equal(sites.length,143);
  assert.ok(detours>90);
  assert.ok(!clear(middle,{x:85,z:0}));
});

test('player can steer around corners from the center to every objective',()=>{
  const objectives=['Altar','Sanctuary','Minor','Boss','Buff','Gold10G','LostRelic','StartingCache','Guardian'];
  for(const s of sites.filter(o=>objectives.includes(o.kind))){
    let me=middle;
    const c={};
    for(let i=0;i<360&&gap(me,s.point)>1.6;i++){
      const next=steering(c,me,s.point,113);
      assert.ok(clear(me,next),s.id);
      const k=Math.min(1,.55/.85,.55/(gap(me,next)||1));
      me={x:me.x+(next.x-me.x)*k,z:me.z+(next.z-me.z)*k};
    }
    assert.ok(gap(me,s.point)<1.6,s.id+' gap '+gap(me,s.point));
  }
});
function driver(){
  const hero={...middle,name:'Horus',id:0,hp:100,max:100,slot:-1,alive:true,hero:true};
  const frame={step:0,units:[hero],zone:{radius:12},you:{unit:0,unlocked:[true,true,true,true],cooldowns:[0,0,0,0]},
    world:{carrying:0,loot:[],caches:[],lostRelic:{},relic:{state:'Dormant'},altars:[],sanctuaries:[middle]}};
  const posts=[];
  const client={state:'Combat',me:0,post:command=>posts.push(command)};
  return {frame,hero,posts,client,drive(){decide(client,frame);frame.step+=3;return posts.at(-1);}};
}
test('patrol within a small safe zone ignores concealed rivals and returns from danger',()=>{
  const {hero,frame,posts,drive}=driver();
  frame.units.push({id:1,hero:true,alive:true,masked:true,get x(){throw Error('concealed');}});
  frame.world.loot.push({x:-30,z:0});
  assert.ok(drive().mx>0);
  assert.equal(posts.length,1);
  hero.x=14;
  assert.ok(drive().mx<0);
});
test('carrier returns to sanctuary and attacks visible target',()=>{
  const {frame,hero,posts,drive}=driver();
  hero.x=4;
  frame.world.carrying=1;
  frame.units.push({...hero,x:6,id:1});
  assert.ok(drive().mx<0);
  assert.equal(posts[0].type,'Ability');assert.equal(posts[0].x,6);
});
test('no fixed movement for three seconds against a wall, no interruption to central capture',()=>{
  const {frame,client,drive}=driver();
  frame.world.loot=[{x:6,z:0}];
  let turn=false;
  for(let i=0;i<32;i++)turn ||= Math.abs(drive().mz)>.5;
  assert.ok(turn);
  assert.equal(client.travelStats.stuckRecoveries,1);
  frame.step+=60;frame.world.relic.state='Funded';frame.world.loot=[];
  for(let i=0;i<220;i++)assert.equal(Math.abs(drive().mx)+Math.abs(drive().mz),0);
});
test('offline input audit resets on attacks and disconnections',()=>{
  const move=(step,mx)=>({kind:'Input',step,payload:JSON.stringify({mx,mz:0})});
  assert.deepEqual(commandIntervals([move(0,0),move(3,0),{kind:'Attack'},move(12,0),move(60,1),move(66,.5),move(69,-1)]),
    {inputs:6,attacksAndAbilities:1,abruptReversals:1,longestUninterruptedStopSeconds:.1,longestFixedDirectionSeconds:.2});
});
