// Only for offline QA. Read the saved commands after the game, never as input to a player.
import assert from 'node:assert/strict';
export function commandIntervals(rows){
  let still=0,fixed=0,turns=0,moves=0,shots=0,last,first;
  for(const r of rows){
    if(r.kind!=='Input'){
      if(r.kind==='Attack'||r.kind==='Ability')shots++;
      last=first=undefined;
      continue;
    }
    const {mx:x,mz:z}=JSON.parse(r.payload);
    const d=Math.hypot(x,z);
    assert.ok(Number.isFinite(d));
    const next={step:r.step,x:d?x/d:0,z:d?z/d:0};
    if(last&&next.step-last.step<=10&&last.step<=next.step){
      if(last.x*next.x+last.z*next.z<-.95)turns++;
      if(Math.hypot(next.x-first.x,next.z-first.z)>1e-4)first=next;
    }else first=next;
    if(d)fixed=Math.max(fixed,next.step-first.step);
    else still=Math.max(still,next.step-first.step);
    moves++;
    last=next;
  }
  const seconds=n=>Math.round(n*100/30)/100;
  return {inputs:moves,attacksAndAbilities:shots,abruptReversals:turns,
    longestUninterruptedStopSeconds:seconds(still),longestFixedDirectionSeconds:seconds(fixed)};
}

export function analyze(db){
  const records=db.prepare('SELECT snapshot FROM room_snapshots').all();
  assert.equal(records.length,1);
  const saved=JSON.parse(records[0].snapshot);
  const get=db.prepare('SELECT kind,payload,step FROM room_actions WHERE actor=? ORDER BY seq');
  return saved.Roster.map((w,i)=>({seat:i,champion:saved.Champions[i],...commandIntervals(get.iterate(w))}));
}
