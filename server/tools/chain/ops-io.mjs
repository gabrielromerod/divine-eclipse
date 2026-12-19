// Server-only test operations. No RPC target overrides or free-form signing commands.
import {readFileSync,writeFileSync,lstatSync,statSync,fstatSync,existsSync,mkdirSync} from 'node:fs';
import {fileURLToPath} from 'node:url';
import {join} from 'node:path';
import {Keypair} from '@solana/web3.js';
import {check} from './layout.mjs';

export const privateDir=fileURLToPath(new URL('../../secrets/',import.meta.url));
export const read=p=>JSON.parse(readFileSync(p,'utf8'));
export function save(p,object){
  writeFileSync(p,JSON.stringify(object,null,2)+'\n',{mode:0o600,flag:'wx',flush:true});
}
export function directory(name,create=false){
  check(/^[a-z0-9-]{4,75}$/.test(name));
  const dir=join(privateDir,name);
  if(create&&!existsSync(dir))mkdirSync(dir,{mode:0o700});
  const meta=lstatSync(dir);
  check(meta.isDirectory()&&!(meta.mode&0o077),'PRIVATE_DIR');
  return dir;
}

export function lease(){
  const lock=statSync(join(privateDir,'sender.lock'));
  const descriptor=fstatSync(Number(process.env.DE_LEASE));
  check(descriptor.ino===lock.ino&&descriptor.dev===lock.dev&&descriptor.isFile(),'SENDER_BUSY');
  check(lstatSync(privateDir).isDirectory()&&!(statSync(privateDir).mode&0o077),'PRIVATE_DIR');
  process.umask(0o077);
}

export function account(name,generate=false){
  check(/^(treasury|program|buffer|bot[1-4]|headless[1-4]|android|browser)$/.test(name));
  const p=join(privateDir,name+'.key.json');
  if(generate&&!existsSync(p)){
    check(name==='buffer');
    save(p,Array.from(Keypair.generate().secretKey));
  }
  check(lstatSync(p).isFile()&&!(statSync(p).mode&0o077),'PRIVATE_KEY_PERMISSIONS');
  const data=read(p);
  check(data.length===64&&data.every(n=>Number.isInteger(n)&&n>=0&&n<=255));
  return Keypair.fromSecretKey(Uint8Array.from(data));
}

export function summary(op,tx){
  return {id:op.id,purpose:op.purpose,signature:tx.signature,
    link:'https://explorer.solana.com/tx/'+tx.signature+'?cluster=devnet'};
}

export function stop(e){
  const code=typeof e.message==='string'&&/^[A-Z_]{2,48}$/.test(e.message)?e.message:'REVIEW_LAST_RECEIPT';
  console.error(code+'. No further transactions. Check the recorded signature and account state before retrying.');
  process.exitCode=1;
}
