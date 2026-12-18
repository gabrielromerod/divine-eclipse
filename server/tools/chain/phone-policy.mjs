// Read-only handset admission. No RPC, signing or device calls.
import {lstatSync, realpathSync} from 'node:fs';
import {join,resolve} from 'node:path';
import {fileURLToPath} from 'node:url';
import {slot} from './acceptance.mjs';
import {check,program,treasury,mint} from './layout.mjs';
import {account,privateDir,read} from './ops-io.mjs';

export function validatePhone(marker,address){
  check(marker.devnet===true&&marker.freshInstall===true&&marker.address===address,'PHONE_IDENTITY');
}

export function readyPhone(address){
  const folder=resolve(privateDir),file=join(folder,'android-ready.json');
  const parent=lstatSync(folder),marker=lstatSync(file);
  check(parent.isDirectory()&&!(parent.mode&0o077)&&marker.isFile()&&
    !(marker.mode&0o077)&&marker.size<=1024&&realpathSync(file)===file,'PRIVATE_MARKER');
  const ready=read(file);
  const key=String(account('android').publicKey);
  validatePhone(ready,key);
  if(address!==undefined)check(address===key,'PHONE_IDENTITY');
}

export function policy(id){
  const row=slot(id);
  check(row.type==='phone'&&row.anchored);
  return {mode:row.mode,program:String(program),treasury:String(treasury),mint:String(mint)};
}

if(process.argv[1]&&resolve(process.argv[1])===fileURLToPath(import.meta.url)){
  try{
    check(process.argv.length===3);
    const rule=policy(process.argv[2]);
    if(rule.mode==='solana')readyPhone();
    console.log(JSON.stringify(rule));
  }catch{
    console.error('Phone admission unavailable. Check the scenario and isolated Devnet readiness.');
    process.exitCode=1;
  }
}
