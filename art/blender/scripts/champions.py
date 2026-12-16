"""Original character geometry. All dimensions in meters, facing -Y in Blender."""
from motion import *
from roster import regalia_extra,head_extra,wardrobe,expression
WOMEN={'Amaterasu','Athena','Neith','Pachamama'}
def body(m,g):
    female=g in WOMEN; big=g=='Zeus';bird=g=='Ra'
    waist=.178 if female else .205
    chest=.282 if female else .319 if big else .292
    if g not in MVP:
        if ROSTER[g][1]=='Tank':chest=.337;waist=.218
        if ROSTER[g][1]=='Assassin':chest=.27;waist=.174
    chest_color='ivory' if female else 'cloth' if big or g=='Inti' else 'ink'
    h='Hips';u='UpperChest';c='Chest';sp='Spine'
    m.stack([(1.00,.218,.137,0,0,h),(1.09,.223,.151,0,0,h),(1.17,waist,.135,0,0,duo(h,sp,.53)),
       (1.265,waist+.011,.143,0,0,sp),(1.36,waist+.043,.157,-.002,0,duo(sp,c,.8)),
       (1.49,chest-.014,.184,-.013,0,duo(c,u,.4)),(1.59,chest,.189,-.006,0,u),
       (1.65,chest-.016,.153,.003,0,u),(1.703,.148,.118,.007,0,u)],
       ['ink','ink',chest_color,chest_color,chest_color,chest_color,chest_color,chest_color],h,18)
    m.stack([(1.637,.107,.101,0,0,u),(1.73,.095,.094,0,0,'Neck'),(1.844,.083,.09,-.015,0,'Head')],'skin','Neck')
    # Wide belt, jeweled clasp, layered hip guards.
    m.stack([(1.059,.232,.16),(1.08,.233,.161),(1.122,.222,.154),(1.151,.208,.152)],['gold','trim','edge'],h,16)
    m.orb((0,-.166,1.109),(.082,.033,.066),'gold',h,8,4,smooth=False)
    m.orb((0,-.192,1.109),(.05,.021,.046),'gem',h,6,4,smooth=False)
    m.stack([(.974,.254,.162),(1.026,.24,.158),(1.089,.222,.145)],['ink','cloth'],h,18)
    for s,l in SIDES:
        a=l+'UpperLeg';b=l+'LowerLeg';f=l+'Foot';t=l+'Toes'
        x=s*.142
        m.stack([(.49,.076,.082,-.032,x,b),(.56,.083,.093,-.044,x,duo(b,a,.55)),
            (.647,.093,.096,-.035,x,a),(.782,.114,.124,-.005,x,a),(.936,.12,.136,0,x,a),
            (1.025,.104,.11,0,x,duo(h,a,.64))], 'skin' if big else 'ink',a,12)
        # A split hem is bound to each thigh so the cloth travels with the stride.
        length=.55 if (female or g=='Tsukuyomi') and g!='Neith' else .706 if big else .755
        m.stack([(length,.124 if female else .141,.173,-.024,x),(length+.018,.124 if female else .141,.175,-.023,x),
                 (length+.082,.126 if female else .14,.169,-.017,x),(.972,.133,.155,0,x),(1.033,.123,.149,0,x,duo(h,a,.6))],
                ['gold','trim2' if female or bird else 'trim','cloth','ink'],a,12,False)
        for side in (-1,1):
            m.sweep([(x+side*.047,-.153,.967),(x+side*.071,-.179,length+.018)],[.008,.006],'edge',a,5)
        # Pointed front panels and brass tabs break the hem into long planes.
        def tab(width,y,drop,k):
            offset=s*.021 if female else 0
            m.panel([(x+offset-width,y+.032,1.022),(x+offset+width,y+.032,1.022),
                     (x+.88*width,y,length+.037),(x,y-.009,length-drop),
                     (x-.88*width,y,length+.037)],k,a,.012)
        tab(.095 if female else .088,-.199,.058,'gold')
        tab(.084 if female else .077,-.204,.042,'ink' if big else 'ivory' if female else 'cloth')
        m.panel([(x,-.199,.934),(x+.033,-.204,.861),(x,-.218,length+.032),
                 (x-.033,-.204,.861)],'cloth' if female else 'edge',a,.01)
        m.orb((x,-.21,.864),(.019,.013,.037),'gem',a,6,3,smooth=False)
        m.stack([(.087,.059,.066,.001,x,f),(.169,.062,.073,.004,x,b),
          (.238,.068,.066,.004,x,b),(.38,.084,.099,-.004,x,b),(.469,.081,.088,-.023,x,b),
          (.53,.078,.082,-.037,x,b),(.584,.075,.08,-.041,x,duo(b,a,.48))],
          ['leather','gold','ivory' if female else 'ink','cloth' if female else 'ink','trim','gold'],b,10)
        m.panel([(x-.062,-.121,.49),(x,-.146,.54),(x+.062,-.121,.49),(x+.036,-.083,.234),(x,-.085,.182),(x-.036,-.083,.234)],'gold' if big else 'cloth',b,.016)
        m.panel([(x,-.15,.509),(x+.035,-.135,.465),(x,-.098,.243),(x-.035,-.135,.465)],'ink' if big else 'gem',b,.011)
        # Heel, instep, toe and flat sole.
        m.stack([(0,.088,.17,-.087,x),(.028,.091,.175,-.088,x),(.063,.087,.17,-.084,x),
                 (.105,.083,.146,-.064,x),(.143,.068,.088,-.008,x)],['leather','gold','ink','leather'],f,12)
        m.stack([(.139,.071,.09,-.005,x),(.158,.072,.09,-.005,x)],'edge',b,10)
        # Contoured sleeves and forearms. The elbow ring shares both bones.
        a=l+'UpperArm';b=l+'LowerArm';f=l+'Hand'
        def arm(rows,cs,n=12,smooth=True):
            m.loft([((s*xx,0,1.64),Y*ry,Z*(s*rz),bone) for xx,ry,rz,bone in rows],cs,n,smooth)
        arm([(.216,.111,.099,u),(.301,.13,.134,duo(u,a,.56)),(.357,.134,.127,a),(.428,.112,.116,a),
            (.51,.107,.116,a),(.598,.089,.093,a),(.655,.076,.083,duo(a,b,.53)),(.727,.09,.092,b),
            (.825,.079,.074,b),(.959,.054,.055,b)],('skin' if big or bird or g=='Inti' else 'cloth'))
        if g=='Inti':
            arm([(.298,.144,.136,a),(.418,.13,.144,a),(.54,.127,.155,a),(.574,.131,.159,a),(.586,.132,.16,a)],
                ['cloth','ivory' if female else 'cloth','trim','edge'],12,False)
        elif not female:
            arm([(.442,.114,.124,a),(.455,.115,.123,a),(.497,.112,.123,a),(.509,.112,.121,a)],['gold','ink','gold'])
        arm([(.694,.093,.096,b),(.722,.1,.105,b),(.752,.099,.108,b),(.868,.083,.086,b),(.919,.069,.072,b),(.944,.068,.066,b)],
              ['edge','gold','ink','trim','gold'],10,False)
        m.orb((s*.807,-.093,1.64),(.066,.021,.041),'gold',b,6,3,smooth=False)
        m.orb((s*.807,-.109,1.64),(.035,.013,.025),'gem',b,6,3,smooth=False)
        # Closed casting hand, four knuckle arcs and an opposed thumb.
        arm([(.934,.047,.047,b),(.981,.056,.067,f),(1.042,.062,.078,f),(1.095,.05,.069,f)],'skin',9)
        for j in range(4):
            z=1.64+(j-1.5)*.033
            m.sweep([(s*1.043,-.007,z),(s*(1.11-.007*abs(j-2)),-.028,z),(s*1.091,-.061,z),(s*1.062,-.072,z)],
                    [.022,.022,.019,.013],'skin',f,6,True,Z)
        m.sweep([(s*.986,-.03,1.688),(s*1.008,-.076,1.68),(s*1.055,-.087,1.658)],
                [.031,.029,.02],'skin',f,7)
    # Cloth falls down the back from the yoke. The deep fold is cut on the centerline.
    for s in (-1,1):
        centers=[(.16,.262,.835),(.16,.261,.862),(.158,.252,.935),(.136,.171,1.32),(.119,.166,1.566),(.112,.119,1.664)]
        rings=[]
        for j,(x,y,z) in enumerate(centers):
            bone=[h,h,h,c,u,u][j]
            rings.append(((s*x,y,z),X*[.164,.165,.164,.148,.13,.108][j],Y*.045,bone))
        m.loft(rings,['edge','trim','ink' if big else 'cloth','ink','gold'],10,False)
        # An embroidered spine on the mantle.
        m.sweep([(s*.078,.301,.932),(s*.098,.218,1.321),(s*.084,.217,1.551)],
                [.011,.008,.014],'gold',u,6,True,X,[h,c,u])
        m.panel([(s*.095,.237,1.48),(s*.151,.239,1.415),(s*.096,.241,1.31),(s*.045,.238,1.414)],
                'gold',c,.014,-Y)
    if big:zeus_body(m)
    else:regalia(m,g)
