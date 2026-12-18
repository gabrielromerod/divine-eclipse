import {addresses,check,program,delegation,validator,tag,hash,byte,u32,str,binary} from './layout.mjs';

function account(info,kind,size){
  const data=Buffer.from(info.data);
  check(data.length===size&&data.subarray(0,8).equals(tag(kind,'account')),'BAD_LAYOUT');
  return data;
}
const units=(data,offset)=>{
  const n=Number(data.readBigUInt64LE(offset));check(Number.isSafeInteger(n));return n;
};
const four=(data,offset)=>[0,1,2,3].map(i=>units(data,offset+i*8));

export function roomState(info,q){
  if(!info)return null;
  const {id,sim,players}=addresses(q);
  check(info.owner.equals(program));
  const b=account(info,'Room',308);
  check(b.subarray(8,40).equals(id)&&b[40]===+sim);
  players.forEach((p,i)=>check(b.subarray(41+i*32,73+i*32).equals(p.toBuffer())));
  check(b.subarray(201,233).equals(validator.toBuffer()));
  return {received:four(b,169),delegated:!!b[233],closed:!!b[234],cancelled:!!b[235],
    amounts:four(b,236),reserve:units(b,268),root:b.subarray(276).toString('hex')};
}
export function journalState(info,q){
  if(!info)return null;
  const {room,sim}=addresses(q);
  const returned=info.owner.equals(program);
  check(returned||info.owner.equals(delegation));
  const b=account(info,'Journal',114);
  check(b.subarray(8,40).equals(room.toBuffer())&&b[40]===+sim&&b.subarray(41,73).equals(validator.toBuffer()));
  check(b[113]<=1,'BAD_LAYOUT');
  return {owned:returned,sequence:b.readUInt32LE(73),root:b.subarray(77,109).toString('hex'),
    index:b.readUInt32LE(109),sealed:!!b[113],lamports:info.lamports};
}
export function roots(q,rows,previous='',start=0){
  const {id,sim}=addresses(q),seen=new Set();
  let digest=previous?binary(previous):hash('divine:journal:v1',id,byte(+sim));
  const values=[digest.toString('hex')];
  for(const row of rows){
    check(!seen.has(row.id));seen.add(row.id);
    digest=hash(digest,u32(start+values.length),str(row.id),binary(row.digest));
    values.push(digest.toString('hex'));
  }
  return values;
}
