"""Create original distance-field masks for Particle System materials and an editable preview map."""
from icons import *
# Values here are art previews. Slot shapes and timing never become combat inputs.
SHAPES={'Zeus':['Line','Line','Area','Ultimate'],
        'Ra':['Line','Line','Area','Ultimate'],
        'Amaterasu':['Line','Guard','Guard','Ultimate'],
        'Inti':['Line','Area','Area','Ultimate']}
def mask(p,alpha):
    a=(np.clip(alpha,0,1)*255).astype('uint8')
    png(p,np.dstack((np.full((*a.shape,3),255,dtype='uint8'),a)))
    mark(p.stem,'Generated',p)
def narrow(d,width=.038):return np.maximum(clamp(.57-d*170)*.87,.54*np.exp(-abs(d)/width))
def extras(realm):
    path0=UNITY/'VFX'/realm/'Marks'
    xy=field(256);x,y=xy;r=np.hypot(x,y);a=np.arctan2(y,x)
    def save(n,alpha):mask(path0/f'DE_{realm}_{n}.png',alpha)
    # The outermost uninterrupted line indicates the edge of coverage.
    shape=Pen(xy)
    phase=0
    n={'Greek':8,'Egyptian':12,'Japanese':6,'Inca':8}[realm]
    if realm=='Greek':
        for i in range(n):
            t=i*TAU/n
            shape.line([polar(t,.927),polar(t,.772),polar(t+.19,.772),polar(t+.19,.861),polar(t+.08,.861)],.027)
    elif realm=='Egyptian':
        for i in range(n):
            t=i*TAU/n
            shape.poly([polar(t,.728),polar(t+.15,.908),polar(t-.15,.908)])
    elif realm=='Japanese':
        for i in range(n):
            t=i*TAU/n
            shape.ring(*polar(t,.75),.162,.025)
            shape.disc(*polar(t,.75),.043)
    else:
        for i in range(n):
            t=i*TAU/n
            shape.poly([polar(t,.668),polar(t+.208,.799),polar(t,.915),polar(t-.208,.799)])
            shape.poly([polar(t,.755),polar(t+.079,.799),polar(t,.84),polar(t-.079,.799)],True)
    ring=np.maximum(narrow(abs(r-.976)-.013,.037),narrow(shape.s,.016)*.86)
    ring+=.105*clamp(r**4)*(r<.96)
    ring*=clamp((1-r)*60)
    save('Ring',ring)
    q=Pen(xy)
    q.rays(n,.325,.969,.083)
    q.ring(0,0,.304,.026)
    q.star(0,0,.262,4,.17)
    save('Burst',narrow(q.s,.08))
    p=Pen(xy)
    if realm=='Greek':p.bolt(0,0,.927)
    elif realm=='Egyptian':p.poly([(-.41,-.51),(0,.997),(.41,-.51),(0,-.978)])
    elif realm=='Japanese':p.disc(.47,0,.94);p.s=np.maximum(p.s,np.hypot(x+.47,y)-.94)
    else:p.star(0,0,.955,4,.44)
    save('Spark',narrow(p.s,.136))
    q=Pen(xy)
    if realm=='Greek':
        q.line([(0,-.995),(.382,-.29),(-.229,-.414),(.27,.191),(-.259,.051),(0,.999)],
              [.027,.12,.114,.095,.111,.015])
        q.line([(.28,-.3),(.71,-.08),(.53,-.101),(.82,.35)],[.074,.045,.052,.004])
    elif realm=='Egyptian':
        for j in (-1,1):q.line([(.64*j,-.846),(0,.991)],[.08,.01])
        q.line([(0,-.999),(0,.999)],[.195,.034])
    elif realm=='Japanese':
        q.add(abs(abs(x)-.41*np.sin(y*2*pi))-.04)
        q.line([(0,-.995),(0,.998)],.052)
    else:
        for j in (-1,1):q.line([(0,-.998),(0,-.57),(.42*j,-.57),(.42*j,.1),(.22*j,.1),(.22*j,.6),(0,.6),(0,.998)],.093)
    save('Path',narrow(q.s,.058))
    save('Halo',np.exp(-r**2*6)*clamp(4-r*4))
def generate(g):
    config=UA/'Editor/Art/AbilityPreviews.json'
    spec={}
    if config.exists():
        spec={(r['god'],r['slot']):r for r in json.loads(config.read_text())['items']}
    for key in ([g] if g!='All' else [k for k in ROSTER if k not in CHAMPS]):
        realm,role=ROSTER[key]
        if key in CHAMPS:extras(realm)
        for i,slot in enumerate(SLOTS):
            shape=SHAPES[key][i]
            distance={'Support':7,'Mage':8,'Tank':2.5,'Assassin':2.5}[role] if i==0 else {'Line':12,'Area':3,'Ultimate':5,'Guard':1.05}[shape]
            spec[key,slot]=dict(god=key,realm=realm,role=role,slot=slot,ability=NAMES[key,slot],shape=shape,
                meters=distance,warning=([.19,.38,.45,.64][i]),accent=PALS[realm][2],light=PALS[realm][3],
                preview='Shape and timing are provisional. '+('Decorative aura only.' if shape=='Guard' else 'Size uses the class or type table.'))
            d,e=glyph(key,slot,field(128))
            mask(UNITY/'VFX'/realm/key/f'DE_{key}_{slot}_Seal.png',np.maximum(narrow(d,.055),narrow(e,.046)*.75))
    write_json(config,{'items':[spec[k] for k in NAMES if k in spec]})
    print('CONFIG',len(spec),flush=True)
