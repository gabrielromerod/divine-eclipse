"""Make captioned, silent excerpts of the game at normal speed, with unmodified HUDs.
The delivered MP4s double as the source reels for the edit. Do not substitute mockups.
"""
from pathlib import Path
import subprocess, sys, io
from PIL import Image
P=Path(__file__).resolve().parents[1]
out=P/'site/media'
out.mkdir(exist_ok=True,parents=True)
capture=P/'output/playwright'
phone=P.parent/'art/evidence/online/phone/gateway/gateway.mp4'
# First and last timecodes refer to the uncut captures. Each edit is a continuous take.
sources=[
 ('draft',phone,.63,12.15,[
 (0,2.6,'[Android · Simulated] All four seats are ready.'),
 (2.6,9.1,'Amaterasu is selected in a roster of sixteen.'),
 (9.1,11.45,'The player switches to Ra.')]),
 ('rivals',capture/'simulatedchoices.webm',26.24,33.04,[
 (0,3.0,'[WebGL · Simulated] Amaterasu closes in on the sanctuary.'),
 (3.0,6.75,'She faces three bots. No one can fall in preparation.')]),
 ('alliance',capture/'alliance.webm',1.02,8.56,[
 (0,2.1,'[Guided demo] Zeus approaches Ra at the altar.'),
 (2.1,4.30,'Both enter the capture circle.'),
 (4.30,7.50,'Zeus receives his agreed share of 0.48 test USDC.')]),
 ('altar',capture/'altar.webm',1.12,20.25,[
 (0,3.2,'[Guided demo] Zeus enters the altar alone.'),
 (3.2,10.0,'He must keep control while Ra waits outside.'),
 (10,16.80,'The first tick takes fifteen seconds.'),
 (16.80,19.07,'The provisional balance rises by 0.05 test USDC.')]),
 ('relic',capture/'relic.webm',.94,6.60,[
 (0,2.84,'[Guided demo] Zeus collects the Lost Relic.'),
 (2.84,5.60,'At the sanctuary he secures 0.60 test USDC.')]),
 ('combat',capture/'hunt.webm',1.21,7.29,[
 (0,1.9,'[Guided demo] Zeus attacks Ra.'),
 (1.9,3.90,'A final bolt strikes across the sanctuary.'),
 (3.90,6.04,'Ra falls. Zeus earns 0.50 test USDC.')]),
 ('eclipse',capture/'final.webm',.92,19.72,[
 (0,3.85,'[Guided demo] Zeus stands under the final relic.'),
 (3.85,6.15,'A hit interrupts his capture.'),
 (6.15,12.55,'Zeus holds his position and starts again.'),
 (12.55,18.75,'He needs twenty uninterrupted seconds.')])]
def stamp(sec):
    return '00:00:%06.3f'%sec
for name,source,start,end,lines in sources:
    if '--draft-only' in sys.argv and name!='draft':continue
    if '--only' in sys.argv and name!=sys.argv[sys.argv.index('--only')+1]:continue
    f=out/(name+'.mp4')
    if not f.exists() or '--force' in sys.argv:
        if not source.exists():raise FileNotFoundError(f'Missing original game capture {source}')
        subprocess.run(['ffmpeg','-v','error','-y','-i',str(source),'-ss',str(start),'-t',str(end-start),
           '-an','-map_metadata','-1','-vf','fps=30,setsar=1','-c:v','libx264','-preset','medium','-threads','3',
           '-pix_fmt','yuv420p','-crf','16','-g','60','-movflags','+faststart',str(f)],check=True)
    f.with_suffix('.vtt').write_text('WEBVTT\n\n'+'\n\n'.join(f'{stamp(a)} --> {stamp(b)}\n{words}' for a,b,words in lines)+'\n')
    poster=subprocess.check_output(['ffmpeg','-loglevel','error','-y','-ss',str({'rivals':4.14,'draft':5.5,'relic':1.35,'combat':1.36,'alliance':4.54,'altar':6.28,'eclipse':2.4}[name]),'-i',str(f),
        '-frames:v','1','-f','image2pipe','-vcodec','png','-'])
    Image.open(io.BytesIO(poster)).save(f.with_suffix('.webp'),quality=92,method=5)
    print(name,f.stat().st_size,flush=True)
