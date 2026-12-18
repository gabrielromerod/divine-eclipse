"""Pose the accessory sockets in the armature coordinate system."""
from motion import *

def basis(x,z):
    z=unit(z)
    x=unit(x-z*z.dot(x))
    return Matrix((x,z.cross(x),z)).transposed().to_quaternion().normalized()

def origin(joint,offset,D):
    head,_,parent=BONES[joint]
    if parent is None:return head+offset
    return origin(parent,offset,D)+D[parent]@(head-BONES[parent][0])

def place_arm(s,l,offset,D,grip,hand,hint,amount):
    # Solve to the wrist, with the pole fixed outside the elbow. The hand
    # centre is offset from the anatomical joint by the palm, in metres.
    a=l+'UpperArm';b=l+'LowerArm';c=l+'Hand'
    start=origin(a,offset,D)
    wrist=grip-hand@V((s*.089,-.049,0))
    reach=wrist-start
    distance=max(.062,min(.6538,reach.length))
    axis=unit(reach)
    pole=unit(hint-axis*hint.dot(axis))
    near=(.353**2-.301**2+distance**2)/(2*distance)
    elbow=start+axis*near+pole*sqrt(max(0,.353**2-near**2))
    for k,v in ((a,elbow-start),(b,start+axis*distance-elbow)):
        aim=D[k]@(s*X)
        target=aim.rotation_difference(unit(v))@D[k]
        D[k]=D[k].slerp(target,amount)
    D[c]=D[c].slerp(hand,amount)

def percussion(s,l,t,u,offset,D,base):
    # Strike the centre of the playing skin with the rounded end of the
    # bachi. The drum moves with the chest, so use the actual chest frame.
    upper=D['UpperChest']
    drum=V((s*.696,.242,1.871))
    p=origin('UpperChest',offset,D)+upper@(drum-BONES['UpperChest'][0])
    touch=upper@unit(V((-.225*s,.806,.548)))
    aim=basis(upper@X,touch)
    wind=env(t,.01,u*.54,u*.65,u)
    play=env(t,u*.56,u,u+.005,u+.334)
    peak=p-upper@Y*.133-touch*.482
    hint=upper@V((-.4*s,-.23,-.88))
    lift=rot(39,-s*9,0)
    start=origin(l+'Hand',offset,D)+upper@V((s*.049,-.065,0))
    prep=origin('UpperChest',offset,D)+upper@V((.61*s,-.424,.073))
    place_arm(s,l,offset,D,start.lerp(prep,wind),lift,hint,wind)
    place_arm(s,l,offset,D,peak,aim,hint,play)
    return base.slerp(lift,wind).slerp(aim,play)

