// Compatibility layer for the unsigned integer fields used by SPL buffer layouts.
// Only standard JS operations. Reject overflows instead of truncating token amounts.
const { Buffer } = require('node:buffer');
function decode(bytes, le) {
  if (!(bytes instanceof Uint8Array) || bytes.length > 32)
    throw new RangeError('Expected at most 256 bits');
  let value=0n;
  for(let i=0;i<bytes.length;i++)
    value=value*256n+BigInt(bytes[le?bytes.length-1-i:i]);
  return value;
}
function encode(value,width,le){
  if(typeof value!=='bigint'||value<0n||!Number.isInteger(width)||width<0||width>32)
    throw new RangeError('Invalid unsigned integer or field width');
  const out=Buffer.alloc(width);
  for(let i=0;i<width;i++){
    out[le?i:width-1-i]=Number(value&255n);
    value >>= 8n;
  }
  if(value)throw new RangeError('Integer exceeds field width');
  return out;
}
exports.toBigIntLE = bytes => decode(bytes,true);
exports.toBigIntBE = bytes => decode(bytes,false);
exports.toBufferLE = (value,width) => encode(value,width,true);
exports.toBufferBE = (value,width) => encode(value,width,false);
