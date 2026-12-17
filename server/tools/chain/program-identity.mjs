// Loader v3 stores a Program pointer and a separate upgradeable ProgramData account.
import {PublicKey} from '@solana/web3.js';
import {program,treasury,hash,check} from './layout.mjs';

export const loader=new PublicKey('BPFLoaderUpgradeab1e11111111111111111111111');
export const programData=PublicKey.findProgramAddressSync([program.toBuffer()],loader)[0];
export const binaryLength=410880;
export const binaryHash='7daf7710546e9eb50f06cf1cef89c47f5a679fe805a0bb5ac8e0dd52a6c31147';

export function checkBinary(bytes){
  check(bytes.length>=binaryLength && !bytes.subarray(binaryLength).some(Boolean) &&
      hash(bytes.subarray(0,binaryLength)).toString('hex')===binaryHash,'PROGRAM_MISMATCH');
}

export function checkProgram([executable,storage]){
  check(executable && storage,'PROGRAM_UNAVAILABLE');
  const valid=executable.executable && executable.owner.equals(loader) &&
    executable.data.length===36 && executable.data.readUInt32LE(0)===2 &&
    executable.data.subarray(4).equals(programData.toBuffer()) &&
    !storage.executable && storage.owner.equals(loader) &&
    storage.data.length>=45 && storage.data.readUInt32LE(0)===3 &&
    storage.data[12]===1 && storage.data.subarray(13,45).equals(treasury.toBuffer());
  check(valid,'PROGRAM_MISMATCH');
  checkBinary(storage.data.subarray(45));
}
