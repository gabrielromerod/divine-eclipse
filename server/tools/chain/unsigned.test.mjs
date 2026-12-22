import test from 'node:test';
import assert from 'node:assert/strict';
import {createRequire} from 'node:module';
import {fileURLToPath} from 'node:url';
import {AccountLayout} from '@solana/spl-token';
const require=createRequire(import.meta.url);
const layout=createRequire(require.resolve('@solana/buffer-layout-utils'));
const codec=layout('bigint-buffer');
test('SPL uses the local unsigned adapter even on hosts with native builds enabled',()=>{
  assert.equal(layout.resolve('bigint-buffer'),fileURLToPath(new URL('./unsigned-bytes/index.cjs',import.meta.url)));
  const bytes=Buffer.alloc(AccountLayout.span);
  bytes.writeBigUInt64LE(2_000_000n,64);
  assert.equal(AccountLayout.decode(bytes).amount,2_000_000n);
});
test('unsigned layout widths, endianness, overflow and view offsets',()=>{
  for(const width of [8,16,24,32]){
    const max=(1n<<BigInt(8*width))-1n;
    for(const endian of ['LE','BE']){
      const encode=codec['toBuffer'+endian],decode=codec['toBigInt'+endian];
      for(const value of [0n,1n,50_000n,2_000_000n,max]){
        const ref=Buffer.from(value.toString(16).padStart(width*2,'0'),'hex');
        if(endian==='LE')ref.reverse();
        assert.deepEqual(encode(value,width),ref);
        assert.equal(decode(Buffer.concat([Buffer.from([1]),ref]).subarray(1)),value);
      }
      for(const bad of [-1n,max+1n,1,undefined])assert.throws(()=>encode(bad,width));
      assert.throws(()=>decode(Buffer.alloc(33)));
    }
  }
});
