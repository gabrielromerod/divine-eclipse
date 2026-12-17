"""Anatomical rest pose, absolute joint rotations and analytic foot contacts at 30 Hz."""
from form import *
from math import radians,acos
BONES={}
def define(name,start,end,parent=None):
    BONES[name]=(V(start),V(end),parent)
define('Hips',(0,0,1.03),(0,0,1.16))
define('Spine',(0,0,1.16),(0,0,1.345),'Hips')
define('Chest',(0,0,1.345),(0,0,1.515),'Spine')
define('UpperChest',(0,0,1.515),(0,0,1.71),'Chest')
define('Neck',(0,0,1.71),(0,-.018,1.805),'UpperChest')
define('Head',(0,-.018,1.805),(0,-.018,2.075),'Neck')
SIDES=[(1,'Left'),(-1,'Right')]
for s,l in SIDES:
    define(l+'UpperLeg',(s*.142,0,1.005),(s*.142,-.042,.555),'Hips')
    define(l+'LowerLeg',(s*.142,-.042,.555),(s*.142,0,.105),l+'UpperLeg')
    define(l+'Foot',(s*.142,0,.105),(s*.142,-.172,.052),l+'LowerLeg')
    define(l+'Toes',(s*.142,-.172,.052),(s*.142,-.26,.052),l+'Foot')
    define(l+'Shoulder',(s*.052,0,1.64),(s*.302,0,1.64),'UpperChest')
    define(l+'UpperArm',(s*.302,0,1.64),(s*.655,0,1.64),l+'Shoulder')
    define(l+'LowerArm',(s*.655,0,1.64),(s*.956,0,1.64),l+'UpperArm')
    define(l+'Hand',(s*.956,0,1.64),(s*1.122,0,1.64),l+'LowerArm')
    # These accessories do not participate in Humanoid retargeting.
    tag=l[0]
    socket='Sign' if s<0 else 'LeftSign'
    pivot=(s*1.045,-.049,1.64)
    define(socket,pivot,(s*1.045,-.049,1.83),l+'Hand')
    define('Grip'+tag,pivot,(s*1.115,-.049,1.64),socket)
    define('Cape'+tag,(s*.14,.195,1.295),(s*.14,.315,.861),'Hips')
    define('Cord'+tag,(s*.23,.261,1.067),(s*.26,.39,.65),'Cape'+tag)
    define('Lock'+tag,(s*.112,.153,1.97),(s*.106,.27,1.631),'Head')
    define('Strip'+tag,(s*.142,-.166,.99),(s*.142,-.201,.767),l+'UpperLeg')