def zeus_body(m):
    u='UpperChest'
    # Asymmetric marble-white wrap. The folds turn outward as they span the breast.
    for i in range(3):
        pts=[(-.199,-.094,1.231+.032*i),(-.066,-.18-.006*i,1.306+.043*i),
             (.091,-.211-.007*i,1.414+.058*i),(.211,-.157-.009*i,1.529+.055*i),(.257,-.067,1.67+.032*i),(.28,.053,1.71)]
        m.sweep(pts,[(.054,.029),(.064,.039),(.064,.036),(.074,.046),(.071,.058),(.068,.041)],
            'ivory' if i!=2 else 'gold',u,9,True,Z,['Spine','Chest','Chest',u,u,u])
    m.sweep([(-.188,-.143,1.304),(-.074,-.234,1.394),(.08,-.27,1.526),(.184,-.236,1.61)],
           [.01,.016,.02,.012],'edge',u,7,True,Z,['Spine','Chest','Chest',u])
    for s in (-1,1):
        arm=('Right' if s<0 else 'Left')+'UpperArm'
        m.stack([(1.59,.162,.168,.005,s*.327,arm),(1.62,.187,.181,.005,s*.326,arm),
            (1.7,.167,.179,0,s*.309,duo(arm,u,.56)),(1.775,.109,.124,.007,s*.297,u),
            (1.795,.081,.091,.012,s*.275,u)],['gold','trim','gold','edge'],u,10,False)
        m.orb((s*.276,-.165,1.656),(.079,.037,.079),'edge',u,10,4,smooth=False)
        m.orb((s*.276,-.195,1.656),(.057,.024,.057),'ink',u,8,4,smooth=False)
        m.orb((s*.276,-.216,1.656),(.036,.017,.038),'light',u,6,3,smooth=False)
    # Forked thunder emblem, inset in electrum. Sign follows the casting hand.
    for s in (1,-1):
        for k,scale,y in [('gold',1.,-.077),('light',.64,-.094)]:
            pts=[(-1.047+x*s*scale,y,1.64+z*s) for x,z in
                [(-.033,.052),(.03,.054),(.115,.22),(.01,.194),(.088,.513),(-.121,.131),(-.017,.153)]]
            m.panel(pts,k,'Sign',.034 if k=='gold' else .012)
    m.bar((-1.045,-.049,1.537),(-1.045,-.049,1.743),.033,'gold','Sign')
    for z in (1.536,1.744):m.hoop((-1.045,-.049,z),.042,.013,'edge','Sign',12,5,Z)
