"""Produce normalized English takes on the local CPU. No speech service or runtime TTS.
See docs/art/licenses.md. Run with a populated local model directory and HF_HUB_OFFLINE=1.
"""
import argparse, hashlib, json, os, re, subprocess, sys
from pathlib import Path
os.environ["HF_HUB_OFFLINE"]="1"
import numpy as np
import soundfile as sf
import torch
from kokoro import KModel,KPipeline

ROOT=Path(__file__).resolve().parents[2]
ASSETS=ROOT/'client'/'Divine Eclipse'/'Assets'/'Resources'/'Journey'
CACHE=ROOT/'art'/'.scratch'/'journey'
EVIDENCE=ROOT/'art'/'evidence'/'ui'
REVISION='f3ff3571791e39611d31c381e3a41a3af07b4987'
MODEL=CACHE/'hf'/'hub'/'models--hexgrad--Kokoro-82M'/'snapshots'/REVISION
VOICE='af_heart'
RATE=24000
LUFS=-18
def say(text):
    for word,sound in [('USDC','U S D C'),('Devnet','dev net'),('mainnet','main net'),
                       ('XP','X P'),(' H1',' H one'),(' H2',' H two'),('W A S D','double you, A, S, D'),
                       ('Amaterasu','Ah mah teh rah soo'),('Inti','Een tee'),('Ra,','Rah,')]:
        text=text.replace(word,sound)
    return text

def measure(file):
    r=subprocess.run(['ffmpeg','-hide_banner','-i',str(file),'-af',
        f'loudnorm=I={LUFS}:TP=-2:LRA=8:print_format=json','-f','null','-'],capture_output=True,text=True,check=True)
    return json.loads(re.search(r'(?s)\{.*?\}',r.stderr).group())

def normalize(inp,out):
    m=measure(inp)
    filt=(f'loudnorm=I={LUFS}:TP=-2:LRA=8:linear=true:measured_I={m["input_i"]}:'
          f'measured_TP={m["input_tp"]}:measured_LRA={m["input_lra"]}:measured_thresh={m["input_thresh"]}:'
          f'offset={m["target_offset"]}')
    subprocess.run(['ffmpeg','-loglevel','error','-y','-i',str(inp),'-af',filt,
                    '-ar',str(RATE),'-c:a','pcm_s16le','-ac','1',str(out)],check=True)

def digest(file):return hashlib.sha256(file.read_bytes()).hexdigest()
def generate(section,speed):
    assert section in ('training','intro')
    lines=dict(l.split('\t',1) for l in (ASSETS/'English.txt').read_text().splitlines() if l.strip())
    prefix='voice.'+section+'.'
    script={k[len(prefix):]:v for k,v in lines.items() if k.startswith(prefix)}
    if not script:raise ValueError('Missing script')
    destination=ASSETS/'Audio'/section
    destination.mkdir(exist_ok=True,parents=True)
    record=EVIDENCE/('voice-'+section+'.json')
    proof=json.loads(record.read_text()) if record.is_file() else {}
    pipeline=None
    for key,line in script.items():
        target=destination/(key+'.wav')
        source=say(line)
        code=hashlib.sha256(f'{REVISION}/{VOICE}/{speed}/{source}'.encode()).hexdigest()
        previous=proof.get(key,{})
        if target.exists() and previous.get('request')==code and previous.get('sha256')==digest(target):continue
        if pipeline is None:
            torch.set_num_threads(5)
            model=KModel(repo_id='hexgrad/Kokoro-82M',config=str(MODEL/'config.json'),model=str(MODEL/'kokoro-v1_0.pth')).eval()
            pipeline=KPipeline(lang_code='a',model=model,repo_id='hexgrad/Kokoro-82M',device='cpu')
            voice=torch.load(MODEL/'voices'/(VOICE+'.pt'),weights_only=True,map_location='cpu')
        parts=[]
        for utterance in pipeline(source,voice=voice,speed=speed):
            parts.append(utterance.audio.numpy())
        samples=np.concatenate(parts)
        assert len(samples)>RATE and np.isfinite(samples).all()
        work=CACHE/(section+'-'+key+'.wav')
        sf.write(work,samples,RATE,subtype='FLOAT')
        normalize(work,target)
        m=measure(target)
        row=proof[key]=dict(request=code,sha256=digest(target),voice=VOICE,revision=REVISION,speed=speed,
            seconds=round(sf.info(target).duration,4),lufs=float(m['input_i']),truePeak=float(m['input_tp']),
            table=prefix+key,file=str(target.relative_to(ROOT)))
        print(key,row['seconds'],row['lufs'],flush=True)
        record.write_text(json.dumps(proof,indent=2,ensure_ascii=False)+'\n')
    rows=[proof[k] for k in script]
    print(len(rows),round(sum(r['seconds']for r in rows),2),'s',min(r['lufs']for r in rows),max(r['lufs']for r in rows),'LUFS')
    assert all(abs(r['lufs']-LUFS)<1.5 and r['truePeak']<-.7 for r in rows)
if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('section',choices=('training','intro'))
    parser.add_argument('--speed',type=float,default=1.065)
    args=parser.parse_args()
    generate(args.section,args.speed)
