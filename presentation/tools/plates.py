"""Run one Cycles host per small group of frames and resume without repeating complete takes.

From presentation/ run .work/env/bin/python tools/plates.py [--cpu]. A single Metal renderer
and one offline editor may coexist. Do not run two copies on the same destination.
"""
import argparse,sys,subprocess,time,os,shutil
from pathlib import Path
from film_cut import ROSTER, P,TMP, SPECIAL, check_plate, cv
def needed(shot,frame):
    try:
        check_plate(shot,frame)
    except (FileNotFoundError, AssertionError, OSError, ValueError):
        return True
    return False
def review(shot,frame):
    check_plate(shot,frame)
    path=TMP/'film'/shot/f'{frame:03}.png'
    img=cv.imread(str(path),cv.IMREAD_UNCHANGED)
    assert img is not None and img.shape==(1350,2400,4)
    a=img[:,:,3]
    assert a.max()==255 and a.min()==0 and (a>0).sum()>65000
def shoot(names,size,exe,cpu,verify):
    root=TMP/'batches';root.mkdir(exist_ok=True,parents=True)
    for shot in names:
        frames=[f for f in range(105) if needed(shot,f)]
        if verify:
            assert not frames,(shot,frames)
            for f in range(105):review(shot,f)
            print('VALID',shot,'105 RGBA frames',flush=True)
            continue
        for i in range(0,len(frames),size):
            if (TMP/'hold-plates').exists():
                print('At the requested interruption point. Resume with the same command.',flush=True);return
            selection=frames[i:i+size]
            if shutil.disk_usage(root).free<7*1024**3:raise OSError('Insufficient scratch space')
            mode='CPU' if cpu else 'GPU'
            log=root/f'{shot}-{selection[0]:03}-{mode}.log'
            before=time.monotonic()
            print('START',shot,mode,selection[0],selection[-1],flush=True)
            cmd=[str(exe),'--background','--factory-startup','--disable-autoexec','--threads','4',
                 '--python-exit-code','1','--python','tools/shoot.py','--','--bounds',
                 '--threads','4','--shots',shot,'--frames',','.join(map(str,selection)),
                 '--cpu' if cpu else '--metal-denoise']
            with open(log,'wb') as out:
                proc=subprocess.run(cmd,stdout=out,stderr=subprocess.STDOUT,cwd=P)
            if proc.returncode:raise RuntimeError(f'Batch failed. See {log.name}')
            for f in selection:review(shot,f)
            print('READY',shot,selection[-1],round((time.monotonic()-before)/len(selection),3),'sec/frame',flush=True)
if __name__=='__main__':
    arg=argparse.ArgumentParser()
    arg.add_argument('--exe',default=os.environ.get('BLENDER',shutil.which('blender') or '/Applications/Blender.app/Contents/MacOS/Blender'))
    arg.add_argument('--size',type=int,default=21)
    arg.add_argument('--shots',nargs='+',choices=ROSTER+list(SPECIAL))
    arg.add_argument('--cpu',action='store_true')
    arg.add_argument('--verify',action='store_true')
    a=arg.parse_args()
    shoot(a.shots or ['Oath','Price']+ROSTER+['Blade','Weight'],a.size,a.exe,a.cpu,a.verify)
