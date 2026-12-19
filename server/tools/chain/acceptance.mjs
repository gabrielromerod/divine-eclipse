// One allocation for lab launches, ticket funding and independent receipt checks.
// A08 is an extra local regression, retained under its original ID.
import {check} from './layout.mjs';

const groups=[
  ['local','simulated',['A01','A02','A03','A04','A05','A06','A07']],
  ['players','solana',['A09','A10','A11','A12']],
  ['bots','solana',['A13','A14','A15']],
  ['phone','solana',['D01','D02','D06']],
  ['phone','simulated',['D03','D04','D05']]
];
const rows=groups.flatMap(([type,mode,ids])=>ids.map((id,index)=>Object.freeze({
  id,type,mode,anchored:type!=='local',web:id==='D02'||id==='D03',
  level:type==='bots'?['easy','normal','hard'][index]:null
})));
const table=new Map(rows.map(row=>[row.id,row]));
export const slots=Object.freeze(rows);

export function slot(id){
  check(table.has(id),'BAD_SLOT_ID');
  return table.get(id);
}

export function labType(id,level){
  const row=slot(id);
  check(['players','bots'].includes(row.type)&&['easy','normal','hard'].includes(level));
  check(!row.level||row.level===level,'WRONG_DIFFICULTY');
  return row.type;
}
