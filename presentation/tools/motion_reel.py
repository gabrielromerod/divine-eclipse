"""In-place footage at authored speed. The repeated endpoint is excluded from every loop."""
from review_motion import *
from fractions import Fraction
import io, os

REEL=M/'reel'
REEL.mkdir(exist_ok=True)
SIDES=[(-52,'Right side'),(53,'Left side')]
CAP={'Run':'Full stride','Walk':'Walking pace'}
def precompute(god,clip,wide=False):
    n=GAITS[clip]
    end=[]
    for i in range(n):
        row=ground(905,740 if wide else 730).copy()
        positions=[]
        for v,(angle,side) in enumerate(SIDES):
            source,pt=pair(god,angle=angle,idx=i,clip=clip,src='sheet')
            # Upper and lower views are film crops of the same instant.
            im=source.crop((45,0,547,592))
            place(row,im,(v*452,-18,452,532))
            positions.append((source,pt))
        bar(row,40,501,865,501)
        for j,joint in enumerate(['GripR','GripL']):
            im,pt=positions[j]
            x,y=pt[joint]
            center=(x-14 if j==0 else x+14,y-4)
            cut=inset(im,center,230,124)
            row.paste(ground(406,213,1.25),(j*438+30,507))
            place(row,cut,(j*438+30,507,406,213))
            mark(row,(j*438+50,688),'R' if j==0 else 'L',20,TONE,600)
        end.append(row)
    return end

def body(g):
    x=CAST.index(g)
    plate=Image.new('RGB',(1920,1080),BLACK)
    mark(plate,(42,76),g,78,TONE,500,True)
    mark(plate,(1875,58),f'{x+1:02}   /   16',28,GOLD,600,anchor='rm',spacing=3)
    mark(plate,(1875,102),'DIVINE ECLIPSE',20,FINE,500,True,anchor='rm',spacing=3)
    bar(plate,40,145,1880,145)
    bar(plate,960,167,960,963)
    tests=list(csv.DictReader((OUT/'checks/unity.csv').read_text().splitlines()))
    for y,key in enumerate(GAITS):
        pos=40+935*y
        mark(plate,(pos,192),key.upper(),32,GOLD,600,spacing=4)
        mark(plate,(pos+902,192),f'{GAITS[key]} frames   /   {GAITS[key]/30:.2f} s',27,FINE,400,anchor='rm')
        samples=[r for r in tests if r['god']==g and r['clip']==key]
        l=min(float(r['minElbowDeg']) for r in samples)
        h=max(float(r['maxElbowDeg']) for r in samples)
        mark(plate,(pos,1016),f'Elbow bend   {l:.1f}° – {h:.1f}°',30,TONE,500)
        mark(plate,(pos+902,1016),'Palm inward',29,SAND,400,anchor='rm')
    return plate

def reel(g):
    file=REEL/(g+'.mp4')
    sources=list((M/'sheet'/g/'after').rglob('*.png'))
    if len(sources)!=104:raise RuntimeError(f'Incomplete {g}')
    if file.exists() and all(t.stat().st_mtime<file.stat().st_mtime for t in sources+[Path(__file__)]):return file
    base=body(g)
    strip=[precompute(g,c) for c in GAITS]
    screen=base.copy()
    with subprocess.Popen(['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','1920x1080','-r','30','-i','-',
                 '-an','-c:v','libx264','-threads','3','-crf','16','-preset','fast','-g','48','-pix_fmt','yuv420p',
                 '-movflags','+faststart',str(file.with_suffix('.part.mp4'))],stdin=subprocess.PIPE) as worker:
        for i in range(144):
            for k,st in enumerate(strip):
                screen.paste(st[i%len(st)],(40+935*k,228))
            if i in (6,16,30):screen.resize((960,540),Image.Resampling.LANCZOS).save(REEL/f'{g}-{i}.jpg',quality=93)
            worker.stdin.write(screen.tobytes())
        worker.stdin.close()
        if worker.wait()!=0:raise RuntimeError(g)
    file.with_suffix('.part.mp4').replace(file)
    print('Finished',g,flush=True)
    return file
def finish():
    playlist=REEL/'files.txt'
    playlist.write_text(''.join("file '"+g+".mp4'\n" for g in CAST))
    meta=REEL/'chapters.txt'
    meta.write_text(';FFMETADATA1\ntitle=Divine Eclipse | Running and walking\n'+''.join(
        f'[CHAPTER]\nTIMEBASE=1/30\nSTART={i*144}\nEND={(i+1)*144}\ntitle={g}\n' for i,g in enumerate(CAST)))
    def time(i):
        mm,ss=divmod(i*4800,60000)
        return f'00:{mm:02d}:{ss//1000:02d}.{ss%1000:03d}'
    (OUT/'motion-review.vtt').write_text('WEBVTT\n\n'+'\n\n'.join(
        f'{time(i)} --> {time(i+1)}\n{g} runs on the left and walks on the right. The lower views follow both hands.' for i,g in enumerate(CAST))+'\n')
    out=OUT/'motion-review.mp4'
    # Leave headroom below the 100 MiB remote file limit, with a single constant time base.
    encoder=['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',str(playlist),'-f','ffmetadata','-i',str(meta),
             '-map','0:v:0','-map_chapters','1','-map_metadata','1','-codec:v','libx264','-pix_fmt','yuv420p',
             '-vf','setpts=N/(30*TB)','-r','30','-an','-threads','4','-preset','medium','-b:v','8700k',
             '-g','48','-passlogfile',str(REEL/'review-pass')]
    subprocess.run(encoder+['-pass','1','-f','null','-'],check=True)
    subprocess.run(encoder+['-pass','2','-movflags','+faststart',str(out)],check=True)
    assert out.stat().st_size < 100*1024*1024
    shot=json.loads(subprocess.check_output(['ffprobe','-v','error','-select_streams','v','-show_chapters','-show_streams','-of','json',str(out)]))
    assert len(shot['chapters'])==16 and int(shot['streams'][0]['nb_frames'])==2304
    subprocess.run(['ffmpeg','-threads','3','-v','error','-xerror','-i',str(out),'-f','null','-'],check=True)
if __name__=='__main__':
    names=[g for g in CAST if g in sys.argv] or CAST
    for g in names:
        if '--partial' in sys.argv and len(list((M/'sheet'/g/'after').rglob('*.json')))<104:continue
        reel(g)
    if '--partial' not in sys.argv and len(names)==16:finish()
