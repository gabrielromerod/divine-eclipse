"""Check packaged plaintext for common private-key encodings. Never output matching data."""
import argparse,hashlib,pathlib as p,re,zipfile,subprocess
suspicious=re.compile(rb'''(?i)(?:(?:secretkey|privatekey|keypair|mnemonic|seedphrase|private_key|secret_key|seed_phrase|recoveryphrase)["'\s]*[:=]\s*(?:["'][a-zA-Z0-9+/=]{42,}|["'](?:[A-Za-z]+\s+){11,}|[[]{1}\s*\d{1,3}\s*,)|-----BEGIN (?:RSA |EC )?PRIVATE KEY-----|\[\s*(?:\d{1,3}\s*,\s*){63}\d{1,3}\s*\])'''.replace(b'[[]{1}',b'\\['))
def audit(b,path):
 if suspicious.search(b):
  print("candidate",path)
  return 1
 return 0

def scan(stream,path):
    tail=b''
    while block:=stream.read(1<<20):
        if audit(tail+block,path):
            return 1
        tail=block[-1024:]
    return 0

def verify(target):
    hits=count=0
    if target.is_file() and zipfile.is_zipfile(target):
        print(target.name, target.stat().st_size, 'bytes')
        with target.open('rb') as f:
            h=hashlib.sha256()
            while chunk:=f.read(1<<20):h.update(chunk)
            print('SHA256',h.hexdigest())
        with zipfile.ZipFile(target) as archive:
            for info in archive.infolist():
                if info.is_dir():continue
                with archive.open(info) as data:
                    hits+=scan(data,info.filename)
                    count+=1
    elif target.is_dir():
        for file in target.rglob('*'):
            if file.is_file() and not file.is_symlink():
                label=str(file.relative_to(target))
                if file.suffix=='.br':
                    reader="process.stdin.pipe(require('node:zlib').createBrotliDecompress()).pipe(process.stdout)"
                    with file.open("rb") as raw, subprocess.Popen(["node","-e",reader], stdin=raw,
                            stdout=subprocess.PIPE,stderr=subprocess.DEVNULL) as proc:
                        found=scan(proc.stdout,label)
                        if found:
                            hits+=found
                            proc.stdout.close()
                        elif proc.wait()!=0:
                            raise RuntimeError("Decompression failed for "+label)
                else:
                    with file.open('rb') as data:
                        hits+=scan(data,label)
                count+=1
    print('Inspected',count,'entries. Plaintext key candidates:',hits)
    return 1 if hits or not count else 0

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('path',type=p.Path)
    raise SystemExit(verify(parser.parse_args().path))