def face(m,g):
    if g=='Ra':return falcon(m)
    if g=='Horus':return falcon(m,True)
    if g=='Anubis':return head_extra(m,g)
    w='Head';female=g in WOMEN;mask=g=='Inti';skin='gold' if mask else 'skin'
    m.stack([(1.781,.049,.05,-.084),(1.812,.088,.092,-.048),(1.873,.124,.12,-.029),
             (1.935,.139,.143,-.017),(1.987,.135,.139,-.014),(2.051,.12,.13,-.006),
             (2.099,.097,.106,-.007),(2.127,.044,.053,-.016)],skin,w,16,not mask)
    for s in (-1,1):
        x=s*.057
        m.orb((s*.136,-.01,1.897),(.027,.031,.049),skin,w,8,4)
        # Almond lids. The socket, iris and brow follow the head's curvature.
        R=rot(0,s*-6,s*22)
        m.orb((x,-.148,1.938),(.043,.009,.015),'black',w,10,4,R)
        m.orb((x,-.151,1.937),(.038,.01,.0105),'ivory' if not mask else 'light',w,10,4,R)
        m.orb((s*.053,-.16,1.937),(.013,.006,.011),'black' if female else 'ink' if not mask else 'black',w,8,5,R)
        m.orb((s*.053,-.164,1.938),(.007,.004,.008),'gold' if female else 'light',w,8,4,R)
        m.orb((s*.052-.003,-.168,1.942),.0027,'ivory',w,5,3)
        m.sweep([(s*.017,-.164,1.972 if female else 1.96),(x,-.157,1.974),(s*.091,-.14,1.978),(s*.119,-.109,1.968)],
             [.007 if female else .013,.01 if female else .019,.008 if female else .016,.002],
             'black' if female else 'copper' if mask else 'hair',w,6,True,Z)
    tip=-.183 if female else -.206
    m.stack([(1.872,.016,.016,-.158),(1.886,.028,.025,tip+.024),(1.913,.018,.019,-.16),(1.963,.012,.015,-.151)],skin,w,7,False)
    m.sweep([(-.043,-.138,1.847),(-.015,-.153,1.852),(0,-.156,1.85),(.015,-.153,1.852),(.043,-.138,1.847)],
          [.003,.007,.006,.007,.003],'copper' if mask else 'lips',w,6)
    m.orb((0,-.148,1.84),(.034,.009,.006),'copper' if mask else 'lips',w,8,3)
    m.orb((0,.026,2.001),(.154,.161,.154),'hair',w,14,8)
    if g=='Zeus':zeus_head(m)
    elif g in MVP:headdress(m,g)
    else:head_extra(m,g)
