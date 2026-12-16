"""Contact sheets from the final Cycles and in-engine captures. Run with Blender."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from studio import *

def identities():
    p=OUT/'Roster/Portraits.png'
    proof_grid([portrait(g) for g in ROSTER],4,p,2)
    a=read(p)[:,:,:3]
    luminance=np.rint(a @ np.array([.2126,.7152,.0722])).astype(np.uint8)
    png(OUT/'Presentation/Profiles.png',np.repeat(luminance[:,:,None],3,axis=2))
    mark('Roster · Portraits','Common framing check',p)

def checkpoints():
    for region in list(PALS)[:4]:
        names=[g for g in ROSTER if CHAMPS[g]==region]
        files=[]
        for name in names:
            f=releases(name)['BasicAttack']
            files.extend(OUT/name/'Motion'/'BasicAttack'/f'{i+1:03}.png'
                         for i in (0,f//2,f-2,f-1,f,f+1,f+2,basic_frames(name)-1))
            files.extend(OUT/name/'Motion'/'Run'/f'{i+1:03}.png'
                         for i in (0,2,4,7,9,11,13,16))
        proof_grid(files,8,OUT/f'Presentation/{region}Motion.png',1)

if __name__=='__main__':
    if 'motion' in sys.argv:checkpoints()
    else:identities()
