"""Cross-check the exported Inspector tuning and regenerate only the practice subsection in §4."""
from catalog import *

def effect(a):
    values=[]
    def fmt(v):return str(round(v,3)).removesuffix('.0')
    for k,label in [('damage','damage'),('heal','healing'),('shield','shield HP'),('selfHeal','self-healing')]:
        if not a[k]:continue
        label=fmt(a[k])+' '+label
        if k=='damage' and a['ticks']>1:label+=' in '+str(a['ticks'])+' ticks every '+fmt(a['tickInterval'])+' s'
        if k=='shield':label+=' for '+fmt(a['seconds'])+' s'
        values.append(label)
    for k,label in [('blind','blind'),('root','root')]:
        if a[k]:values.append(label+' for '+fmt(a[k])+' s')
    for k,label in [('slow','slower movement'),('haste','faster movement'),('resist','less damage taken'),('vulnerable','more damage taken')]:
        if a[k]:values.append(fmt(100*a[k])+'% '+label+' for '+fmt(a['seconds'])+' s')
    if a['drain']:values.append('heal for '+fmt(100*a['drain'])+'% of HP removed')
    return ', '.join(values)

def refresh():
    cfg=json.loads((CHECK/'Practice/Tuning.json').read_text())['combat']
    data=cfg['roster']
    assert len(data)==16
    doc=ROOT/'docs/04-pantheons-and-champions.md'
    label='## Provisional abilities for local practice'
    out=[label,'',
        'These 36 specials are adjustable playtest proposals for the [local arena](decisions/2026-12-16-arena-practice.md). The competitive MVP roster stays at four. The [Inspector settings](../client/Divine%20Eclipse/Assets/Art/Environment/Arena/DE_Practice.asset) also control the durations, target shapes and creature balance. Class stats above determine each basic attack. Neith fires an arrow at the Assassin range.',
        '',
        'Ground targeting reaches 12 m. Circles use a 3 m radius, or 5 m for an Ultimate. A dash advances up to 6 m through open terrain. A trap waits up to 6 seconds. Group effects help nearby allies during preparation and always allow the caster to benefit in range. After minute 5 they can help only the caster.',
        '',
        'For the four MVP kits, try a single extra jump within 3 m on Chain Lightning, 1.5 seconds of blindness on Blinding Flash and a 5-second Sacred Mirror. Circle of Light deals four equal ticks 0.5 seconds apart and slows by 25% for 2 seconds. These delivery details are provisional. The values in the MVP table remain unchanged.',
        '','| Champion | Special | Target | Effect | Cooldown |','| --- | --- | --- | --- | ---: |']
    for champ in data:
        g=champ['id']
        assert len(champ['actions'])==4
        for slot,a in zip(SLOTS,champ['actions']):
            assert a['name']==NAMES[g,slot]
            if slot=='Basic' or g in MVP:continue
            t=['Melee','Projectile','Area','Ally or self','Dash','Trap'][a['shape']]
            if a['group']:t='Group area'
            if a['self']:t='Self' if a['shape']==3 else 'Around caster'
            out.append(f"| {g} | {a['name']} | {t} | {effect(a)} | {a['cooldown']:g} s |")
    assert len([v for v in out if v.startswith('| ')])==38
    text=doc.read_text()
    text=text.split(label)[0]+'\n'.join(out)+'\n\n## Hitboxes and range'+text.split('## Hitboxes and range')[1] if label in text else text.replace('## Hitboxes and range','\n'.join(out)+'\n\n## Hitboxes and range')
    doc.write_text(text)
if __name__=='__main__':refresh()
