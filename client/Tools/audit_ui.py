"""Audit Unity player text and confirm that training and film cues can be localized."""
import json
import re
from pathlib import Path

root=Path(__file__).resolve().parents[2]
assets=root/'client/Divine Eclipse/Assets'
resources=assets/'Resources/Journey'
table=resources/'English.txt'

# Check the full runtime C# tree, including the former direct match smoke path.
def runtime(p):
    return not any(i in p.parts for i in ('Editor','Tests','PlayTests','TutorialInfo'))

def audit():
    issues=[]
    lines=table.read_text().splitlines()
    words={}
    for number,line in enumerate(lines,1):
        key,sep,value=line.partition('\t')
        if not (key and sep and value.strip()) or '\t' in value or key in words:
            issues.append(f'Bad table row {number}')
        words[key]=value

    terms=r'(?i)[áéíóúñ¡¿]|\b(?:pedir|prueba|dinero|firma|saldo|partida|armadura|jugadores?|bot[ií]n|ganado|ganaste|volver|servidor|contrato|armaduras|tienda|fase|conexi[oó]n|cobraste|campe[oó]n|santuario|cofres|altares|rival(es)? cercanos)\b'
    direct=r'(?:\.(?:text|tooltip|label|placeholder)\s*=(?!=)|\b(?:Toast|Say|Goal|SetText|Label|Title|Body|Action)\s*\(|\bLabelAt\(\w+,\s*|\bButtonAt\(\w+,[^,]+,)\s*\$?"[^"\n]*[a-zA-Z][^"\n]*"'
    literal_key=r'\b(?:Words\.)?T\(\s*"([A-Za-z0-9_.-]+)"\s*[,)]|\bBtn\(\s*\w+\s*,\s*"([A-Za-z0-9_.-]+)"\s*,'
    keys=set()
    files=[p for ext in ('*.cs','*.uxml','*.unity','*.prefab') for p in assets.rglob(ext) if runtime(p)]
    files.append(table)
    spanish=[]
    hardcoded=[]
    for path in files:
        label=path.relative_to(assets)
        for i,line in enumerate(path.read_text(errors='replace').splitlines(),1):
            if path.suffix in ('.unity','.prefab') and not re.search(r'(?:m_Text|m_text|m_Title|m_Label|m_Tooltip|m_Placeholder|m_Description):',line):
                continue
            if path.suffix=='.cs':
                # Exclude source comments. Only quoted copy can appear in a player.
                line=line.split('//',1)[0]
                if '"' not in line:continue
                for k,v in re.findall(literal_key,line):keys.add(k or v)
                if re.search(direct,line):
                    hardcoded.append(f'{label}:{i}')
            elif path.suffix=='.uxml' and re.search(r'(?:text|label|tooltip|placeholder)="[^"]+"',line):
                hardcoded.append(f'{label}:{i}')
            elif path.suffix in ('.unity','.prefab') and re.search(r'(?:m_Text|m_text):\s*\S',line):
                hardcoded.append(f'{label}:{i}')
            if re.search(terms,line):
                spanish.append(f'{label}:{i}')
    glossary=(root/'docs/glossary.md').read_text()
    by_slot=re.findall(r'^\| ([^|]+) \| (Basic attack|H1|H2|Ultimate) \| ([^|]+) \|',glossary,re.M)
    slots={'Basic attack':0,'H1':1,'H2':2,'Ultimate':3}
    catalog=(assets/'Art/Environment/Arena/DE_Practice.asset').read_text()
    for hero,kit in re.findall(r'^    - id: (\w+)\n(.*?)(?=\n    - id: |\n    wildlife:)',catalog,re.M|re.S):
        keys.add('hero.'+hero)
        for j,value in enumerate(re.findall(r'^      - name: (.+)$',kit,re.M)):
            if value.startswith('"'):value=json.loads(value)
            key=f'ability.{hero}.{j}'
            keys.add(key)
            if words.get(key)!=value:issues.append('Catalog mismatch '+key)
    abilities={k:v for k,v in words.items() if k.startswith('ability.')}
    if len(abilities)!=64 or len(by_slot)!=64:issues.append('Incomplete ability catalog')
    for god,slot,ability in by_slot:
        hero={'Poseidón':'Poseidon','Atenea':'Athena'}.get(god,god)
        if abilities.get(f'ability.{hero}.{slots[slot]}')!=ability:
            issues.append('Glossary mismatch '+god+' '+slot)
    events='ticket stake altar contract loot armorBuy armorBreak forfeit forfeitShare prize refund settlement faucet'.split()
    keys.update('event.'+kind for kind in events)
    audio=resources/'Audio'
    spoken={k for k in words if k.startswith('voice.')}
    recordings={'voice.'+'.'.join(p.relative_to(audio).with_suffix('').parts) for p in audio.glob('*/*.wav')}
    if spoken!=recordings:issues.append('Audio mismatch '+str(sorted(spoken^recordings)))
    keys.update(recordings)
    missing=sorted(keys-words.keys())
    report=dict(table=str(table.relative_to(root)),entries=len(words),files={s:sum(p.suffix==s for p in files)for s in sorted({p.suffix for p in files})},
                checkedKeys=len(keys),missing=missing,spanishHits=spanish,rawPlayerCopy=hardcoded,terms=terms,
                abilities=len(abilities),spokenLines=len(spoken),issues=issues,
                scope='Runtime C# string literals, UXML, serialized text fields and English table. Checks direct text assignments, literal keys and menu control constructors. Structured identifiers, player data, timestamps, numeric formats and original license texts are data. Computed labels also need Play Mode review.')
    print(json.dumps(report,indent=2,ensure_ascii=False))
    if missing or spanish or hardcoded or issues:raise SystemExit(1)
    return report

if __name__=='__main__':
    (root/'art/evidence/ui/strings.json').write_text(json.dumps(audit(),indent=2,ensure_ascii=False)+'\n')