def finish(g,name,t,offset,D):
    if name in ('Run','Idle'):
        return travel_grip(g,name,t,offset,D)
    active=name in ('BasicAttack','H1','H2','Ultimate')
    u=releases(g)[name]/CLIPS[name] if active else 0
    a=TAU*t
    if name=='BasicAttack' and g=='Athena':bash(t,u,D)
    if g=='Neith' and name in ('BasicAttack','H2'):
        archery(name,t,u,offset,D)
    for s,l in SIDES:
        socket='Sign' if s<0 else 'LeftSign'
        palm='Grip'+l[0]
        wrist=l+'Hand'
        if s==1 and g not in ('Raijin','Viracocha','Supay'):
            D[socket]=D[palm]=D[wrist]
            if g=='Athena':D[socket]=D[palm]=D[l+'LowerArm']
            continue
        weapon=D['Sign'] if s<0 else rot(11,13,5)
        if g in CARRIERS:
            weapon=carry(g,s,l,name,t,offset,D,u)
        if g in ('Zeus','Ra'):
            weapon=sky(g,name,t,offset,D,u)
        if g in ('Amaterasu','Inti'):
            weapon=rot(3+5*sin(a),-21 if active else -11,6)
            if active:weapon=rot(-8+21*env(t,u*.3,u,u+.05,.91),-31,-13)
            if name=='Death':weapon=rot(-71*soft(t/.72),-24,8)
        if g=='Athena' and name=='BasicAttack':weapon=rot(5,-18,-8)
        if g=='Neith' and name not in ('BasicAttack','H2'):
            if name=='Death':
                weapon=carry(g,s,l,name,t,offset,D,u)
            else:
                action=env(t,0,u*.58,u+.05,.916) if u else 0
                if name=='Victory':action=env(t,.128,.381,.633,.945)
                pull=sin(a)*.096 if name=='Run' else .032*sin(a)
                hold=V((-.707,-.379+pull-.118*action,1.216+.42*action))
                weapon=rot(-7,-7+4*action,-68+6*action)
                place_arm(s,l,offset,D,hold,basis(V((.55,.77,0)),weapon@Z),V((-.47,.24,-.51)),1.)
        if g=='Ares' and name=='BasicAttack':
            wind=env(t,0,u*.52,u*.56,u)
            hit=env(t,.48*u,u,u+.048,.943)
            weapon=rot(17-28*wind+53*hit,-19-4*wind+31*hit,-9+19*hit)
            place_arm(s,l,offset,D,V((-.65,-.336,1.493)).lerp(V((-.62,-.26,1.959)),wind)
                      .lerp(V((-.607,-.866,1.468)),hit),basis(X,weapon@Z),V((.51,0,-1)),1.)
        if g=='Raijin':
            if name=='Run':weapon=rot(21+15*sin(a*s),s*21,3)
            elif name in ('Death','Victory'):weapon=D[wrist]@rot(5,-s*9,0)
            else:weapon=rot(29+6*sin(a*s),s*23,-7*s)
            if active:weapon=percussion(s,l,t,u,offset,D,weapon)
        if g=='Horus' and name=='BasicAttack':
            wind=env(t,0,u*.398,u*.51,u)
            strike=env(t,u*.418,u,u+.066,.956)
            follow=env(t,u-.055,u+.113,u+.128,.966)
            weapon=rot(18-46*wind+52*strike+15*follow,-23-24*wind+23*strike,-15-23*wind+19*strike)
        if name=='Run' and g=='Horus':weapon=rot(28+16*sin(a-.28),-23+5*cos(a),-13)
        if g=='Susanoo':
            weapon=weapon@rot(-18,-8,-9)
            if name=='Death':weapon=carry(g,s,l,name,t,offset,D,u)
        if g=='Zeus' and name=='Death':weapon=weapon@rot(0,0,118)
        protect=g in ('Amaterasu','Inti','Susanoo','Supay') and name!='Death'
        if (protect or name in ('Run','Victory','HitReact')) and g not in (*CARRIERS,'Neith'):
            # Limit the angle between the long grip and the forearm so the
            # pommel clears the bracer even at the back of the stride.
            fore=D[l+'LowerArm']@(s*X)
            axis=weapon@Z
            d=fore.dot(axis)
            if abs(d)>.24:
                lateral=unit(axis-fore*d)
                k=math.copysign(.24+.13*math.tanh((abs(d)-.24)/.13),d)
                goal=unit(lateral*sqrt(1-k*k)+fore*k)
                weapon=axis.rotation_difference(goal)@weapon
        # Rotate the fingers about the handle. Their curl is constant in
        # socket space, including while the forearm rotates through the arc.
        x=D[wrist]@X; axis=weapon@Z
        aim=basis(x,axis)
        D[wrist]=D[wrist].slerp(aim,.26)
        D[socket]=weapon
        D[palm]=aim

CARRIERS=('Anubis','Poseidon','Viracocha','Pachamama')

