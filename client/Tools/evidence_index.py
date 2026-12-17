"""Regenerate the offline evidence gallery and validate every capture triple."""
import argparse
import collections
from pathlib import Path
import json
import re
import struct
import subprocess

root=Path(__file__).resolve().parents[2]
website=root/'art/evidence/ui'
assets=root/'client/Divine Eclipse/Assets'
scripts=assets/'Scripts/Experience'
words=dict(row.split('\t',1) for row in (assets/'Resources/Journey/English.txt').read_text().splitlines())
pages=re.findall(r'\w+', (scripts/'Flow/AppFlow.cs').read_text().split('public enum Page')[1].split('{')[1].split('}')[0])
widths={'phone':1560,'tablet':960,'desktop':1280}
rescued={'Offline','Boot','Maintenance','Update','Error'}
ready={page:page+('-recovered' if page in rescued else '-ready') for page in pages}
for page in ['Victory','SuddenDeath','Rankings']:
    if not (website/'desktop'/(page+'-ready.jpg')).exists():
        ready[page]='Demo-'+page
assert len(set(pages))==37 and len(set(ready.values()))==37

def verify_jpeg(path,expected):
    # Read the SOF marker, not the filename. Decode in bulk with --decode.
    with path.open('rb') as f:
        assert f.read(2)==b'\xff\xd8',path
        while True:
            tag=f.read(2)
            assert len(tag)==2 and tag[0]==255,path
            length=struct.unpack('>H',f.read(2))[0]
            assert length>=2,path
            if tag[1] in (192,193,194):
                _,height,width=struct.unpack('>BHH',f.read(5))
                assert (width,height)==(expected,720),(path,width,height)
                break
            f.seek(length-2,1)
        f.seek(-2,2)
        assert f.read()==b'\xff\xd9',path

def human(value):
    return re.sub(' +',' ',re.sub(r'(?<=[a-z])(?=[A-Z])',' ',value.replace('-',' ').replace('.',' '))).strip()

def load_captures(decode):
    files=None
    for name,width in widths.items():
        folder=website/name
        shots={p.stem for p in folder.glob('*.jpg')}
        if files is None:files=shots
        assert files==shots, (name,files^shots)
        for key in shots:
            assert re.fullmatch(r'[A-Za-z0-9_.-]+',key),key
            verify_jpeg(folder/(key+'.jpg'),width)
        if decode:
            subprocess.run(['ffmpeg','-hide_banner','-loglevel','error','-xerror','-pattern_type','glob',
                            '-i',str(folder/'*.jpg'),'-f','null','-'],check=True)
        print(name,len(shots),'images',width,'× 720')
    return files

def index(decode):
    files=load_captures(decode)
    rows=[]
    covered=set()
    def add(key,group,title,kind,source='Play Mode'):
        if key not in files:raise ValueError(key+' missing')
        if key in covered:raise ValueError(key+' indexed twice')
        rows.append([key,group,title,kind,source])
        covered.add(key)
    for p in pages:
        title=human(p)
        entry=ready[p]
        add(entry,'Screens',title,'Success','Retry → title' if p in rescued else
            'Guided demo' if entry.startswith('Demo-') else 'Play Mode')
        for name in ['Loading','Empty','Error']:
            add(p+'-'+name.lower(),'Screens',title,name,'Held state')
    step_text=(scripts/'Training/TrainingCourse.cs').read_text().split('string[] Steps=')[1].split('};')[0]
    steps=re.findall(r'"([^"]+)"',step_text)
    assert len(steps)==37
    for i,key in enumerate(steps,1):
        prefix='Tutorial-'+key
        text=f'{i:02d}  '+words['step.'+key]
        add(prefix,'Training',text,'Instruction')
        if prefix+'-action' in files:add(prefix+'-action','Training',text,'Action')
    topics=[k[6:] for k in words if k.startswith('topic.')]
    topics[topics.index('contracts')+1:topics.index('contracts')+1]=['Altar of Faith','Lost Relic','Divine Alliance','Explorer','Guardian','Champion Hunt']
    assert len(topics)==41
    for i,key in enumerate(topics[1:],1):
        add(f'Codex-page{i:02d}','Codex',f'{i+1:02d}  '+words.get('topic.'+key,key),'Illustration')
    for key in sorted(files-covered):
        first,_,action=key.partition('-')
        note=human(action).capitalize()
        if first=='Demo':
            v=action.split('-')[-1]
            demo=words.get('demo.'+v,human(v)[:1].upper()+human(v)[1:])
            add(key,'Demos',demo, 'Start' if action.startswith('act-') else 'End' if action.startswith('done-') else 'Interaction','Guided demo')
        elif first=='Scenario':
            add(key,'Scenarios',words['debug.'+action],'Forced case','Isolated wallet')
        elif first=='SunTrial':
            add(key,'Sun Trial','Sun Trial',note)
        elif first=='Run':
            add(key,'One account','Player journey',note)
        elif first=='Insets':
            add(key,'Safe areas',human(action),'Safe area','Simulated insets')
        else:
            if action.startswith('filter'):note=words.get('log.tab'+action[-1],note)
            if first=='Credits':note=words.get('credits.'+action,note)
            add(key,'Interactions',human(first),note)
    assert files==covered
    source=Path(__file__).with_name('journey_gallery.html').read_text()
    source=source.replace('/* CODEX_START */',json.dumps('01  '+words['topic.'+topics[0]]))
    html=source.replace('/* CAPTURE_ROWS */',json.dumps(rows,ensure_ascii=False,indent=0).replace('</','<\\/'))
    (website/'index.html').write_text(html)
    report={'widths':widths,'height':720,'screens':len(pages),'states':['Success','Loading','Empty','Error'],
            'triples':len(rows),'files':len(rows)*len(widths),'perLayout':dict(collections.Counter(row[1] for row in rows)),
            'readyViews':ready, 'integrity':'Matched names, dimensions and JPEG boundaries on all three layouts.'}
    if decode:report['decode']='Full FFmpeg decode passed on all three groups of images.'
    (website/'gallery.json').write_text(json.dumps(report,indent=2)+'\n')
    print(len(rows),'triples,',len(rows)*3,'verified files.')

if __name__=='__main__':
    cmd=argparse.ArgumentParser()
    cmd.add_argument('--decode',action='store_true')
    index(cmd.parse_args().decode)