def zeus_head(m):
    w='Head'
    # Wind-swept clumps. Vary radius and hue so they read as curls in profile.
    for j in range(-4,5):
        x=j*.035
        m.sweep([(x*.6,.07,2.1),(x,.138,2.016),(x,.149,1.912),
                 (x*.94,.139,1.877-.012*(4-abs(j))),(x*1.23,.165,1.799-.015*(4-abs(j)))],
                 [.032,.059,.049,.042,.009],'hair',w,8,True,X)
    for j in range(-3,4):
        x=j*.038;h=2.103-.013*abs(j)+.017*cos(j*2)
        m.sweep([(x,-.129,2.01-.009*abs(j)),(x+.023,-.149,h-.053),(x+.021,-.091,h+.015),
                 (x*1.15-.015,-.016,h+.054),(x*1.23-.01,.054,h+.027)],
                [.022,.043,.049,.039,.006],'hair' if j%3 else 'ivory',w,7,True,X)
    for s in (-1,1):
        for j in range(3):
            m.sweep([(s*.004,-.148,2.028+.038*j),(s*.067,-.159+.016*j,2.06+.034*j),
                (s*.132,-.123+.013*j,2.055+.029*j),(s*.173,-.022,2.023+.03*j),
                (s*.172,.051,2.042+.017*j)], [.018,.031,.039,.03,.004],
                'hair' if j!=1 else 'ivory',w,8,True,Z)
        for j in range(5):
            x=s*(.119+.029*sin(.7*j));y=-.085+j*.051;z=2.028-.015*j
            m.sweep([(x*.75,y,z+.056),(x,y,z),(x*1.09,y+.012,z-.074),
                     (x,y+.067,z-.151),(x*1.22,y+.114,z-.211)],
                    [.026,.049,.044,.037,.004],'hair',w,7,True,X)
        for j in range(4):
            x=s*(.018+.031*j);z=1.801+.031*j
            m.sweep([(x,-.108+.012*j,z+.043),(x,-.142+.012*j,z),
                     (x*.97,-.183+.013*j,z-.066),(x*.73,-.19+.006*j,z-.113),(x*.72,-.224,z-.153)],
                    [.03,.042,.042,.028,.005],'hair' if j%2==0 else 'ivory',w,8,True,X)
        m.sweep([(s*.003,-.171,1.865),(s*.035,-.184,1.864),(s*.062,-.173,1.843),
                 (s*.095,-.171,1.827),(s*.121,-.154,1.852)],[.011,.022,.022,.014,.003],'ivory',w,7)
        for i in range(5):
            t=(i+.62)*.39;p=V((s*.189*sin(t),-.194*cos(t)-.018,2.00+.014*i))
            m.orb(p,(.024,.014,.048),'gold',w,6,4,rot(-27,s*(46-i*6),s*49),False)
    m.orb((0,-.187,2.021),(.024,.014,.034),'light',w,6,3,smooth=False)

def regalia(m,g):
    if g=='Ra':ra_body(m)
    elif g=='Amaterasu':dawn_body(m)
    elif g=='Inti':inti_body(m)
    else:regalia_extra(m,g)