def carry(g,s,l,name,t,offset,D,u):
    cycle=TAU*t
    active=u>0
    travel=name=='Run'
    side=s if g=='Viracocha' else 1
    angle=sin(cycle*side) if travel else 0
    wind=env(t,0,u*.46,u*.53,u) if active else 0
    push=env(t,u*.42,u,u+.072,.946) if active else 0
    raise_up=env(t,.12,.4,.68,.972) if name=='Victory' else 0
    if name=='Channel':raise_up=.43+.04*cos(cycle)
    if name=='HitReact':raise_up=.28*env(t,0,.19,.25,.94)
    if active:raise_up=.44*wind+(.84 if name=='Ultimate' else .43)*push
    if name=='Death':
        down=soft((t-.03)/.74)
        q=rot(7+83*down,s*4*(1-down),s*12*down)
        spot=V((s*(.706+.197*down),-.255+.89*down,1.167-.88*down*down))
        place_arm(s,l,offset,D,spot,basis(X,q@Z),V((s*.46,.35,-.82)),1.)
        return q
    # Walk with a sliding ferrule at a fixed tangent height. The lower
    # end remains in contact while shoulders and elbows take up the stride.
    sideward=.704+.039*s*angle+.093*raise_up
    depth=-.297-(.155 if travel else 0)+.073*angle
    roll=s*(5+5.8*angle-6*push)
    pitch=7+angle*4+27*push-18*wind
    q=rot(pitch,roll,s*5)
    axis=q@Z
    z=1.15*axis.z+.022*math.hypot(axis.x,axis.y)
    spot=V((s*(sideward-.046*push),depth+.14*wind-.304*push,z+.792*raise_up))
    if g=='Poseidon' and name in ('BasicAttack','H1'):
        # A short draw, followed by a direct outward extension. The butt
        # remains outboard of the forearm for the whole gesture.
        windup=rot(47,-4,-6)
        thrust=rot(84,6,9)
        q=q.slerp(windup,wind).slerp(thrust,push)
        spot=spot.lerp(V((-.726,.14,1.24)),wind).lerp(V((-.638,-.898,1.424)),push)
    if g=='Poseidon' and name in ('H2','Ultimate'):
        q=q.slerp(rot(0,-3,0),push)
        spot=spot.lerp(V((-.716,-.31,2.061)),push)
    if g=='Viracocha':
        spot.z+=((.169+.101*s)*wind+.062*push)*s
    x=V((.697,-s*.78,-s*.093))
    if g=='Poseidon' and name in ('BasicAttack','H1'):
        x=x.lerp(V((1,.68,.06)),push)
    hand=basis(x,q@Z)
    place_arm(s,l,offset,D,spot,hand,V((s*(.62+.84*raise_up),.61,-.69)),1.)
    return q

def sky(g,name,t,offset,D,u):
    # Carry the sign upright into a high anticipation before the downward
    # release. The two powers retain separate hand paths and cadence.
    h=sin(t*TAU)
    wind=env(t,0,.6*u,.674*u,u+.036) if u else 0
    strike=env(t,.67*u,u+.025,u+.13,.938) if u else 0
    scale=1. if g=='Zeus' else .83
    if name=='Run':return rot(2+5*h,-13+3*h,0)
    if name=='Death':return carry(g,-1,'Right',name,t,offset,D,u)
    if name=='Victory':wind=env(t,.151,.414,.766,.976)
    if name=='Channel':wind=.338+.016*h
    if name=='HitReact':wind=.18*env(t,0,.16,.23,.81)
    q=rot(3-6*wind+6*strike,-7+4*wind,0)
    spot=V((-.713,-.32,1.287+.032*h))
    spot=spot.lerp(V((-.712,-.241 if g=='Zeus' else -.287,2.162)),wind)
    spot=spot.lerp(V((-.643,-.845,1.166+.184*(1-scale))),strike)
    plane=basis(V((.743,.832,.09)),q@Z)
    place_arm(-1,'Right',offset,D,spot,plane,V((-.84,.69,-.19)),1.)
    return q

def bash(t,u,D):
    # Lead with the outside of the left bracer. The right hand stays
    # behind the shield and is independent of the projectile release.
    prep=env(t,0,.45*u,.48*u,u)
    push=env(t,.43*u,u,u+.058,.921)
    D['LeftUpperArm']=rot(-74+5*prep-24*push)@rot(0,54+18*push)
    face=rot(0,159+7*push,35-20*push)
    D['LeftLowerArm']=face
    D['LeftHand']=face@rot(1,2,4)
    D['RightUpperArm']=rot(5+24*push,-56,-4)
    D['RightLowerArm']=rot(-47+26*push,-55,0)
    D['RightHand']=D['RightLowerArm']

def archery(name,t,u,offset,D):
    f=releases('Neith')[name];i=CLIPS[name]*t
    lift=env(i,0,f*.465,f+3.7,CLIPS[name]-.5)
    draw=env(i,.49*f,.789*f,f-1,f+.364)
    recoil=env(i,f-1,f+.7,f+1.9,f+6.8)
    angle=rot(-3+5*recoil,-8,-19+16*draw)
    # Nock at the short brace height before extending the bow arm. The
    # fingers on the free side meet the knot and follow it to the cheek.
    ref=V((-.119,-.599,1.464))
    full=V((-.127,-.903,1.57))
    palm=V((-.707,-.379,1.216)).lerp(ref.lerp(full,draw)-Y*.293*recoil,lift)-Y*(.128*sin(pi*lift))
    place_arm(-1,'Right',offset,D,palm,basis(V((.32,.92,.06)),angle@Z),
              V((-1.021,-.08,-.262)),1.)
    D['Sign']=rot(-7,-7,-68).slerp(angle,soft(lift))
    anchor=origin('Sign',offset,D)+D['Sign']@V((.047,.153+.385*draw,.104))
    desired=anchor+V((.067,-.012,.018))
    desired=desired.lerp(V((.149,-.326,1.584)),recoil)
    release=V((.645,-.312,1.124)).lerp(desired,lift)-Y*(.163*sin(pi*lift))
    place_arm(1,'Left',offset,D,release,basis(V((.62-1.11*lift,-.864,.12)),Z),
              V((1.636,-.85,-.243)),1.)

