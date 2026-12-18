// Arena_MVP's static, capsule-cleared export. It contains no actors or match state.
import {readFileSync} from 'node:fs';
import {gunzipSync} from 'node:zlib';
import {createHash} from 'node:crypto';
import assert from 'node:assert/strict';

const asset=name=>readFileSync(new URL('../../data/'+name,import.meta.url));
const data=gunzipSync(asset('navigation.bin.gz'));
assert.equal(data.readUInt32LE(0),0x314e4544);
const scale=data.readInt32LE(4),w=data.readInt32LE(8),count=w*w,mid=w>>1;
assert.equal(w,641);assert.equal(scale,4);
assert.ok(data.subarray(12,44).equals(createHash('sha256').update(asset('layout.json')).digest()));
assert.equal(data.readInt32LE(44),2);
assert.equal(data.length,104+count*3);
const open=new Uint8Array(count),height=new Int16Array(count);
for(let i=0;i<count;i++){
  // Treat each collapsible pass as blocked. A detour is safe in either event state.
  open[i]=(data[104+i*3]&5)===1;
  height[i]=data.readInt16LE(105+i*3);
}

const index=(x,z)=>x>=0&&x<w&&z>=0&&z<w?z*w+x:-1;
const at=p=>index(Math.round(p.x*scale)+mid,Math.round(p.z*scale)+mid);
const point=i=>({x:(i%w-mid)/scale,z:(Math.floor(i/w)-mid)/scale});
function step(a,b){
  if(!open[b]||Math.abs(height[b]-height[a])>620)return false;
  const dx=b%w-a%w;
  return Math.abs(dx)<=1&&(!dx||Math.abs(b-a)===1||(open[a+dx]&&open[b-dx]));
}
export function clear(a,b){
  let i=at(a);
  const j=at(b);
  if(i<0||!open[j])return false;
  const ax=a.x*scale+mid,az=a.z*scale+mid,sx=Math.sign(j%w-i%w),sz=Math.sign(Math.floor(j/w)-Math.floor(i/w));
  const dx=(b.x-a.x)*scale,dz=(b.z-a.z)*scale;
  while(i!==j){
    const x=i%w,z=Math.floor(i/w);
    const xStep=x===j%w?Infinity:(x+.5*sx-ax)/dx;
    const zStep=z===Math.floor(j/w)?Infinity:(z+.5*sz-az)/dz;
    const next=i+(xStep<=zStep+1e-7?sx:0)+(zStep<=xStep+1e-7?sz*w:0);
    if(next===i||!step(i,next))return false;
    i=next;
  }
  return true;
}

// A single scratch queue, reused synchronously across all four players.
const queue=new Int32Array(count),parent=new Int32Array(count),seen=new Uint32Array(count);
const offsets=[1,-1,w,-w,w+1,w-1,-w+1,-w-1];
let generation=0;
export function route(a,b,bound=Infinity){
  if(clear(a,b))return [b];
  const source=at(a),target=at(b);
  if(source<0||target<0)return [];
  generation++;
  let head=0,tail=1,best=source,score=Infinity;
  queue[0]=source;seen[source]=generation;
  const tx=target%w,tz=Math.floor(target/w),limit=Math.max(bound,Math.hypot(a.x,a.z))*scale+.5;
  while(head<tail){
    const i=queue[head++];
    const gap=(i%w-tx)**2+(Math.floor(i/w)-tz)**2;
    if(gap<score){score=gap;best=i;}
    if(!gap||(!open[target]&&gap<=1))break;
    for(const d of offsets){
      const j=i+d;
      if(seen[j]===generation||!step(i,j))continue;
      if((j%w-mid)**2+(Math.floor(j/w)-mid)**2>limit*limit)continue;
      parent[j]=i;seen[j]=generation;queue[tail++]=j;
    }
  }
  const path=[];
  for(let i=best;i!==source;i=parent[i])path.push(point(i));
  return path.reverse();
}

export function steering(client,me,goal,bound){
  if(clear(me,goal)){client.route=null;return goal;}
  const cached=client.route;
  if(!cached||Math.hypot(cached.goal.x-goal.x,cached.goal.z-goal.z)>.8||cached.bound>bound+.25)
    client.route={goal,bound,path:route(me,goal,bound)};
  const path=client.route.path;
  for(let i=path.length-1;i>=0;i--){
    if(!clear(me,path[i]))continue;
    const node=path[i];
    path.splice(0,i);
    if(!i&&path.length===1&&Math.hypot(node.x-me.x,node.z-me.z)<.25)return me;
    return node;
  }
  if(path.length)client.route=null;
  return me;
}
