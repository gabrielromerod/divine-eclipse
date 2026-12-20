"""Render, verify and assemble the two masters of The pact. Run from presentation/.

One RGB lossless intermediate per scene. Never reads partial plates or private test shots.
A new source, subtitle, camera or layout invalidates its shot automatically.
"""
from film_cut import *
import hashlib,os,shutil,inspect
EPS=TMP/'editorial'
EPS.mkdir(exist_ok=True)
CUTS=['the-pact','the-pact-social']
OUT=[P/'site/media/the-pact.mp4',P/'video/the-pact-social.mp4']
def digest(path):
    with open(path,'rb') as f:
        return hashlib.file_digest(f,'sha256').hexdigest()
def chapter(shot,key):
    return EPS/key/(shot.key+'.mkv')
def receipt(shot):return EPS/(shot.key+'.json')
def reference(shot,full=False):
    files=['inscriptions','sky']
    if keys(shot):files+=['posters','portrait','powers','water']
    uses={n:digest(P/f'tools/{n}.py') for n in files}
    active={'game':[game,linen],'story':[story],'portrait':[divine]}.get(shot.kind,
            {'Clash':[impact],'Omen':[omen],'Totality':[totality]}.get(shot.key,[]))
    functions=[both,develop,Cinema]+active
    drawing=''.join(inspect.getsource(fn) for fn in functions)+repr((SIZES,shot.detail))
    if shot.kind=='portrait' and shot.key in ROSTER:
        i=ROSTER.index(shot.key)
        drawing+=repr((SIDE[i],CENTER[i]))
    uses['edit']=hashlib.sha256(drawing.encode()).hexdigest()
    if shot.kind in ('story','game'):uses[media_file(shot).name]=digest(media_file(shot))
    plates={}
    for key in keys(shot):
        for f in range(46 if shot.key=='Omen' else 105):
            stem=TMP/'film'/key/f'{f:03}'
            # Integrity of the png is verified before writing every lossless output.
            plates[key+str(f)]=[digest(stem.with_suffix('.json')),stem.with_suffix('.png').stat().st_size,
                    digest(stem.with_suffix('.png')) if full else stem.with_suffix('.png').stat().st_mtime_ns]
    return {'key':shot.key,'start':shot.pos,'frames':len(shot),'source':shot.source,
           'in':shot.start,'type':shot.kind,'caption':shot.info or None,
           'subtitles':[list(q) for q in srt() if q[1]>shot.pos and q[0]<shot.end],
           'code':uses,'plates':hashlib.sha256(json.dumps(plates,sort_keys=True).encode()).hexdigest()}
def current(shot):
    if not receipt(shot).is_file():return False
    if not all(chapter(shot,cut).is_file() for cut in CUTS):return False
    return reference(shot)==json.loads(receipt(shot).read_text())
def valve(target,size):
    target.parent.mkdir(parents=True,exist_ok=True)
    return subprocess.Popen(['ffmpeg','-nostdin','-y','-v','error','-f','rawvideo','-video_size','%sx%s'%size,
       '-pix_fmt','rgb24','-r','30','-i','-','-an','-c:v','libx264rgb','-threads','2','-preset','ultrafast',
       '-qp','0','-g','30','-pix_fmt','rgb24','-f','matroska',str(target)],stdin=subprocess.PIPE)
def ready(shot):
    try:usable(shot);return True
    except (FileNotFoundError,AssertionError):return False
def bake(shot):
    t0=time.monotonic()
    if shutil.disk_usage(EPS).free<9_000_000_000:raise OSError('Less than 9 GB of scratch space remains')
    usable(shot)
    tag=reference(shot)
    staging=[chapter(shot,key).with_suffix('.tmp') for key in CUTS]
    reader=Cinema(shot)
    writers=[valve(dest,z) for dest,z in zip(staging,SIZES)]
    try:
        for f in range(len(shot)):
            frame=develop(shot,f,reader)
            if f in (3,int(.235*len(shot)),int(.558*len(shot)),int(.871*len(shot)),len(shot)-2):
                a,b=frame
                preview=np.hstack([cv.resize(a,(640,360),interpolation=cv.INTER_AREA),cv.resize(b,(288,360),interpolation=cv.INTER_AREA)])
                save(EPS/'dailies'/f'{shot.pos+f:04}-{shot.key}.jpg',preview,96)
                print('FRAMES',shot.key,f+1,'of',len(shot),round(time.monotonic()-t0,1),flush=True)
            for stream,img,(w,h) in zip(writers,frame,SIZES):
                assert img.shape==(h,w,3) and img.dtype==np.uint8
                stream.stdin.write(memoryview(np.ascontiguousarray(img)))
    finally:
        reader.close()
        for stream in writers:stream.stdin.close()
        for stream in writers:
            if stream.wait()!=0:raise RuntimeError(f'Could not write {shot.key}')
    assert tag==reference(shot),'Source changed during rendering'
    for a,b in zip(staging,CUTS):a.replace(chapter(shot,b))
    receipt(shot).write_text(json.dumps(tag,indent=2)+'\n')
    print('FINAL',shot.key,len(shot),'frames in',round(time.monotonic()-t0,1),'s',flush=True)
