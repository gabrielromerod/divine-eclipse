// Observe the same player view as Unity. No reads from the authority or private server AI.
import {clear,steering} from './surface.mjs';
import {progress,search} from './motion.mjs';
const length=p=>Math.hypot(p.x,p.z);
const delta=(p,q)=>({x:p.x-q.x,z:p.z-q.z});
const distance=(p,q)=>length(delta(p,q));
const center={x:0,z:0};
const nearby=(set,u)=>set.slice().sort((a,b)=>distance(a,u)-distance(b,u))[0];

export function decide(client,frame) {
  const {you,world,zone,step}=frame;
  const me=frame.units[you.unit];
  const bound=zone.radius*.94;
  const safe=p=>length(p)<bound;
  const opponents=frame.units.filter(u=>!u.masked&&u.alive&&u.id!==me.id&&safe(u));
  const combat=client.state==='Combat'||client.state==='SuddenDeath';
  const value=t=>distance(t,me)+t.hp/t.max*6+(t.hero?(combat?-7:7):0);
  const enemy=opponents.sort((a,b)=>value(a)-value(b))[0];
  const danger=enemy&&distance(enemy,me)<10;
  const healing=['Amaterasu','Athena','Anubis','Pachamama'].includes(me.name);
  const close=['Poseidon','Horus','Raijin','Viracocha','Ares','Susanoo','Supay'].includes(me.name);
  const carrying=world.carrying||world.lostRelic.mine;
  const loot=nearby(world.loot.filter(l=>!l.carried&&safe(l)),me);
  let goal,guard=false,acted=false;
  if(carrying)goal=nearby(world.sanctuaries.filter(safe),me);
  else if(world.relic.state==='Funded'){goal=center;guard=true;}
  else if(world.lostRelic.active&&safe(world.lostRelic))goal=world.lostRelic;
  else if(loot)goal=loot;
  else if(world.altarOpen){goal=nearby(world.altars.filter(safe),me);guard=!!goal;}
  goal??=nearby(world.caches.filter(c=>!c.taken&&safe(c)),me);
  goal??=opponents.find(o=>combat||!o.hero);
  goal??=search(client,me,step,bound);
  if(danger&&(combat||!enemy.hero)){
    const diff=delta(enemy,me),d=length(diff)||.1,spacing=close?1.45:Math.min(5.4,bound*.8);
    if(!carrying&&!guard){
      goal={x:enemy.x-diff.x*spacing/d,z:enemy.z-diff.z*spacing/d};
      if(me.hp/me.max<.22&&d<spacing+1)goal={x:me.x-diff.x,z:me.z-diff.z};
      if(!safe(goal)){
        const scale=bound*.86/length(goal);
        goal={x:goal.x*scale,z:goal.z*scale};
      }
    }
    if(me.slot<0){
      const ready=i=>you.unlocked[i]&&you.cooldowns[i]<=0;
      const self=healing&&me.hp<me.max*.66&&ready(1);
      const slot=self?1:[3,2,1,0].find(i=>ready(i)&&(i>0||d<(close?2.5:healing?7:8)));
      if(slot!=null){
        client.post({type:slot?'Ability':'Attack',slot,tick:step,assist:slot===0,
          x:self?me.x:enemy.x,z:self?me.z:enemy.z});
        acted=true;
      }
    }
  }
  if(!safe(me)||!safe(goal)){goal=center;guard=false;}
  if(progress(client,me,step,distance(me,goal)>.8,acted)){
    client.route=null;
    client.detour=escape(me,goal,bound,step);
  }
  const stats=client.travelStats;
  // A stalled pickup can be unavailable to this player. Move on instead of waiting forever.
  if(!guard&&step-client.motion.idle>=120)client.exploreUntil=step+120;
  if(client.exploreUntil>step&&!guard&&!acted&&!carrying&&safe(me))goal=search(client,me,step,bound);
  if(client.detour?.until>step&&safe(client.detour))goal=client.detour;
  const node=steering(client,me,goal,bound);
  if(client.route&&client.route!==client.lastRoute)stats.detours++;
  client.lastRoute=client.route;
  const dir=delta(node,me),mag=length(dir);
  const reach=node===goal ? .6 : .04;
  const scale=mag<=reach?0:Math.min(1,mag/.85)/mag;
  client.post({type:'Input',mx:dir.x*scale,mz:dir.z*scale,tick:step});
}

function escape(me,goal,bound,step){
  const heading=Math.atan2(goal.z-me.z,goal.x-me.x);
  for(const offset of [1.57,-1.57,2.35,-2.35,3.14]){
    const p={x:me.x+Math.cos(heading+offset)*2,z:me.z+Math.sin(heading+offset)*2,until:step+18};
    if(length(p)<bound&&clear(me,p))return p;
  }
  return null;
}
