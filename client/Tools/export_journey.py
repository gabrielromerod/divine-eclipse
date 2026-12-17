"""Mix the editor recorder's frame-accurate cue log. No external content."""
import argparse, json, re, shutil, subprocess
from pathlib import Path
import soundfile as sf
import numpy as np

root=Path(__file__).resolve().parents[2]
art=root/'art'
source=root/'client/Divine Eclipse/Assets/Resources/Journey'
sounds=source/'Audio'
rate=48000

def read(wav):
    audio,f=sf.read(wav,always_2d=True,dtype='float32')
    if rate==f: return audio
    where=np.arange(round(len(audio)*rate/f))*(f/rate)
    return np.stack([np.interp(where,np.arange(len(audio)),ch)for ch in audio.T],axis=1).astype('f')

def probe(file):
    return json.loads(subprocess.check_output(['ffprobe','-v','error','-show_entries',
       'stream=index,codec_name,codec_type,width,height,nb_frames,r_frame_rate,duration,sample_rate,channels','-of','json',str(file)]))['streams']

def clock(s):
    seconds,ms=divmod(round(1000*s),1000)
    return f'{seconds//3600:02d}:{seconds//60%60:02d}:{seconds%60:02d}.{ms:03d}'

def publish(name):
    intro=name=='intro'
    directory=art/'renders/cinematic' if intro else art/'evidence/ui'
    directory.mkdir(exist_ok=True,parents=True)
    cache=art/'.scratch/journey'/name
    raw=cache/'silent.mp4'
    log=(cache/'progress.txt').read_text()
    assert log.strip().endswith('PASS')
    count,fps=map(int,re.search(r'ffmpeg 0 frames (\d+) at (\d+) fps',log).groups())
    assert int(probe(raw)[0]['nb_frames'])==count
    assert (60<=count/fps<=90) if intro else (360<=count/fps<=480),count/fps
    lines=dict(x.split('\t',1) for x in (source/'English.txt').read_text().splitlines() if x)
    music=read(sounds/'Score.wav')
    length=round(count/fps*rate)
    speech=[]
    track=np.tile(music,(length//len(music)+1,1))[:length].copy()
    track*=.45*(.31 if intro else .22)
    track[-rate:]*=np.linspace(1,0,rate)[:,None]
    for line in log.splitlines():
        if not line.startswith(('cue ','fx ')):continue
        kind,frame,file,setting=line.split()
        start=int(frame)/fps
        sample=round(start*rate)
        signal=read(sounds/(file+'.wav'))
        end=min(length,len(signal)+sample)
        if kind=='cue':
            assert len(signal)+sample<=length+rate*.02
            if speech: assert speech[-1]['end']<=start+.01
            speech.append(dict(key=file,start=start,end=end/rate,text=lines['voice.'+file.replace('/','.')]))
        else:signal*=float(setting)
        track[sample:end]+=signal[:end-sample]
    assert len(speech)==len({x['key'] for x in speech})
    assert len(speech)==sum(k.startswith('voice.intro.' if intro else 'voice.training.') for k in lines)
    if not intro:
        assert len(re.findall('^solved ',log,re.M))==37
    sf.write(cache/'mix.wav',track*min(1,.965/np.max(abs(track))),rate,subtype='PCM_24')
    path=directory/(name+'.mp4')
    preset=['-c:v','copy'] if raw.stat().st_size<87000000 else ['-c:v','libx264','-b:v',f'{int(680000*fps/count)}k','-preset','medium']
    subprocess.run(['ffmpeg','-v','error','-y','-i',str(raw),'-i',str(cache/'mix.wav'),*preset,
     '-c:a','aac','-b:a','160k','-movflags','+faststart',str(path)],check=True)
    (directory/(name+'.vtt')).write_text('WEBVTT\n\n'+'\n\n'.join(
     f"{clock(x['start'])} --> {clock(x['end'])}\n{x['text']}" for x in speech)+'\n')
    streams=probe(path)
    assert abs(float(streams[0]['duration'])-float(streams[1]['duration']))<=.05
    report=dict(duration=count/fps,narration=len(speech),streams=streams,bytes=path.stat().st_size,
        source='Unity Editor, scripted inputs in the Menu scene. Voice, score and effects mixed at logged frames.')
    (directory/(name+'-capture.json')).write_text(json.dumps(report,indent=2)+'\n')
    shutil.copy(cache/'progress.txt',directory/(name+'-actions.txt'))
    print(report)
    if intro:
        # One view per Timeline shot plus the opening light and closing eclipse.
        cuts=[(int(frame),name) for frame,name in re.findall(r'^camera (\d+) (\S+) ',log,re.M)]
        assert len(cuts)==26 and len({c[1]for c in cuts})==26
        panels=[dict(frame=fps//3,shot='Opening')]
        for i,(frame,shot) in enumerate(cuts):
            stop=cuts[i+1][0] if i+1<len(cuts) else count
            sample=frame+round((stop-frame)*(.72 if shot.startswith('Chosen') else .52))
            assert frame<sample<stop
            panels.append(dict(shot=shot,frame=sample))
        panels.append(dict(shot='Close',frame=count-fps//2))
        select='+'.join('eq(n\\,%d)'%row['frame']for row in panels)
        subprocess.run(['ffmpeg','-loglevel','error','-y','-i',str(path),'-vf',
          f'select={select},scale=384:216,tile=4x7:padding=3:color=0x161324','-frames:v','1','-q:v','2',
          str(directory/'contact-sheet.jpg')],check=True)
        (directory/'shot-index.json').write_text(json.dumps(panels,indent=2)+'\n')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('scene',choices=['tutorial','intro'])
    publish(parser.parse_args().scene)