def edit(names,force=False,available=False):
    for shot in SHOTS:
        if names and shot.key not in names:continue
        if available and not ready(shot):
            print('Needs plates',shot.key,flush=True);continue
        if not force and current(shot):continue
        bake(shot)
def timeline():
    for shot in SHOTS:
        usable(shot)
        if not current(shot):raise RuntimeError('Render '+shot.key+' again')
    data={'frames':END,'fps':fps,'lengthSeconds':END/fps,'mix':digest(TMP/'mix/master.wav'),'cuts':CUTS,
        'shots':[reference(shot,True) for shot in SHOTS]}
    (P/'video/sequence.json').write_text(json.dumps(data,indent=2,ensure_ascii=False)+'\n')
    for i,key in enumerate(CUTS):
        f=EPS/key/'reel.ffconcat'
        # The explicit durations keep the cumulative rounding of the 30 Hz clock under one frame.
        lines=['ffconcat version 1.0']
        for shot in SHOTS:lines.extend([f'file {shot.key}.mkv',f'duration {len(shot)/fps:.9f}'])
        f.write_text('\n'.join(lines)+'\n')
    print('Complete timeline',END,'frames',flush=True)
def master(which):
    key=CUTS[which]
    folder=EPS/key
    dest=OUT[which]
    output=folder/'print.mp4'
    print('Encoding',key,flush=True)
    source=['ffmpeg','-hide_banner','-loglevel','error','-stats_period','10','-nostdin','-xerror','-y',
        '-threads','3','-f','concat','-i',str(folder/'reel.ffconcat')]
    filters='setpts=N/(30*TB),scale=out_color_matrix=bt709:out_range=tv:flags=lanczos+accurate_rnd+full_chroma_int,format=yuv420p,setsar=1'
    v=['-vf',filters,'-vcodec','libx264','-pix_fmt','yuv420p','-b:v','4190k','-preset','medium','-threads','5',
       '-x264-params','keyint=60:min-keyint=12:aq-mode=3:aq-strength=0.86:deblock=-1,-1',
       '-passlogfile',str(folder/'dualpass'),'-color_range','tv','-color_primaries','bt709','-color_trc','bt709',
       '-colorspace','bt709','-map_metadata','-1','-map_chapters','-1','-r','30']
    subprocess.run(source+['-map','0:v:0','-an']+v+['-pass','1','-f','null','-'],check=True)
    subprocess.run(source+['-i',str(TMP/'mix/master.wav'),'-map','0:v:0','-map','1:a:0']+v+['-pass','2',
       '-c:a','aac','-b:a','224k','-ar','48000','-ac','2','-movflags','+faststart',
       '-metadata','title=Divine Eclipse | The Pact',str(output)],check=True)
    assert output.stat().st_size<100*1024**2
    info=json.loads(subprocess.check_output(['ffprobe','-v','error','-of','json','-show_streams','-show_format',str(output)]))
    v,a=info['streams']
    assert v['r_frame_rate']=='30/1' and int(v['nb_frames'])==END and (v['width'],v['height'])==SIZES[which]
    assert abs(float(a['duration'])-165)<.025 and a['channels']==2
    output.replace(dest)
    print('Encoded',dest.name,dest.stat().st_size,flush=True)
if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('task',choices=['preview','edit','master','status'])
    parser.add_argument('--names',nargs='+',choices=list(PLAN))
    parser.add_argument('--available',action='store_true')
    parser.add_argument('--force',action='store_true')
    parser.add_argument('--social',action='store_true')
    parser.add_argument('--wide',action='store_true')
    args=parser.parse_args()
    if args.task=='edit':edit(args.names,args.force,args.available)
    if args.task=='preview':sheet(args.names)
    if args.task=='status':
        for shot in SHOTS:
            print(shot.key,'needs plates' if not ready(shot) else 'done' if current(shot) else 'to render')
    if args.task=='master':
        timeline()
        if not args.social:master(0)
        if not args.wide:master(1)