def ra_body(m):
    u='UpperChest'
    # A broad faience collar with overlapping strands. Each row is an open arc.
    for j,k in enumerate(['gold','cloth','edge','gem','cloth','gold']):
        rx=.148+j*.034
        pts=[]
        for i in range(21):
            t=(i/20-.5)*pi
            pts.append((sin(t)*rx,-.018-cos(t)*(.139+j*.013),1.703-.012*j-(.038+.027*j)*cos(t)**2))
        m.sweep(pts,(.019,.021),k,u,7,True,Z)
    for s in (-1,1):
        for j in range(5):
            x=.055+.047*j
            z=1.401+.0074*(j+1)**2
            m.panel([(x*s,-.225+.014*j,z+.087),((x+.018)*s,-.215+.016*j,z+.033),
                     ((x+.018)*s,-.231+.018*j,z-.037),(x*s,-.227+.012*j,z-.077),
                     ((x-.021)*s,-.229+.012*j,z+.006)],'gold' if j%2==0 else 'gem',u,.017)
        # Tiered shoulder feathers form a silhouette beyond the upper arms.
        arm=('Left' if s>0 else 'Right')+'UpperArm'
        for i in range(3):
            x=s*(.326+.036*i);z=1.64-.018*i
            m.orb((x,.002,z),(.103,.161,.147-.008*i),['gold','ink','cloth'][i],arm,10,5,rot(0,s*16),False)
            m.orb((x,-.145,z+.01),(.029,.023,.079-.012*i),'edge',arm,6,4,rot(0,s*12),False)
        for j in (0,1):
            m.sweep([(s*(.086+j*.086),-.226,1.397+.074*j),(s*(.075+j*.075),-.152,1.24),(s*(.035+j*.084),-.15,1.14)],
                [.015,.009,.012],'gold' if not j else 'gem',u,6,True,X,[u,'Spine','Hips'])
    m.orb((0,-.221,1.486),(.085,.035,.086),'edge',u,14,5)
    m.orb((0,-.254,1.486),(.06,.018,.062),'gem',u,14,5)
    w='Sign';x=-1.045
    m.bar((x,-.052,1.408),(x,-.052,1.875),.027,'gold',w,10)
    m.hoop((x,-.052,1.998),.12,.027,'gold',w,20,7)
    m.hoop((x,-.052,1.998),.084,.009,'light',w,20,5)
    m.bar((x-.145,-.048,1.858),(x+.145,-.048,1.858),.028,'edge',w,8)
    m.orb((x,-.085,1.859),(.047,.02,.047),'gem',w,8,4,smooth=False)
    m.orb((x,-.051,1.413),(.046,.046,.087),'gem',w,7,4,smooth=False)
def falcon(m,king=False):
    w='Head'
    m.stack([(1.77,.079,.089,-.02),(1.823,.136,.126,-.028),(1.945,.156,.15,-.031),
             (2.024,.147,.132,-.022),(2.087,.092,.096),(2.108,.062,.079)],'ivory' if king else 'ink',w,16)
    # The hooked bill, dark cutting edge, eyebrow rims, tear marks and neck stripes.
    m.sweep([(0,-.115,1.948),(0,-.182,1.941),(0,-.246,1.909),(0,-.275,1.855),(0,-.251,1.818)],
       [(.084,.054),(.082,.062),(.055,.047),(.032,.028),(.004,.005)],['copper','ink','black','black'] if king else ['edge','gold','gold','copper'],w,12,True,X)
    m.sweep([(0,-.125,1.862),(0,-.207,1.861),(0,-.246,1.86)],[.058,.034,.019],'leather',w,8,True,X)
    for s in (-1,1):
        for i in range(5):
            m.sweep([(s*.08,-.014+i*.028,2.082-i*.005),(s*.134,.023+i*.028,1.974-i*.007),
                (s*.149,.055+i*.024,1.837-i*.014),(s*.226,.11+i*.025,1.705-i*.012)],
                [(.035,.054),(.04,.07),(.037,.065),(.009,.013)],'cloth' if i%2==0 else 'gold',w,8,True,Y)
        for z,r,k in [(1.849,.04,'ivory'),(1.826,.023,'gold'),(1.797,.028,'cloth')]:
            m.sweep([(s*.039,-.149,z+.013),(s*.1,-.127,z),(s*.136,-.083,z+.032),(s*.162,-.016,z+.049)],
                [.026,r,.024,.014],k,w,7,True,Z)
        m.panel([(s*.053,-.176,1.92),(s*.124,-.136,1.947),(s*.097,-.154,1.881),
                 (s*.133,-.113,1.804),(s*.078,-.146,1.84)],'black',w,.022)
        R=rot(0,s*-16,s*35)
        m.orb((s*.09,-.163,1.954),(.063,.026,.039),'gold',w,12,5,R)
        m.orb((s*.088,-.181,1.954),(.049,.021,.028),'black',w,10,5,R)
        m.orb((s*.081,-.202,1.952),(.029,.017,.019),'light',w,10,5,R)
        m.orb((s*.077,-.216,1.953),(.009,.007,.016),'black',w,7,4,R)
        m.sweep([(s*.014,-.179,1.972),(s*.085,-.169,1.992),(s*.156,-.091,2.025),
                 (s*.195,.038,2.052)],[.018,.029,.029,.006],'gold',w,8,True,Z)
    for s in (-1,1):
        for j in range(3):
            m.sweep([(s*(.041+j*.036),.079,2.04),(s*(.029+j*.043),.146,1.934),
                (s*(.025+j*.049),.169,1.776),(s*(.023+j*.062),.154,1.651)],
                [.05,.041,.038,.018],'ink' if j!=1 else 'gold',w,8)
    m.stack([(2.035,.148,.138,-.009),(2.058,.147,.139,-.01),(2.099,.115,.114,-.009),
             (2.124,.092,.094,-.005)],['gold','trim','edge'],w,16)
    if king:return head_extra(m,'Horus')
    # Solar disc in a double rim. A raised central crest leans forward.
    m.orb((0,.005,2.283),(.204,.037,.204),'gem',w,28,7)
    m.hoop((0,0,2.283),.211,.022,'gold',w,32,8)
    m.hoop((0,-.026,2.283),.171,.009,'edge',w,28,6)
    m.orb((0,-.033,2.283),(.11,.016,.11),'copper',w,22,5)
    m.orb((0,-.045,2.283),(.093,.018,.093),'gem',w,22,5)
    m.sweep([(0,-.125,2.031),(0,-.14,2.084),(0,-.131,2.172),(0,-.154,2.206),(0,-.186,2.198)],
        [.018,.019,.036,.026,.015],'gold',w,9,True,X)
    m.orb((0,-.167,2.157),(.019,.013,.029),'cloth',w,8,4)

