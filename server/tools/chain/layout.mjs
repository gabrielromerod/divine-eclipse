// Byte layout shared with programs/divine-ledger. All amounts are integral base units.
import {createHash} from 'node:crypto';
import {PublicKey, SystemProgram, TransactionInstruction} from '@solana/web3.js';
import {getAssociatedTokenAddressSync, TOKEN_PROGRAM_ID} from '@solana/spl-token';
import * as er from '@magicblock-labs/ephemeral-rollups-sdk';

export const program=new PublicKey('A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9');
export const treasury=new PublicKey('C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9');
export const mint=new PublicKey('4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU');
export const validator=new PublicKey('MUS3hc9TCw4cGC12vHNoYcCGzJG1txjgQLZWVoeNHNd');
export const genesis='EtWTRABZaYq6iMfeYKouRu166VU2xqa1wcaWoxPkrZBG';
export const baseUrl='https://api.devnet.solana.com';
export const erUrl='https://devnet-us.magicblock.app';
export const delegation=er.DELEGATION_PROGRAM_ID;
export const ata=key=>getAssociatedTokenAddressSync(mint,key);
export const hash=(...bytes)=>bytes.reduce((h,b)=>h.update(b),createHash('sha256')).digest();
export const tag=(name,ns='global')=>hash(ns+':'+name).subarray(0,8);
export function check(x,reason='PROOF_MISMATCH') { if(!x)throw new Error(reason); }
export const u32=n=>{const b=Buffer.alloc(4);b.writeUInt32LE(n);return b;};
export const u64=n=>{check(Number.isSafeInteger(n)&&n>=0);const b=Buffer.alloc(8);b.writeBigUInt64LE(BigInt(n));return b;};
export const byte=n=>{check(Number.isInteger(n)&&n>=0&&n<256);return Buffer.from([n]);};
export const binary=s=>{check(/^[0-9a-f]{64}$/.test(s));return Buffer.from(s,'hex');};
export const str=s=>{const b=Buffer.from(s,'utf8');check(b.length>0&&b.length<=180);return Buffer.concat([u32(b.length),b]);};
const pda=(s,b)=>PublicKey.findProgramAddressSync([Buffer.from(s),b],program)[0];

export function addresses(q) {
  check(q.mode==='solana'||q.mode==='simulated');
  const id=binary(q.id),sim=q.mode==='simulated';
  const room=pda('match',id),log=pda('ledger',room.toBuffer());
  check(q.players.length===4&&new Set(q.players).size===4);
  const players=q.players.map(w=>sim?new PublicKey(hash(id,w)):new PublicKey(w));
  return {id,room,log,sim,players};
}

export const key=(pubkey,isWritable=false,isSigner=false)=>({pubkey,isWritable,isSigner});
export const writable=p=>key(p,true);
export const authority=key(treasury,false,true);
export const instruction=(name,keys,...args)=>new TransactionInstruction({
  programId:program,keys,data:Buffer.concat([tag(name),...args])});

export function open(q){
  const {id,room,log,players,sim}=addresses(q);
  return instruction('open_room',[key(treasury,true,true),writable(room),writable(log),key(SystemProgram.programId)],
    id,byte(+sim),...players.map(p=>p.toBuffer()),validator.toBuffer());
}
export function deposit(q){
  const {sim,players,room}=addresses(q),p=players[q.seat];
  check(!sim&&p&&q.amount>=2_000_000&&q.amount<=17_000_000&&q.amount%1_000_000===0);
  return instruction('deposit',[key(p,false,true),authority,writable(room),key(mint),
    writable(ata(p)),writable(ata(treasury)),key(TOKEN_PROGRAM_ID)],byte(q.seat),u64(q.amount),u64(q.until));
}
export function delegate(q){
  const {room,log}=addresses(q);
  return instruction('delegate_room',[key(treasury,true,true),writable(room),
    writable(er.delegateBufferPdaFromDelegatedAccountAndOwnerProgram(log,program)),
    writable(er.delegationRecordPdaFromDelegatedAccount(log)),
    writable(er.delegationMetadataPdaFromDelegatedAccount(log)),writable(log),
    key(program),key(delegation),key(SystemProgram.programId)]);
}
export function write(q){
  const {log}=addresses(q);
  check(q.rows.length>0&&q.rows.length<=4);
  return instruction('write_events',[authority,writable(log),key(er.MAGIC_PROGRAM_ID)],
    u32(q.sequence),binary(q.root),u32(q.rows.length),...q.rows.flatMap(r=>[str(r.id),binary(r.digest)]));
}
export function commit(q){
  const {log}=addresses(q);
  return instruction('checkpoint',[authority,writable(log),writable(er.magicFeeVaultPdaFromValidator(validator)),
    key(er.MAGIC_PROGRAM_ID),writable(er.MAGIC_CONTEXT_ID)],u32(q.sequence),binary(q.root),u32(q.index),byte(+q.finish));
}
export function settle(q){
  const {room,log,sim,players}=addresses(q),args=[u32(q.sequence),binary(q.root)];
  const keys=[key(treasury,true,true),writable(room),writable(log)];
  if(sim)return instruction('attest_simulation',keys,...args,byte(+q.cancelled));
  check(q.amounts.length===4);
  return instruction('settle',[...keys,key(mint),writable(ata(treasury)),key(TOKEN_PROGRAM_ID),
    ...players.map(p=>writable(ata(p)))],...args,...q.amounts.map(u64),u64(q.reserve),byte(+q.cancelled));
}
