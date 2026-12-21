"""Audit Unity player text and confirm that training and film cues can be localized."""
import hashlib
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
    files.extend(assets.glob('WebGLTemplates/Eclipse/*.html'))
    files.append(table)
    spanish=[]
    hardcoded=[]
    for path in files:
        label=path.relative_to(assets)
        # Unity copies these vendor prefabs into Resources during import.
        if label.as_posix() in ('Resources/SolanaUnitySDK/WalletAdapterButton.prefab',
                                'Resources/SolanaUnitySDK/WalletAdapterUI.prefab'):
            continue
        for i,line in enumerate(path.read_text(errors='replace').splitlines(),1):
            if path.suffix in ('.unity','.prefab') and not re.search(r'(?:m_Text|m_text|m_Title|m_Label|m_Tooltip|m_Placeholder|m_Description):',line):
                continue
            if path.suffix=='.html':
                keys.update(re.findall(r'@@([A-Za-z0-9_.-]+)@@',line))
                # Player-visible HTML text must be substituted from the table.
                stripped=re.sub(r'@@[A-Za-z0-9_.-]+@@','',line)
                if re.search(r'(?:>|(?:aria-label|title)=\x22)[^\x22<>]*[a-zA-Z][^\x22<>]*(?:<|\x22)',stripped):
                    if re.search(r'<(?:title|h1|button|canvas|progress|p)\b',line):
                        hardcoded.append(f'{label}:{i}')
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
            # Qhapaq Ñan is the proper name of the Andean road system.
            if path==table and line in ('country.RE\tRéunion','country.ST\tSão Tomé & Príncipe','country.BL\tSt. Barthélemy'):
                continue
            if re.search(terms,line.replace('Qhapaq Ñan','')):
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
    # Confirm that committed speech takes and exported captions still correspond
    # to the selected lines, even when a translation changes under an old key.
    proof=root/'art/evidence/ui'
    checked_takes=0
    for voice,folder,name in [('training',proof,'tutorial'),('intro',root/'art/renders/cinematic','intro')]:
        takes=json.loads((proof/('voice-'+voice+'.json')).read_text())
        subtitles=(folder/(name+'.vtt')).read_text().strip().split('\n\n')[1:]
        captions=[row.partition('\n')[2] for row in subtitles]
        expected=[words.get(take['table']) for take in takes.values()]
        if captions!=expected:issues.append('Caption or order mismatch '+name)
        for key,take in takes.items():
            file=audio/voice/(key+'.wav')
            if not file.is_file() or hashlib.sha256(file.read_bytes()).hexdigest()!=take['sha256']:
                issues.append('Recording changed '+key)
            else:checked_takes+=1
        if set(take['table'] for take in takes.values())!={k for k in spoken if k.startswith('voice.'+voice+'.')}:
            issues.append('Missing or unknown take in '+name)

    missing=sorted(keys-words.keys())
    report=dict(table=str(table.relative_to(root)),entries=len(words),files={s:sum(p.suffix==s for p in files)for s in sorted({p.suffix for p in files})},
                checkedKeys=len(keys),missing=missing,spanishHits=spanish,rawPlayerCopy=hardcoded,terms=terms,
                abilities=len(abilities),spokenLines=len(spoken),checkedRecordings=checked_takes,issues=issues,
                scope='Excludes two imported Solana SDK adapter prefabs. Runtime C# string literals, UXML, serialized text fields, Web host, English table, WAV digests and exported captions. Checks direct text assignments, literal keys and menu control constructors. Structured identifiers, player data, timestamps, numeric formats and original license texts are data. Computed labels also need Play Mode review.')
    print(json.dumps(report,indent=2,ensure_ascii=False))
    if missing or spanish or hardcoded or issues:raise SystemExit(1)
    return report

if __name__=='__main__':
    (root/'art/evidence/ui/strings.json').write_text(json.dumps(audit(),indent=2,ensure_ascii=False)+'\n')
