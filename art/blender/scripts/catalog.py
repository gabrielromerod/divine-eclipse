"""Paths, status ledger and shared art direction. Runs in system Python or Blender."""
from pathlib import Path
import os, re, sys, hashlib, json, shutil, zlib, struct
ROOT=Path(__file__).resolve().parents[3]
ART=ROOT/'art'
UA=ROOT/'client'/'Divine Eclipse'/'Assets'
UNITY=UA/'Art'
SRC=ART/'blender/source'
OUT=ART/'renders'
CHECK=ART/'evidence'
TMP=ART/'.scratch'
LOG=ROOT/'docs/art/PROGRESS.md'
PALS={
    'Greek':    ('172858','315BC0','E9AC46','AAEEFF'),
    'Egyptian': ('092F43','117F89','EE812B','FFE49B'),
    'Japanese': ('431537','BA2943','F3958B','FFF1DA'),
    'Inca':     ('402B21','A52E24','F4BD49','478356'),
    'Eclipse':  ('16182F','484665','D6A95D','E2DDFF')}
MVP={'Zeus':'Greek','Ra':'Egyptian','Amaterasu':'Japanese','Inti':'Inca'}
SLOTS=['Basic','H1','H2','Ultimate']
CLIPS={'Idle':72,'Run':18,'BasicAttack':27,'H1':33,'H2':40,'Ultimate':56,
       'HitReact':17,'Death':50,'Victory':78,'Channel':48}
LOOPS={'Idle','Run','Channel'}
def rows(name):
    for line in (ROOT/'docs'/name).read_text().splitlines():
        if line.startswith('| '): yield [s.strip() for s in line.strip('|').split('|')]
# Asset IDs follow the English art brief. Preserve the design names in the glossary.
IDS={'Poseidón':'Poseidon','Atenea':'Athena'}
def identity(g):return IDS.get(g,g)
ROSTER={identity(r[1]):(r[0],r[2]) for r in rows('04-pantheons-and-champions.md') if r[0] in PALS}
NAMES={(identity(g),'Basic' if s=='Basic attack' else s):n for row in rows('glossary.md') if len(row)==4
       for g,s,n,es in [row] if identity(g) in ROSTER}
assert len(ROSTER)==16 and len(NAMES)==64
CHAMPS={**MVP,**{g:r for g,(r,role) in ROSTER.items()}}
def speed(g):return {'Tank':5.,'Assassin':6.}.get(ROSTER[g][1],5.5)
def basic_frames(g):return {'Tank':32,'Assassin':24}.get(ROSTER[g][1],27)
def releases(g):
    f=basic_frames(g)
    return {'BasicAttack':round(f*(.51 if ROSTER[g][1] in ('Tank','Assassin') else .45)),
            'H1':17,'H2':23,'Ultimate':36}
def actor(g):
    if g in CHAMPS:CLIPS['BasicAttack']=basic_frames(g)
def champ(g): return UNITY/'Characters'/CHAMPS[g]/g
def vfx(g,s): return UNITY/'VFX'/ROSTER[g][0]/g/f'DE_VFX_{g}_{s}.prefab'
def icon(g,s): return UNITY/'UI/AbilityIcons'/f'DE_Icon_{g}_{s}.png'
def portrait(g): return UNITY/'UI/Portraits'/f'DE_{g}_Portrait.png'
def path(p):
    p=Path(p)
    p.parent.mkdir(parents=True,exist_ok=True)
    return p
def rel(p): return Path(p).relative_to(ROOT).as_posix()
def write_json(p,data): path(p).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n')
def mark(key,status,p):
    p=Path(p)
    if status!='Queued': assert p.is_file() and p.stat().st_size,p
    text=LOG.read_text()
    token='| '+key+' |'
    lines=text.splitlines()
    link=rel(p).replace(' ','%20')
    name=p.name
    item='['+name+'](../../'+link+')' if status!='Queued' else 'Pending'
    line=f'{token} {status} | {item} |'
    for i,v in enumerate(lines):
        if v.startswith(token):
            if lines[i]==line or (status=='Queued' and 'Queued' not in v): return
            lines[i]=line
            break
    else: lines.append(line)
    temp=LOG.with_suffix('.tmp')
    temp.write_text('\n'.join(lines)+'\n')
    temp.replace(LOG)
def initialize():
    if '| Asset | Status | Evidence |' not in LOG.read_text():
        with LOG.open('a') as f: f.write('\n| Asset | Status | Evidence |\n| --- | --- | --- |\n')
    for g in CHAMPS:
        for part in ('Source','Model','Atlas','Avatar','Controller','Prefab',*CLIPS,'Portrait','Turntable'):
            mark(g+' · '+part,'Queued',SRC)
    mark('Arena · Scene','Queued',SRC)
    for g,s in NAMES:
        for kind in ('VFX','Icon'): mark(f'{g} · {s} · {kind}','Queued',SRC)
def png(p,a):
    """Write authored uint8 RGB(A) pixels in top-down order without external imaging libraries."""
    h,w,c=a.shape
    assert a.dtype.name=='uint8' and c in (3,4)
    def chunk(t,b): return struct.pack('>I',len(b))+t+b+struct.pack('>I',zlib.crc32(t+b))
    data=b''.join(b'\0'+r.tobytes() for r in a)
    blob=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,2 if c==3 else 6,0,0,0))+chunk(b'IDAT',zlib.compress(data,7))+chunk(b'IEND',b'')
    path(p).write_bytes(blob)
def publish_roster():
    config=UA/'Editor/Art/Roster.json'
    write_json(config,{'items':[dict(god=g,realm=realm,role=role,velocity=speed(g),
        basicLimit={'Tank':1.11,'Assassin':.83}.get(role,1),release=list(releases(g).values()) if g not in MVP else [])
        for g,(realm,role) in ROSTER.items()]})
    mark('Roster configuration','Art timings',config)
if __name__=='__main__':
    initialize()
    publish_roster()