def travel_grip(g,name,t,offset,D):
    # Bind pose: +/-X is the finger axis, +Y the back of the hand and
    # +Z the thumb. Roll the forearm with the hand. Rotating only the
    # wrist leaves fingers behind and exceeds Humanoid twist limits.
    travel=name=='Run'
    for s,l in SIDES:
        upper,fore,wrist=(l+x for x in ('UpperArm','LowerArm','Hand'))
        socket='Sign' if s<0 else 'LeftSign'
        palm='Grip'+l[0]
        phase=t*TAU+(0 if s>0 else pi)
        held=s<0 or g in ('Raijin','Viracocha','Supay','Athena')
        if not held:
            # Preserve the arm swing and counter-rotation, then derive the
            # lateral hand normal in the plane perpendicular to the forearm.
            x=D[fore]@X
            q=basis(x,x.cross(s*X))
            D[fore]=q
            D[wrist]=D[palm]=D[socket]=rot(3.4*sin(phase-.74) if travel else .7*sin(phase))@q
            continue
        if g in CARRIERS:
            # Place the elbow first. Solve the forearm pitch for the exact
            # seated ferrule height, leaving the grip wrapped round +Z.
            a=sin(phase+.43) if travel else .14*sin(phase)
            shaft=rot(9+2.5*a,s*3,s*5)
            axis=shaft@Z
            h=1.15*axis.z+.022*math.hypot(axis.x,axis.y)
            outward=.10+.014*a
            depth=-.065+.061*a if travel else -.035+.015*a
            elbow=V((s*outward,depth,-sqrt(.353**2-outward**2-depth**2)))
            shoulder=origin(upper,offset,D)
            D[upper]=(s*X).rotation_difference(unit(elbow))
            q=basis(V((.18,-s,0)),axis)
            tip=q@V((s*.089,-.049,0))
            # Let the clavicle rise and fall with the pole. Keep a small
            # amount of give in the wrist rather than driving it rigidly.
            reach=shoulder.z+elbow.z+tip.z+.301*(q@(s*X)).z-h
            shrug=11*math.tanh(reach/.051)
            D[l+'Shoulder']=D[l+'Shoulder']@rot(0,s*shrug,0)
            shoulder=origin(upper,offset,D)
            height=h-shoulder.z-elbow.z-tip.z
            forward=-sqrt(.301**2-height**2-.05**2)
            d=unit(V((s*.05,forward,height)))
            D[fore]=(q@(s*X)).rotation_difference(d)@q
        else:
            # Draw the loaded elbow beside the ribs. A trailing counterbeat
            # gives blades, drumsticks and shields their own weight.
            pulse=cos(phase+.22) if travel else .13*sin(phase)
            driven=g in ('Zeus','Ra','Inti','Amaterasu','Neith')
            spread=30 if g=='Neith' else 25 if g in ('Athena','Raijin','Supay') else 21
            yaw=(13*cos(t*TAU-.61) if travel else 0)
            rise=(5 if driven else 3)-(13 if driven else 23)*pulse
            D[upper]=rot(0,0,yaw*.46)@rot(-rise)@rot(0,s*(90-spread))
            bend=(83 if driven else 68)-(7 if driven else 18)*pulse
            lean=14 if g in ('Athena','Raijin') else 9
            x=rot(-bend)@rot(0,s*(90-lean))@X
            D[fore]=basis(x,x.cross(s*X))
            q=rot((1.6 if driven else 3.3)*sin(phase-.88) if travel else .8*sin(phase))@D[fore]
            # Keep the original blade presentation around the handle.
            twist={'Neith':-25,'Horus':-16,'Ares':-10,'Susanoo':-18,
                   'Raijin':-7*s,'Athena':0}.get(g,0)
            shaft=rot(0,0,twist)
            shaft=Z.rotation_difference(q@Z)@shaft
        D[wrist]=D[palm]=q
        D[socket]=shaft
