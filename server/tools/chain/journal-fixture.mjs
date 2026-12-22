import {readFileSync} from 'node:fs';
import {FixtureVM} from './fixture-vm.mjs';
import {MAGIC_PROGRAM_ID} from '@magicblock-labs/ephemeral-rollups-sdk';
import {SystemProgram,Keypair} from '@solana/web3.js';
import {TOKEN_PROGRAM_ID,MintLayout,AccountLayout} from '@solana/spl-token';
import {program,treasury,mint,hash,ata} from './layout.mjs';
import {checkBinary} from './program-identity.mjs';
import {replay} from './audit-book.mjs';

export const sbf=readFileSync(new URL('../../secrets/sbf/divine_ledger.so',import.meta.url));
export const sha256=hash(sbf).toString('hex');
checkBinary(sbf);
export const fake=[1,2,3,4].map(i=>Keypair.fromSeed(hash('local-sbf-only-'+i)).publicKey);
const directory=new URL('../../../tests/fixtures/online/',import.meta.url);
export function read(id,mode){
  const path=id.startsWith('A')?'automated/'+id+'.json':'phone/'+id+'/audit.json';
  const a=JSON.parse(readFileSync(new URL(path,directory)));
  const data=a.exitJournal??{room:{id:a.id,state:'Settled',players:a.entryValues.map(s=>({...s,paid:true}))},
    ledger:a.ledger,balances:Object.fromEntries(a.allAccounts),receipt:a.result};
  let text=JSON.stringify(data);
  if(mode==='solana'){
    const pairs=data.room.players.map(({wallet},i)=>[wallet,fake[i].toString()]);
    for(const [alias,address] of pairs.sort(([a],[b])=>b.length-a.length))text=text.replaceAll(alias,address);
  }
  const copy=JSON.parse(text);
  copy.mode=copy.room.mode=copy.receipt.mode=mode;
  copy.modeKey=hash('fixture-',id,mode).toString('hex');
  return replay(copy);
}

export function fixture(placeholder=true,players=fake){
  const vm=new FixtureVM();
  vm.addProgram(program,sbf);
  // Only satisfies the executable account constraint for write_events, which does not invoke the ER.
  if(placeholder)vm.addProgram(MAGIC_PROGRAM_ID,sbf);
  function put(p,data,owner=TOKEN_PROGRAM_ID,lamports=10_000_000){
    vm.setAccount(p,{owner,data,lamports,executable:false});
  }
  const m=Buffer.alloc(MintLayout.span);m[44]=6;m[45]=1;put(mint,m);
  for(const w of [treasury,...players]){
    put(w,Buffer.alloc(0),SystemProgram.programId,1_000_000_000);
    const data=Buffer.alloc(AccountLayout.span);
    mint.toBuffer().copy(data);w.toBuffer().copy(data,32);data[108]=1;
    data.writeBigUInt64LE(w===treasury?0n:20_000_000n,64);put(ata(w),data);
  }
  return vm;
}
