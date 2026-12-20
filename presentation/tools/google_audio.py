"""Render a finite list of cues. The key lives only in the calling process environment."""
import argparse, base64, concurrent.futures, json, os, re, subprocess, sys, time
from pathlib import Path
from urllib import request, error
P=Path(__file__).resolve().parents[1]
SCRIPT=(P/'video/script.md').read_text()
SPEAKERS={row[0]:row[1] for row in [[s.strip() for s in line.split('|')[1:-1]] for line in SCRIPT.split('## Direction and casting')[1].split('## Line sheet')[0].splitlines() if line.startswith('| ') ] if len(row)==4 and row[0] not in ('Role','---')}
LINES=[s.strip('| ').split(' | ') for s in SCRIPT.splitlines() if re.match(r'^\| \d\d \|',s)]
AUDIO=P/'.work'/'audio'
CUES=[s.split('\n\n',1)[-1].strip() for s in SCRIPT.split('## Score requests')[1].split('## Selected takes')[0].split('### ')[1:]]
assert len(SPEAKERS)==len(set(SPEAKERS.values()))==17 and len(CUES)==3 and len(LINES)==37
EXTRA=dict(re.findall(r"^\| L(\d\d) \| (.+?) \|$",SCRIPT,re.M))
LAYERS={m:q.strip() for m,q in re.findall(r"^### (Bronze|Thunder)\n\n([^\n]+)",SCRIPT,re.M)}
BASE='https://generativelanguage.googleapis.com/v1beta/interactions'
LOG=AUDIO/'requests.jsonl'
def speech(name,text,style,voice=None):
    content={'type':'text','text':text}
    if style:content['annotations']=[{'type':'speech_metadata','style':style}]
    return {'model':'gemini-3.8-flash-tts','input':[{'type':'user_input','content':[content]}],
            'generation_config':{'speech_config':[{'voice':voice or SPEAKERS[name]}]},
            'response_format':{'type':'audio','mime_type':'audio/wav'}}
DESCRIPTIONS = re.findall(r'^\| AD(\d\d) \| (\d+) \| (.+?) \| (.+?) \|$',SCRIPT,re.M)
AD_BASE = SCRIPT.split('**Base delivery.** ')[1].split('\n')[0]
def cues():
    for idx,frame,words,direction in DESCRIPTIONS:
        yield 'ad'+idx+'a',speech(None,words,AD_BASE,'Sulafat')
        yield 'ad'+idx+'b',speech(None,words,AD_BASE+' '+direction,'Sulafat')
    for name,cue in LAYERS.items():
        yield name.lower(),{'model':'lyria-4','input':cue,'response_format':{'type':'audio','mime_type':'audio/wav'}}
    for i,cue in enumerate(CUES,1):
        yield f'music{i}',{'model':'lyria-4','input':cue,'response_format':{'type':'audio','mime_type':'audio/wav'}}
    yield 'names',speech('Narrator','Amaterasu. Tsukuyomi. Viracocha. Pachamama. Supay. Neith.','Careful, measured enunciation. Pause after each name.')
    yield 'names2',speech('Narrator','Ah-mah-teh-rah-soo. Tsoo-koo-yoh-mee. Wee-rah-koh-chah. Pah-chah-mah-mah. Soo-pie. Neeth.','Smoothly link each name. Measured diction.')
    for idx,t0,t1,name,words,style in LINES:
        if idx in ('31','32'):
            yield idx+'f',speech(name,words,'')
            yield idx+'g',speech(name,words,style)
            continue
        if idx in ('13','22','36'):
            yield idx+'d',speech(name,words,'')
            yield idx+'e',speech(name,words,style)
            continue
        yield idx+'a',speech(name,words,'')
        yield idx+'b',speech(name,words.replace('USDC','U S D C'),style)
        yield idx+'c',speech(name,words.replace('USDC','U.S.D.C.'),EXTRA.get(idx,style.split('.')[0]+'. Brisk pace, clear diction.'))
def report(label,**data):
    output=dict(cue=label,**data)
    with LOG.open('a') as f: f.write(json.dumps(output)+'\n')
    print(json.dumps(output),flush=True)
def render(pair):
    label,payload=pair
    out=AUDIO/(label+'.wav')
    if out.exists() and out.stat().st_size>128:return True
    headers={'x-goog-api-key':os.environ['GEMINI_API_KEY'],'Api-Revision':'2026-05-20','Content-Type':'application/json'}
    data=json.dumps(payload,ensure_ascii=False).encode()
    rq=request.Request(BASE,data=data,headers=headers,method='POST')
    try:
        with request.urlopen(rq,timeout=330 if payload['model']=='lyria-4' else 95) as response:
            obj=json.load(response)
        audio=[c for s in obj.get('steps',[]) if s['type']=='model_output' for c in s['content'] if c['type']=='audio']
        if not audio:
            report(label,issue='no audio',state=obj.get('status'),fields=list(obj.keys()))
            return False
        blob=base64.b64decode(audio[0]['data'])
        if blob[:4]!=b'RIFF' or blob[8:12]!=b'WAVE':
            report(label,issue='unexpected format',mime=audio[0].get('mime_type'))
            return False
        tmp=out.with_suffix('.tmp');tmp.write_bytes(blob);tmp.replace(out)
        duration=float(subprocess.check_output(['ffprobe','-v','error','-show_entries','format=duration','-of','csv=p=0',str(out)]))
        report(label,seconds=round(duration,3),bytes=len(blob),model=payload['model'])
        return True
    except error.HTTPError as e:
        try: details=json.load(e)['error']
        except Exception:details={}
        cleaned=str(details.get('message','')).replace(os.environ['GEMINI_API_KEY'],'[removed]')
        cleaned=re.sub(r'(?:AQ\.|AIza)[\w\-]+','[removed]',cleaned)
        report(label,http=e.code,reason=details.get('status') or details.get('code'),message=cleaned[:225])
    except Exception as e:report(label,issue=type(e).__name__)
    return False
if __name__=='__main__':
    arg=argparse.ArgumentParser()
    arg.add_argument('pattern');arg.add_argument('--jobs',type=int,default=2)
    args=arg.parse_args();AUDIO.mkdir(exist_ok=True,parents=True)
    tasks=[v for v in cues() if re.fullmatch(args.pattern,v[0]) and not (AUDIO/(v[0]+'.wav')).exists()]
    n=max(1,min(3,args.jobs))
    with concurrent.futures.ThreadPoolExecutor(n) as pool:
        for start in range(0,len(tasks),n):
            if not all(list(pool.map(render,tasks[start:start+n]))):
                sys.exit(2)
            if len(tasks)>1:time.sleep(6.45*n)