def headdress(m,g):
    if g=='Inti':return rays(m)
    w='Head'
    # Lacquer-dark parted locks, hairpins and a rising sun comb.
    for i in range(-3,4):
        x=i*.032
        m.sweep([(x*.69,.064,2.061),(x,.126,1.958),(x,.142,1.846),
                 (x*.97,.14,1.789),(x*.68,.167,1.728)],
                [.051,.053,.051,.044,.02],'hair',w,8,True,X)
    for s in (-1,1):
        for j in range(3):
            x=s*(.124+.014*j)
            m.sweep([(s*.038,.022,2.109),(s*.116,-.034*j,2.068),(x,-.056*j,1.973),
               (x,-.049*j+.02,1.834),(x*1.15,-.027*j+.068,1.768),(x*1.28,.089,1.688)],
               [.043,.054,.04,.03,.028,.005],'hair',w,8,True,X)
        m.sweep([(s*.011,-.114,2.084),(s*.053,-.129,2.064),(s*.108,-.119,2.021),
                 (s*.136,-.118,1.945)], [.029,.037,.032,.004],'hair',w,9,True,Z)
        m.orb((s*.147,-.068,1.863),(.015,.016,.044),'gold',w,8,4)
        m.orb((s*.147,-.073,1.817),(.016,.017,.023),'gem',w,7,4)
        m.bar((s*.037,.058,2.10),(s*.276,.032,2.146),.008,'edge',w,6)
        for i in range(5):
            t=i*TAU/5
            m.orb((s*(.206+.037*cos(t)),-.032,2.121+.037*sin(t)),(.02,.012,.035),'gem',w,6,3,rot(0,90-math.degrees(t)))
        m.orb((s*.206,-.046,2.121),.018,'edge',w,7,3)
        for j in range(2):
            x=s*(.224+j*.024)
            m.bar((x,.013,2.117),(x,.013,1.963+j*.048),.0048,'gold',w,5)
            m.orb((x,.013,1.958+j*.048),(.012,.013,.03),'edge',w,5,3,smooth=False)
    m.orb((0,.068,2.175),(.105,.096,.092),'hair',w,14,7)
    m.hoop((0,.062,2.122),.095,.014,'gold',w,16,6,Z)
    m.stack([(2.041,.145,.161,.003),(2.064,.14,.158,.003),(2.077,.129,.153,.003)],
            ['gold','edge'],w,18)
    for i in range(-4,5):
        t=i*.295
        m.panel([(sin(t-.168)*.082,-.093,2.089+cos(t-.168)*.07),
             (sin(t)*.185,-.087,2.077+cos(t)*(.227 if i%2==0 else .201)),
             (sin(t+.168)*.082,-.093,2.089+cos(t+.168)*.07)],'gold' if i%2==0 else 'edge',w,.017)
    m.orb((0,-.128,2.128),(.093,.03,.093),'gold',w,16,5)
    m.orb((0,-.154,2.128),(.071,.021,.071),'cloth',w,16,5)
    m.orb((0,-.169,2.123),(.041,.014,.041),'gem',w,14,4)
    m.orb((0,-.162,2.003),(.012,.012,.026),'gold',w,6,3,smooth=False)