define('Thread',(-1.045,.108,1.64),(-1.045,.184,1.64),'Sign')
def armature(g):
    data=bpy.data.armatures.new('Divine Humanoid')
    rig=bpy.data.objects.new('Armature',data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active=rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    for key,(a,b,parent) in BONES.items():
        bone=data.edit_bones.new(key)
        bone.head=a;bone.tail=b
        if parent:bone.parent=data.edit_bones[parent]
        bone.align_roll(Y if abs((b-a).normalized().y)<.85 else Z)
    bpy.ops.object.mode_set(mode='OBJECT')
    rig.show_in_front=True
    return rig
def rot(a=0,b=0,c=0):
    return Quaternion(Z,radians(c))@Quaternion(Y,radians(b))@Quaternion(X,radians(a))
def soft(v):
    t=max(0,min(1,v))
    return t*t*(3-2*t)
def env(t,a,b,c,d):return soft((t-a)/(b-a))*(1-soft((t-c)/(d-c)))
def step_motion(phase,velocity):
    # Four frames of flat contact. Preserve the ground velocity through
    # toe-off and pre-contact using a Hermite ease with endpoint derivatives.
    c=4/18; travel=velocity*.6
    if phase<=c:return travel*(phase-c*.5),0.,0.
    u=(phase-c)/(1-c)
    y=travel*(phase-c*.5-soft(u))-.105*sin(TAU*u)*sin(pi*u)
    arch=sin(pi*u)**1.24
    toe=arch*(57-39*u)-12*env(u,.57,.8,.85,.997)
    z=arch*(.428-.291*u)+.087*sin(pi*u)+.051*env(u,.022,.126,.31,.58)
    if velocity>5.5:z+=.022*env(u,0,.065,.926,1.)
    return y,z,toe

def stride(g,t,arm):
    a=t*TAU
    role=ROSTER[g][1]
    pace={'Tank':.89,'Assassin':1.058}.get(role,1.)
    # Shoulders and pelvis counter-rotate. The weight crosses the planted
    # heel before the opposite foot begins to brake.
    upper=cos(a-.61)
    offset=V((.031*upper,0,-.114+.035*cos(2*a+1.89)-.016*(pace-1)*13))
    lean=13*pace+1.94*sin(2*a-.74)
    tilt=3.15*cos(a-.24)
    yaw=15.4*upper
    for i in range(2):
        phase=a+i*pi
        angle=-43*pace*cos(phase+.305)
        bend=73-13*sin(phase-.34)
        wide=26 if role=='Tank' else 17
        if g in ('Pachamama','Supay'):wide+=10
        arm[i]=[wide+3.1*sin(phase-.14),angle-8,wide+3+3.65*cos(phase),angle+bend]
        if i==1 and g in ('Poseidon','Viracocha','Athena','Anubis','Neith','Pachamama'):
            arm[i]=[23,7+16*sin(phase+.3),28,54+17*sin(phase-.26)]
        if i==0 and g in ('Athena','Viracocha','Supay'):
            arm[i]=[34,14+19*sin(phase+.3),29,56+19*sin(phase-.31)]
    return offset,lean,tilt,yaw

def pose(g,name,t):
    # All angles are world-space anatomical deltas from the T-pose, in degrees.
    a=TAU*t
    bob=sin(a)
    offset=V((.018*bob,0,-.04+.011*cos(a)))
    tilt=1.5*cos(a); yaw=-6+4*bob; lean=1.3+1.5*cos(a)
    pitch=0;look=-.5*yaw
    arm=[[25,8+4*bob,22,25],[32,1-4*bob,36,39]]
    cast={'Zeus':0,'Ra':1,'Amaterasu':2,'Inti':3}.get(g,list(ROSTER).index(g)%4)
    role=ROSTER[g][1]; add=g not in MVP
    feet=[(0,0,0)]*2
    death=0.
    if name=='Run':
        feet=[step_motion((t+.5*i)%1,speed(g)) for i in range(2)]
    elif name=='Channel':
        lean=6+2*bob;yaw=0;pitch=13+4*bob;look=0
        offset=V((0,-.027,-.108+.014*cos(a)))
        arm=[[27,35+3*bob,12,77+6*bob],[31,36+3*bob,15,80+6*bob]]
    elif name=='HitReact':
        h=env(t,0,.2,.23,.91);lean-=21*h;tilt+=10*h;yaw-=18*h;pitch-=14*h
        offset+=V((.038,.047,-.09))*h
        for r in arm:r[0]+=15*h;r[1]-=17*h;r[3]+=25*h
    elif name=='Death':
        # Lower the body in a controlled collapse, ending face up with relaxed limbs.
        death=soft((t-.16)/.65)
        fall=env(t,.0,.24,.26,.70)
        lean=-94*death+19*fall;pitch=-85*death+25*fall;tilt*=1-death;yaw*=1-death
        drop=.414 if g=='Raijin' else .639 if g=='Amaterasu' else .672
        offset=V((.02*fall,.095*fall+.28*death,-.044-.19*fall-drop*death+.03*env(t,.79,.84,.86,.97)))
        look=0
        for i,r in enumerate(arm):
            r[:]=[26+33*death,3+58*death-30*fall,30+23*death,32+44*death+17*fall]
        angle=radians(65*death)
        heel=max(0,.083*sin(angle)+.105*cos(angle)-.105,.087*sin(angle)+.077*cos(angle)-.105)
        feet=[(-.46*death,heel,65*death)]*2
    elif name=='Victory':
        bend=env(t,0,.18,.2,.38);lift=env(t,.19,.43,.73,1);echo=env(t,.34,.43,.44,.63)
        offset+=V((-.035*lift,0,-.107*bend+.022*lift))
        lean+=13*bend-8*lift;pitch=14*bend-26*lift;look-=12*lift;yaw+=13*lift
        arm[1]=[32+15*lift,-7+146*lift+14*echo,29,19+135*lift+9*echo]
        arm[0]=[25+(43 if cast==2 else 13)*lift,8+20*lift,22+14*lift,25+46*lift]
    elif name in ('BasicAttack','H1','H2','Ultimate'):
        # Weight transfer precedes the hand. H1 sweeps laterally, H2 opens from the chest.
        mode=['BasicAttack','H1','H2','Ultimate'].index(name)
        start=[.22,.27,.31,.39][mode]
        peak=[.41,.48,.54,.61][mode]
        wind=env(t,0,start,start+.015,peak)
        snap=env(t,start,peak,peak+.045,.94)
        follow=env(t,peak-.08,peak+.09,peak+.13,1)
        late=env(t,start+.07,peak+.035,peak+.09,1)
        heavy=mode==3
        offset+=V((-.054*wind+.047*snap,.034*wind-.065*snap,
                   -(.165 if heavy else .078)*wind-.035*follow))
        yaw+=(-25-4*cast)*wind+(38 if mode==1 else 20)*snap-6*follow
        tilt+=-7*wind+6*follow
        lean+=(-8*wind+13*snap) if not heavy else 18*wind-8*snap+9*follow
        pitch=9*wind-9*snap+5*follow
        look=-6+5*wind
        r=arm[1];l=arm[0]
        r[2]-=7*late
        r[0]+=24*wind+(36 if mode==1 else -12)*snap
        r[1]+=-37*wind+[95,104,67,149][mode]*snap+cast*2
        r[2]+=(8 if mode==1 else -19)*late
        r[3]+=(29 if mode in (0,1) else 72)*wind+[50,56,75,111][mode]*late
        l[0]+=13*wind+(33 if mode<2 else 16)*snap
        l[1]+=24*wind+([-29,35,64,132][mode]+cast*2)*snap
        l[2]+=12*snap
        l[3]+=45*wind+([-13,36,84,127][mode]+cast*3)*late
        for j,b in enumerate((l,r)):
            b[1]-=cast*2*(1-snap)
            b[3]+=cast*4*wind
    if add:
        tank=role=='Tank'
        quick=role=='Assassin'
        if name in ('Idle','Channel','HitReact','Victory'):
            for j,side in enumerate(arm):
                side[0]+=8 if tank else (-2 if quick else 3)
                side[2]+=4 if tank else 0
            if name=='Idle':
                if g=='Poseidon':
                    arm[1]=[49,4+4*bob,48,51+2*bob]
                lean+=5 if quick else -1 if tank else 0
                if tank:offset.z-=.015
        if g=='Raijin' and name in ('HitReact','Death'):
            for r in arm:r[2]+=14;r[0]+=9
        if name=='H2' and g=='Horus':
            arc=env(t,.19,.396,.73,.94)
            arm[1][0]+=31*arc;arm[1][2]+=29*arc
        if name=='Run' and g=='Anubis':
            for side in arm:side[0]+=8
        if name=='Death' and g in ('Ares','Athena'):pitch+=16*death
        if g=='Athena' and name in ('Run','Death'):
            swing=env(t,0,.1,.3,.72) if name=='Death' else 1
            arm[0][0]+=26*swing;arm[0][2]+=21*swing
            if name=='Run':arm[0][1]=17+15*cos(a);arm[0][3]=51+10*sin(a)
        if g=='Athena' and name=='HitReact':
            brace=env(t,0,.2,.29,.95)
            arm[0][0]+=18*brace
            arm[0][2]+=22*brace
        if name=='Idle' and g in ('Athena','Viracocha'):
            arm[1]=[41,7+2*bob,38,50+3*bob]
        if g=='Athena' and name in ('Idle','Channel'):
            arm[0]=[42,21+2*bob,47,65+4*bob]
        if name=='BasicAttack' and (tank or quick):
            # A planted, full-body weight shift. A low windup leads into the release.
            prepare=env(t,0,.26,.29,.49);strike=env(t,.27,.5,.55,.91)
            trail=env(t,.49,.61,.64,.96)
            yaw=-8-(31 if tank else 44)*prepare+(29 if tank else 46)*strike+9*trail
            lean=3-6*prepare+(17 if tank else 23)*strike+7*trail
            tilt=-4*prepare+8*trail
            offset=V((-.045*prepare+.036*strike,.042*prepare-.091*strike,-.06-.087*prepare-.054*strike-.02*trail))
            pitch=9*prepare-5*strike+6*trail
            r=arm[1];l=arm[0]
            r[:]=[40+28*prepare+8*strike,-23*prepare+66*strike+6*trail,
                  32+11*prepare-87*env(t,.208,.47,.563,.968),39+10*prepare+41*strike+7*trail]
            l[:]=[31+21*prepare+18*strike,12+39*prepare-39*strike,26+11*strike,27+54*prepare-22*strike]
        if name in ('BasicAttack','H1','H2','Ultimate') and g!='Poseidon':
            i=list(ROSTER).index(g)
            release=releases(g)[name]/CLIPS[name]
            punch=env(t,release-.22,release,release+.045,.972)
            arm[0][0]+=(6+.89*(i%6))*punch
            arm[0][3]+=(4*(i%4)-7)*punch
            if quick:
                yaw+=7*punch;lean+=4*punch
                arm[1][0]+=8*punch
            if role=='Support':
                arm[0][1]+=14*punch
                arm[1][0]+=11*punch
        if g=='Raijin' and name in ('H1','H2','Ultimate'):
            ring=env(t,.09,.29,.36,.74)
            clap=env(t,.27,.51,.57,.844)
            arm[1][0]+=(5 if name=='Ultimate' else 17)*ring
            arm[1][1]+=(7 if name=='Ultimate' else 49)*ring-18*clap
            arm[1][3]+=(6 if name=='Ultimate' else 31)*ring-17*clap
            if name=='H1':
                sweep=env(t,.29,.426,.507,.704)
                arm[1][2]+=13*sweep
                arm[1][1]-=14*sweep
            if name=='Ultimate':
                avoid=env(t,.05,.225,.461,.61)
                arm[1][1]+=75*avoid
                arm[1][0]-=36*avoid
                arm[1][3]+=19*avoid
            arm[0][0]+=16*clap
            lean+=6*clap
        if g=='Viracocha':
            if name=='Idle':arm[0]=[44,6+3*bob,42,54-3*bob]
            if name=='Run':arm[0]=[38,12+13*cos(a),39,38+17*cos(a)]
            if name in ('BasicAttack','H1','H2','Ultimate'):
                # Frame the creation gesture between the staves, with the left leading.
                lift=env(t,.078,.304,.424,.753)
                plant=env(t,.318,.55,.601,.967)
                arm[0][0]+=19*lift
                arm[0][2]+=9*lift+10*plant
                if name=='BasicAttack':
                    arm[1][2]+=17*plant
                    arm[1][3]+=5*plant
                else:arm[0][1]+=41*lift
                if name=='H1':arm[1][0]+=8*plant
                if name=='H2':lean+=7*plant
        if g=='Supay':
            if name=='Run':
                for side in arm:
                    side[0]+=12
                    side[2]+=8
            if name=='Idle':
                lean+=3;arm[0]=[33,18+3*bob,31,64+6*bob]
            if name in ('BasicAttack','H1','H2','Ultimate'):
                rake=env(t,.22,.446,.527,.867)
                arm[1][1]+=9*rake
                arm[0][0]+=11*rake
                lean+=5*rake
                tilt-=6*rake
                if name=='Ultimate':
                    descent=env(t,.311,.623,.678,.95)
                    offset.z-=.107*descent
                    lean+=17*descent
        if g=='Pachamama' and name=='Run':
            for side in arm:
                side[0]+=9
                side[2]+=4
        if g=='Pachamama' and name in ('BasicAttack','H1','H2','Ultimate'):
            spread=env(t,.125,.447,.69,.982)
            arm[0][0]+=13*spread
            arm[0][1]+=23*spread
            arm[0][3]+=26*spread
            look-=12*spread
            if name=='Ultimate':pitch-=8*spread
        if g=='Susanoo' and name in ('BasicAttack','H1','H2','Ultimate'):
            turn=env(t,.046,.28,.302,.507)
            sweep=env(t,.34,.53,.602,.938)
            tilt-=7*turn
            yaw+=-9*turn+9*sweep
            arm[1][0]+=7*turn+9*sweep
            arm[0][0]+=13*turn
        if g=='Tsukuyomi' and name in ('BasicAttack','H1','H2','Ultimate'):
            gather=env(t,.023,.306,.359,.682)
            arc=env(t,.276,.61,.688,.983)
            arm[1][2]+=16*gather
            arm[0][0]+=11*gather+12*arc
            arm[0][1]+=27*gather
            arm[0][3]+=22*gather
            look-=8*gather
        if g=='Neith':
            if name in ('BasicAttack','H2'):
                u=releases(g)[name]/CLIPS[name]
                raise_bow=env(t,.006,u*.57,u+.145,.965)
                pull=env(t,u*.42,u-.084,u+.006,u+.174)
                snap=env(t,u,u+.089,u+.133,.856)
                yaw=-3+38*raise_bow
                lean=5+2*raise_bow-4*pull
                tilt=2-4*pull
                look=-4+11*raise_bow;pitch=3-4*pull
                offset=V((0,-.046*raise_bow,-.059-.058*raise_bow))
                arm[1]=[39-25*raise_bow,7+82*raise_bow+5*snap,39-23*raise_bow,48+42*raise_bow-7*snap]
                arm[0]=[29-28*raise_bow+20*pull,11+69*raise_bow-4*pull,28-92*raise_bow,31+66*raise_bow+17*pull]
            elif name=='Run':
                arm[1]=[39,9-15*cos(a),39,44-12*cos(a)]
            else:
                arm[1][0]+=8
                arm[1][2]+=7
    if name=='BasicAttack' and g in ('Susanoo','Supay'):
        # A longer windup gives the wrist time to roll through the cut.
        u=releases(g)[name]/CLIPS[name]
        prepare=env(t,.0,.158,.171,u)
        strike=env(t,.161,u,u+.074,.963)
        yaw=-7-31*prepare+39*strike
        arm[1][:]=[38+27*prepare+7*strike,-15*prepare+66*strike,
                   29+12*prepare-74*strike,35+9*prepare+52*strike]
    if g=='Raijin' and name in releases(g):
        u=releases(g)[name]/CLIPS[name]
        # A small bow drives both beats. Keep the drum faces visible at the
        # moment of contact instead of presenting the rack edge-on.
        swing=env(t,0,u*.49,u*.56,u)
        strike=env(t,u*.52,u,u+.053,.934)
        yaw=-6-15*swing+4*strike
        lean=2-9*swing+12*strike
        tilt=2*swing-3*strike
    if name=='Run':
        offset,lean,tilt,yaw=stride(g,t,arm)
        pitch=2.7+1.04*sin(a*2-.46);look=-1.85*cos(a-.66)
    if g=='Athena' and name=='BasicAttack':
        strike=env(t,.21,.44,.50,.9)
        yaw=12-37*strike
        lean=2+19*strike
    D={}
    D['Hips']=rot(-death*90,-tilt*.47,-yaw*(.59 if name=='Run' else .26))
    # Positive X rotation turns the torso forward (-Y).
    for bone,v in (('Spine',.35),('Chest',.71),('UpperChest',1)):
        D[bone]=rot(lean*v-death*90*(1-v),tilt*v,yaw*v)
    D['Neck']=rot((lean+pitch)*.5,tilt*.5,look*.5)
    D['Head']=rot(pitch,tilt*.28,look)
    errors=[]
    for i,(s,l) in enumerate(SIDES):
        upper=l+'UpperLeg';lower=l+'LowerLeg';foot=l+'Foot'
        h0,k0,_=BONES[upper];f0=BONES[lower][1]
        hip=BONES['Hips'][0]+offset+D['Hips']@(h0-BONES['Hips'][0])
        fy,fz,fp=feet[i]
        fp=fp if name!='Death' else -fp
        end=f0+V((s*((-.032 if name=='Run' else .026)+.102*death),fy,fz))
        reach=(end-hip);axis=unit(reach)
        length=(h0-k0).length
        dist=min(reach.length,2*length-.0001)
        pole=unit(V((s*.18,-1,.05))*(1-death)+V((s*.17,-.12,1))*death)
        pole=unit(pole-axis*pole.dot(axis))
        knee=hip+axis*(dist*.5)+pole*sqrt(length**2-dist**2*.25)
        D[upper]=(k0-h0).rotation_difference(knee-hip)
        D[lower]=(f0-k0).rotation_difference(hip+axis*dist-knee)
        D[foot]=rot(fp,0,s*(7+24*death))
        D[l+'Toes']=D[foot]
        errors.append(max(0,reach.length-dist))
        D[l+'Shoulder']=D['UpperChest']
        spread,angle,spread2,angle2=arm[i]
        # Lowering a T-pose about Y, then sweeping along the sagittal plane.
        def swing(b,c):
            return rot(0,0,yaw*.43)@rot(-c)@rot(0,s*(90-b))
        D[l+'UpperArm']=swing(spread,angle)
        D[l+'LowerArm']=swing(spread2,angle2)
        D[l+'Hand']=swing(spread2,angle2-6+(8.6*sin(a+i*pi-.84) if name=='Run' else 0))
    grip=57 if name in ('Run','Death','Victory','HitReact') else 21
    D['Sign']=D['RightHand']@rot(grip+5*sin(a)-(grip+1)*death,0,0)
    if add:
        D['Sign']=attribute(g,name,t,death,D)
        if g=='Neith' and name in ('BasicAttack','H2'):
            u=releases(g)[name]/CLIPS[name]
            lift=env(t,.006,u*.55,u+.152,.98)
            D['Sign']=rot(0,-24,-24).slerp(rot(-3,-7,-37),lift)
    for tag in ('L','R'):
        D['Cape'+tag]=D['Hips']@rot(-17*death)
        D['Cord'+tag]=D['Cape'+tag]@rot(-5*death)
        D['Lock'+tag]=D['Head']@rot(-13*death)
    from gestures import finish
    finish(g,name,t,offset,D)
    return offset,D,errors
def animate(rig,g,replace=None):
    sc=bpy.context.scene
    ad=rig.animation_data_create()
    rest={b.name:b.matrix_local.to_quaternion() for b in rig.data.bones}
    clips={};report={}
    for name,count in CLIPS.items():
        label=f'DE_{g}_Anim_{name}'
        if replace and name not in replace:continue
        act=bpy.data.actions[label] if replace else bpy.data.actions.new(label)
        act.use_fake_user=True
        ad.action=act
        prior={};metrics=[];keypoints=[];turns=[];last=None
        contact=[];positions=[];rebound=[];oldFrame=None
        for i in range(count+1):
            t=i/count
            offset,D,err=pose(g,name,t)
            if g=='Neith':
                f=releases(g).get(name,0)
                rig['draw']=env(i,.49*f,.789*f,f-1,f+.364) if name in ('BasicAttack','H2') else 0.
                rig['nock']=env(i,.176*f,.393*f,f-1,f) if name in ('BasicAttack','H2') else 0.
                for prop in ('draw','nock'):
                    rig[prop]=float(rig[prop])
                    rig.keyframe_insert(data_path='["'+prop+'"]',frame=i+1)
            metrics.append(err)
            if g=='Raijin' and name in releases(g) and abs(i-releases(g)[name])<=1:
                from gestures import origin
                axis=D['UpperChest']
                for s,l in SIDES:
                    grip='Sign' if s<0 else 'LeftSign'
                    tip=origin(grip,offset,D)+D[grip]@(Z*.482)
                    p=origin('UpperChest',offset,D)+axis@(V((s*.696,.152,1.871))-BONES['UpperChest'][0])
                    contact.append(dict(frame=i,hand=l,clearanceMm=round(1000*((tip-p).length-.043),3)))
            if oldFrame:
                rebound.extend((math.degrees(q.rotation_difference(oldFrame[k]).angle),i,k) for k,q in D.items()
                               if k in ('RightHand','LeftHand','GripR','GripL','Sign','LeftSign'))
            oldFrame=D
            now=D['Sign']
            if last is not None:turns.append(min((now.rotation_difference(last)).angle*180/pi,360-(now.rotation_difference(last)).angle*180/pi))
            last=now
            for key,(head,tail,parent) in BONES.items():
                if key not in D:continue
                bone=rig.pose.bones[key]
                q=rest[key].inverted()@((D[parent].inverted()@D[key]) if parent else D[key])@rest[key]
                if key in prior and q.dot(prior[key])<0:q.negate()
                prior[key]=q.copy()
                bone.rotation_mode='QUATERNION';bone.rotation_quaternion=q
                bone.keyframe_insert('rotation_quaternion',frame=i+1,group=key)
                if not parent:
                    bone.location=rest[key].inverted()@offset
                    bone.keyframe_insert('location',frame=i+1,group=key)
            if replace:sc.frame_set(i+1)
            else:bpy.context.view_layer.update()
            keypoints.append({k:tuple(rig.pose.bones[k].head) for k in BONES})
        clips[name]=act
        ad.action=None
        if not replace:
            tr=ad.nla_tracks.new();tr.name=label
            strip=tr.strips.new(label,1,act);strip.name=label
            tr.mute=True
        delta=lambda a,b:(V(a)-V(b)).length
        loop=max(delta(keypoints[0][k],keypoints[-1][k]) for k in BONES)
        slide=0.
        if name=='Run':
            for foot,first in [('LeftFoot',0),('RightFoot',9)]:
                for j in range(5):
                    slide=max(slide,delta(V(keypoints[first+j][foot])-Y*(speed(g)*j/30),keypoints[first][foot]))
        report[name]=dict(frames=count+1,seconds=round(count/30,5),
             loopJointGapMm=round(loop*1000,4) if name in LOOPS else None,
             stanceSlideMm=round(slide*1000,4) if name=='Run' else None,
             reachOverflowMm=round(max(max(e) for e in metrics)*1000,3))
        if contact:report[name]['drumContact']=contact
        peak=max((min(v,360-v),j,k) for v,j,k in rebound)
        report[name]['maxSocketTurn']=[round(peak[0],2),peak[1],peak[2]]
        if turns:
            report[name]['maxSignRotationDeg']=round(max(turns),3)
            report[name]['peakTurnFrame']=turns.index(max(turns))+2
        print(label,report[name],flush=True)
    for p in rig.pose.bones:p.matrix_basis=Matrix.Identity(4)
    sc.frame_start=1;sc.frame_end=79;sc.frame_set(1)
    return clips,report

def attribute(g,name,t,death,D):
    # The non-Humanoid grip bone orients the attribute while staying attached to the hand.
    a=TAU*t
    pitch=14+3*sin(a);roll=-7;yaw=6
    if name=='Idle':
        pitch=-4+3*sin(a);roll=-17;yaw=-32
    if name=='Run':
        pitch=24+5*sin(a);roll=-14+4*cos(a)
    elif name=='BasicAttack' and ROSTER[g][1] in ('Mage','Support'):
        wind=env(t,0,.21,.238,.443);strike=env(t,.234,.45,.507,.958)
        pitch+=-18*wind-51*strike
        roll-=23*strike+6*wind
    elif name=='BasicAttack':
        wind=env(t,0,.22,.28,.488)
        attack=env(t,.28,.5,.551,.938)
        follow=env(t,.457,.593,.649,.99)
        pitch+=-32*wind+61*attack+6*follow
        roll-=20*wind+6*attack
        yaw-=27*wind-8*attack
    elif name in ('H1','H2','Ultimate'):
        u=releases(g)[name]/CLIPS[name]
        wind=env(t,0,u-.22,u-.19,u)
        burst=env(t,u-.23,u,u+.03,.976)
        pitch+=(-12*wind+{'H1':24,'H2':-84,'Ultimate':-8}[name]*burst)
        roll-=11*wind+{'H1':46,'H2':13,'Ultimate':16}[name]*burst
    elif name=='Channel':pitch+=40;roll-=14
    elif name=='Victory':pitch-=24*env(t,.15,.43,.72,1)
    elif name=='Death':pitch=14*(1-death)-90*death;roll=-7*(1-death);yaw=6+18*death
    elif name=='HitReact':roll-=14*env(t,0,.17,.29,.91)
    desired=rot(pitch,roll,yaw)
    # Keep the staff within a transverse grip envelope. Blend into the limit to
    # leave room for the forearm even while the hand is following through.
    fore=unit(D['RightHand']@V((-.089,-.045,0)))
    axis=desired@Z
    d=axis.dot(fore)
    lateral=axis-d*fore
    if abs(d)>.24:
        lateral+=V((.22,0,.24))*soft((abs(d)-.53)/.44)
        lateral=unit(lateral-fore.dot(lateral)*fore)
        t=.24+.14*(1-math.exp(-((abs(d)-.24)/.14)))
        target=lateral*sqrt(1-t*t)+fore*math.copysign(t,d)
        return axis.rotation_difference(target)@desired
    return desired
