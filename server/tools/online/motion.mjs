// Measure progress over public player snapshots, including repeated movement against a wall.
// Count a pause in travel when the player intends to move; guarding an objective is deliberate.
const distance=(a,b)=>Math.hypot(a.x-b.x,a.z-b.z);
export function progress(client,me,step,travel,acted){
  const previous=client.motion;
  const stats=client.travelStats??={stuckRecoveries:0,detours:0,maxNoProgressSeconds:0,maxInactiveSeconds:0};
  if(!previous||step-previous.step>10||step<previous.step){
    client.motion={step,at:me,since:step,idle:step,go:travel};
    return false;
  }
  const moved=distance(previous.at,me)>.6;
  if(moved||acted)previous.idle=step;
  stats.maxInactiveSeconds=Math.max(stats.maxInactiveSeconds,Math.round((step-previous.idle)/3)/10);
  previous.step=step;
  if(moved||!travel||!previous.go){
    previous.at=me;
    previous.since=step;
  }
  previous.go=travel;
  const seconds=(step-previous.since)/30;
  stats.maxNoProgressSeconds=Math.max(stats.maxNoProgressSeconds,Math.round(seconds*10)/10);
  if(seconds<2.5)return false;
  previous.since=step;
  stats.stuckRecoveries++;
  return true;
}

export function search(client,me,step,radius){
  const turn=Math.PI*.5;
  const range=Math.min(26,radius*.72);
  const sweep=i=>({x:Math.cos(i*turn+.34)*range,z:Math.sin(i*turn+.34)*range});
  if(!client.patrol)client.patrol={leg:client.me??0,began:step};
  const p=client.patrol;
  if(distance(me,sweep(p.leg))<1.1||step-p.began>420){
    p.leg++;
    p.began=step;
    client.route=null;
  }
  return sweep(p.leg);
}