def dawn_body(m):
    u='UpperChest';h='Hips'
    # Layered court collar and crossover fronts.
    for s in (-1,1):
        arm=('Left' if s>0 else 'Right')+'UpperArm'
        for j in range(2):
            m.sweep([(s*(.093+.034*j),.025,1.718),(s*(.161+.034*j),-.108,1.687),
                (s*(.079+.033*j),-.202-.008*s,1.562),(-s*(.077-.018*j),-.211-.01*s,1.399),
                (-s*.156,-.128,1.287)],[(.019,.026),(.031,.03),(.034,.021),(.028,.019),(.017,.018)],
                 'cloth' if j==0 else 'gold',u,8,True,X,[u,u,u,'Chest','Spine'])
        # Bell sleeves over an ivory lining. Hand stays uncovered for casting.
        m.loft([((s*x,0,1.64),Y*y,Z*(s*z),arm) for x,y,z in
            [(.28,.134,.123),(.368,.144,.149),(.501,.176,.182),(.542,.184,.195),(.585,.192,.198),(.602,.193,.193)]],
            ['ivory','cloth','ivory','trim','gold'],14,True)
        m.sweep([(s*.14,.061,1.68),(s*.249,.08,1.706),(s*.342,.074,1.683)],
            [.026,.05,.028],'gem',u,8)
        # Pleated outer panels on the same bone as the matching thigh.
        thigh=('Left' if s>0 else 'Right')+'UpperLeg'
        for i in range(4):
            top=s*(.18+.025*i);end=s*(.207+.039*i)
            y=-.18+.064*i
            m.panel([(top,y+.021,1.016),(top+s*.03,y+.014,1.002),(end+s*.023,y-.018,.544-.011*i),
                (end,y-.011,.469-.016*i),(end-s*.035,y-.028,.536)],'cloth' if i%2==0 else 'gem',thigh,.027)
            m.bar((end-s*.029,y-.033,.537),(end+s*.021,y-.023,.554),.008,'gold',thigh,6)
        m.panel([(s*.023,.269,1.217),(s*.209,.233,1.362),(s*.218,.253,1.177),(s*.024,.275,1.142)],'cloth',h,.033,-Y)
        m.sweep([(s*.021,.294,1.204),(s*.191,.272,1.316),(s*.202,.281,1.18),(s*.03,.299,1.176)],.009,'gold',h,6)
        m.panel([(0,.312,1.202),(s*.065,.31,1.163),(s*.158,.325,.835),(s*.102,.326,.888),(s*.048,.325,.828)],'ink',h,.017,-Y)
    m.orb((0,.313,1.204),(.049,.021,.047),'edge',h,8,3,smooth=False)
    m.stack([(1.113,.221,.161),(1.156,.211,.161),(1.246,.21,.156),(1.266,.208,.156)],
            ['edge','trim','gold'],h,16)
    m.orb((0,-.16,1.192),(.084,.045,.056),'cloth',h,12,4)
    m.orb((0,-.201,1.19),(.032,.013,.034),'edge',h,10,4)
    # Mirror surface is a stylized reflection, with an original petal border.
    sign='Sign';p=V((-1.045,-.059,1.946))
    m.bar((-1.045,-.049,1.462),(-1.045,-.049,1.831),.022,'gold',sign,9)
    m.orb(p,(.15,.024,.15),'light',sign,22,6)
    m.hoop(p,.157,.024,'gold',sign,26,6)
    m.hoop(p-Y*.019,.128,.007,'gem',sign,22,5)
    for j in range(8):
        t=TAU*j/8
        m.orb(p+V((.169*sin(t),-.013,.169*cos(t))),(.017,.015,.039),'gem',sign,6,3,rot(0,j*45),False)
    m.orb((-1.045,-.05,1.45),(.021,.021,.066),'cloth',sign,7,4)

def rays(m):
    w='Head'
    # A beaten gold mask is surrounded by alternating long and short stepped rays.
    # Each has a square tip inset with a small lozenge, centered on the brow.
    m.orb((0,.064,1.97),(.212,.062,.205),'gold',w,18,7,smooth=False)
    m.hoop((0,.079,1.971),.188,.019,'light',w,20,5)
    for j in range(-5,6):
        a=j*pi/10
        d=V((sin(a),0,cos(a)));normal=V((cos(a),0,-sin(a)))
        center=V((0,.014,1.98))
        r=.365 if j%2==0 else .296
        def tab(k,dep,z,dw,dh):
            m.panel([center+d*zz+normal*xx+Y*dep for xx,zz in
              [(-dw,z-dh),(dw,z-dh),(dw,z+dh),(-dw,z+dh)]],k,w,.016)
        m.panel([center+d*zz+normal*xx for xx,zz in
            [(-.024,.162),(.024,.162),(.024,r-.071),(.044,r-.071),(.044,r-.027),
             (.021,r-.027),(.021,r),(-.021,r),(-.021,r-.027),(-.044,r-.027),(-.044,r-.071),(-.024,r-.071)]],
            'gold' if j%2==0 else 'edge',w,.039)
        tab('copper',-.011,(r+.127)*.5,.011,(r-.223)*.5)
        tab('light' if j%2==0 else 'cloth',-.015,r-.052,.024,.016)
    m.orb((0,.107,1.919),(.127,.061,.183),'hair',w,12,7)
    for i in range(-2,3):
        m.sweep([(i*.039,.14,2.02),(i*.042,.166,1.951),(i*.04,.161,1.794),(i*.048,.15,1.725)],
               [.025,.026,.024,.016],'hair',w,6)
    m.stack([(2.057,.143,.156,-.003),(2.104,.121,.139,-.012),(2.135,.088,.104,-.006),
             (2.159,.036,.056)],['gold','copper','gold'],w,15,False)
    m.stack([(1.992,.159,.166,-.006),(2.015,.161,.17,-.006),(2.066,.153,.158,-.006),
              (2.079,.148,.156,-.005)],['edge','trim','gold'],w,18)
    for s in (-1,1):
        m.orb((s*.144,-.055,1.869),(.054,.036,.075),'copper',w,10,5)
        m.orb((s*.15,-.084,1.873),(.05,.017,.055),'gold',w,10,4)
        m.orb((s*.15,-.101,1.874),(.031,.009,.037),'light',w,8,4,smooth=False)
        for j in range(3):
            m.sweep([(s*(.08+.022*j),.052,1.991),(s*(.09+.023*j),.094,1.874),
                     (s*(.102+.031*j),.112,1.769),(s*(.121+.036*j),.091,1.695)],
                     [.05,.049,.046,.032],'hair' if j!=1 else 'cloth',w,7)
        m.sweep([(s*.05,-.146,1.911),(s*.091,-.128,1.906),(s*.102,-.119,1.873)],
            [.007,.011,.006],'copper',w,5)
    m.panel([(0,-.182,2.107),(-.051,-.182,2.043),(0,-.182,1.978),(.051,-.182,2.043)],'edge',w,.013)
    m.orb((0,-.187,2.043),(.029,.018,.037),'light',w,6,3,smooth=False)
