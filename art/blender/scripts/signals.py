"""Create original distance-field masks for Particle System materials and an editable preview map."""
from icons import *
# Values here are art previews. Slot shapes and timing never become combat inputs.
SHAPES={'Zeus':['Line','Line','Area','Ultimate'],
        'Ra':['Line','Line','Area','Ultimate'],
        'Amaterasu':['Line','Guard','Guard','Ultimate'],
        'Inti':['Line','Area','Area','Ultimate'],
        'Poseidon':['Sweep','Guard','Area','Ultimate'],
        'Ares':['Sweep','Line','Area','Ultimate'],
        'Athena':['Line','Guard','Area','Ultimate'],
        'Horus':['Sweep','Guard','Area','Ultimate'],
        'Neith':['Line','Area','Line','Ultimate'],
        'Anubis':['Line','Area','Line','Ultimate'],
        'Tsukuyomi':['Line','Area','Area','Ultimate'],
        'Raijin':['Sweep','Area','Guard','Ultimate'],
        'Susanoo':['Sweep','Line','Area','Ultimate'],
        'Viracocha':['Sweep','Guard','Area','Ultimate'],
        'Supay':['Sweep','Line','Area','Ultimate'],
        'Pachamama':['Line','Area','Area','Ultimate']}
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
    for key in ([g] if g!='All' else [k for k in ROSTER if k not in MVP]):
        realm,role=ROSTER[key]
        if key in MVP:extras(realm)
        else:field_mark(key)
        if 'Sweep' in SHAPES[key]:
            # A close-range fan cut into the floor. The near and far tips match the range.
            x,y=field(256)
            r=np.hypot(.66*x,(y+1)*.5)
            edge=np.maximum(abs(r-.94)-.032,abs(x)-.87)
            tip=np.maximum(abs(x)-.028,np.maximum(.32-y,y-1))
            inner=np.maximum(abs(r-.76)-.013,abs(x)-.73)
            fan=np.maximum(np.minimum(np.minimum(edge,inner),tip),abs(x)-.96*(y+1))
            mask(UNITY/'VFX'/realm/'Marks'/f'DE_{realm}_Sweep.png',narrow(fan,.08))
        for i,slot in enumerate(SLOTS):
            shape=SHAPES[key][i]
            distance={'Support':7,'Mage':8,'Tank':2.5,'Assassin':2.5}[role] if i==0 else {'Line':12,'Area':3,'Ultimate':5,'Guard':1.05}[shape]
            spec[key,slot]=dict(god=key,realm=realm,role=role,slot=slot,ability=NAMES[key,slot],shape=shape,
                meters=distance,warning=([.19,.38,.45,.64][i]),accent=PALS[realm][2],light='FFE18E' if key=='Inti' else PALS[realm][3],
                preview='Shape and timing are provisional. '+('Decorative aura only.' if shape=='Guard' else 'Size uses the class or type table.'))
            d,e=glyph(key,slot,field(128))
            mask(UNITY/'VFX'/realm/key/f'DE_{key}_{slot}_Seal.png',np.maximum(narrow(d,.055),narrow(e,.046)*.75))
    write_json(config,{'items':[spec[k] for k in NAMES if k in spec]})
    print('CONFIG',len(spec),flush=True)

# A rotating field leaves the middle open for the cast symbol. It replaces the generic
# inner burst on the extended roster without requiring an additional particle.
def field_mark(g):
    pen=Pen(field(256))
    x,y=pen.x,pen.y
    r=np.hypot(x,y);a=np.arctan2(y,x)
    if g=='Poseidon':
        for i in range(4):
            t=i*pi/2
            pen.arc(*polar(t,.475),.384,t-.476,2.022,.087)
            pen.disc(*polar(t+.71,.68),.084)
        pen.add(abs(r-.474-.083*np.sin(4*a))-.017)
    elif g=='Ares':
        for i in range(8):
            t=i*pi/4
            pen.poly([polar(t,.31),polar(t+.39,.71),polar(t+.49,.93),polar(t+.43,.472)])
    elif g=='Athena':
        for i in range(8):
            t=i*pi/4
            pen.star(*polar(t,.673),.262,4,.387,t)
        pen.ring(0,0,.567,.029)
    elif g=='Horus':
        wings(pen,0,.19,1.157);wings(pen,0,-.246,.753)
        for i in [-1,1]:pen.arc(0,0,.822,pi*(.33+i*.5),1.06,.039)
    elif g=='Neith':
        for i in range(12):
            t=i*pi/6
            pen.line([polar(t,.308),polar(t+.623,.932)],[.061,.013])
            pen.line([polar(t,.308),polar(t-.623,.932)],[.061,.013])
    elif g=='Anubis':
        for i in range(4):
            t=i*pi/2
            pen.ring(*polar(t,.625),.237,.068)
            pen.line([polar(t,.17),polar(t,.389)],.064)
            pen.line([polar(t-.445,.389),polar(t+.445,.389)],.065)
    elif g=='Tsukuyomi':
        for i in range(3):
            t=i*TAU/3
            pen.disc(*polar(t,.563),.364).disc(*polar(t+.148,.43),.341,True)
            pen.star(*polar(t+1.13,.677),.18)
    elif g=='Raijin':
        for i in range(7):
            t=i*TAU/7
            pen.bolt(*polar(t,.61),.37,t-pi*.5)
        pen.ring(0,0,.368,.034)
    elif g=='Susanoo':
        pen.add(np.maximum(abs(np.sin(a*2+r*5))-.22,.395-r))
        pen.add(np.maximum(abs(np.sin(a*2+r*5-.382))-.066,.289-r))
    elif g=='Viracocha':
        for i in range(4):
            t=i*pi/2
            pen.line([polar(t,.919),polar(t+.313,.631),polar(t+.495,.738),
                      polar(t+.74,.53),polar(t+1.083,.658),polar(t+pi/2,.919)],.077)
    elif g=='Supay':
        for i in range(4):
            t=i*pi/2
            for v in (.595,.808):pen.line([polar(t-.62,v),polar(t,v*.53),polar(t+.62,v)],[.011,.126,.011])
    elif g=='Pachamama':
        for i in range(9):
            t=i*TAU/9
            leaf(pen,*polar(t,.27),t-pi/2+.54,.912)
    else:raise ValueError(g)
    realm=ROSTER[g][0]
    mask(UNITY/'VFX'/realm/g/f'DE_{g}_Field.png',narrow(pen.s,.067)*clamp(16*(.983-r)))
