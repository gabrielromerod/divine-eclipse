"""Produce a private paired-take reel with trimming for listening tests."""
import numpy as np, soundfile as sf
from pathlib import Path
import sys
P=Path(__file__).resolve().parents[1]
A=P/'.work'/'audio'
def select(samples,rate):
    block=rate//100
    energy=np.sqrt(np.mean(samples[:int(len(samples)/block)*block].reshape(-1,block)**2,1)+1e-12)
    active=np.where(energy>=max(energy.max()*.012,.00045))[0]
    lo=max(0,(active[0]-4)*block)
    hi=min(len(samples),(active[-1]+11)*block)
    return samples[lo:hi]
if __name__=='__main__':
    parts=[]; labels=[]
    for i in range(int(sys.argv[1]),int(sys.argv[2])+1):
        for suffix in ('fg' if i in (31,32) else 'de' if i in (13,22,36) else 'ab'):
            name=f'{i:02}{suffix}'
            if not (A/(name+'.wav')).exists():continue
            wave,sr=sf.read(A/(name+'.wav'))
            c=select(wave,sr)
            ratio=.80/max(abs(c))
            parts.extend([c*ratio,np.zeros(sr//5)])
            labels.append(name+' '+str(round(len(c)/sr,2)))
        parts.append(np.zeros(9000))
    print(' / '.join(labels))
    sf.write(A/('duet'+sys.argv[1]+'.wav'),np.concatenate(parts),sr)