def inti_body(m):
    h='Hips';u='UpperChest'
    m.stack([(1.635,.178,.158),(1.657,.183,.157),(1.721,.146,.126),(1.741,.122,.118)],['gold','trim2','edge'],u,14)
    for s in (-1,1):
        a=('Left' if s>0 else 'Right')+'UpperArm'
        # Woven mantle and contrasting ceremonial border.
        for j in range(3):
            z=1.716-j*.036;x=.13+j*.029
            m.sweep([(s*x,.117,z),(s*(.219+j*.031),.044,z+.013),(s*(.238+j*.038),-.084,z-.032),
                     (s*(.156+j*.027),-.172,z-.113),(s*.021,-.212,z-.23)],
                    [(.047,.042),(.071,.045),(.067,.051),(.045,.038),(.038,.022)],
                    ['ink','gem','cloth'][j],u,8,False,Z)
        for j in range(5):
            x=s*(.245+.032*j)
            m.sweep([(x,.077,1.775-j*.015),(x,-.029,1.796-.014*j),(x,-.16,1.696-.014*j)],
                [.018,.021,.022],'gold' if j%2==0 else 'light',a,5)
        # A broad stepped edge caps the V-shaped outer layer.
        m.sweep([(s*.33,-.16,1.699),(s*.246,-.2,1.591),(s*.139,-.226,1.522),(s*.03,-.252,1.45)],
                [.039,.031,.027,.023],'gold',u,8)
        m.sweep([(s*.33,-.17,1.688),(s*.246,-.219,1.58),(s*.139,-.244,1.51),(s*.03,-.262,1.433)],
                [.021,.016,.015,.014],'light',u,7)
        for j in range(3):
            x=s*(.068+j*.041);z=1.342+.025*j
            m.box((x,-.18+j*.009,z),(.058,.021,.055),'edge' if j%2 else 'gem','Chest',rot(0,45),.004)
        m.sweep([(s*.118,-.165,1.364),(s*.089,-.172,1.245),(s*.125,-.154,1.131)],
               [.012,.019,.01],'light',u,6,True,X,['Chest','Spine',h])
    m.orb((0,-.235,1.451),(.091,.038,.094),'gold',u,12,5)
    m.orb((0,-.266,1.451),(.057,.017,.061),'light',u,8,4,rot(0,22),False)
    m.stack([(1.126,.223,.159),(1.147,.221,.157),(1.217,.215,.151),(1.23,.215,.151)],
            ['gold','trim','gem'],h,14)
    w='Sign'
    p=V((-1.045,-.047,1.929))
    m.bar((-1.045,-.051,1.342),p,.028,'gold',w,9)
    m.box(p,(.201,.059,.201),'edge',w,rot(0,45),.012)
    for j in range(4):
        a=j*pi/2
        m.box(p+V((sin(a)*.144,0,cos(a)*.144)),(.068,.068,.065),'gem',w,None,.006)
    m.orb(p-Y*.048,(.079,.033,.079),'light',w,10,4,smooth=False)
    m.orb((-1.045,-.051,1.342),(.039,.039,.081),'gem',w,6,4,smooth=False)
