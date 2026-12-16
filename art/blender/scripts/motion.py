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
define('Sign',(-1.045,-.045,1.64),(-1.045,-.045,1.83),'RightHand')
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
def step_motion(phase):
    # 4 frame plant over a 0.60 s stride. Hermite takeoff and landing maintain speed.
    c=4/18; distance=5.5*.6
    if phase<=c:return distance*(phase-c*.5),0.,0.
    u=(phase-c)/(1-c)
    h=soft(u)
    y=distance*(phase-c*.5-h) - .106*sin(2*pi*u)*sin(pi*u)**.72
    toe=48*sin(pi*u)**2*(1.36-u)
    z=.25*sin(pi*u)**1.40*(1.53-u)+.092*sin(pi*u)**.62
    return y,z,toe
def pose(g,name,t):
    # All angles are world-space anatomical deltas from the T-pose, in degrees.
    a=TAU*t
    bob=sin(a)
    offset=V((.018*bob,0,-.04+.011*cos(a)))
    tilt=1.5*cos(a); yaw=-6+4*bob; lean=1.3+1.5*cos(a)
    pitch=0;look=-.5*yaw
    arm=[[25,8+4*bob,22,25],[32,1-4*bob,36,39]]
    cast={'Zeus':0,'Ra':1,'Amaterasu':2,'Inti':3}[g]
    feet=[(0,0,0)]*2
    death=0.
    if name=='Run':
        offset=V((.017*cos(a),0,-.111-.039*cos(2*a-1.64)))
        lean=13+1.6*sin(a*2); yaw=11*cos(a-.87);tilt=3.8*sin(a)
        look=0;pitch=3
        for i in range(2):
            p=(t+.5*i)%1
            feet[i]=step_motion(p)
            # Arms oppose the forward knee. The wrist follows one beat behind the elbow.
            swing=-47*cos(TAU*p+.25)
            arm[i]=[18,swing-5,24,swing+61-8*sin(TAU*p)]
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
        offset=V((.02*fall,.095*fall+.28*death,-.044-.19*fall-(.639 if g=="Amaterasu" else .672)*death+.03*env(t,.79,.84,.86,.97)))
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
    D={}
    D['Hips']=rot(-death*90,-tilt*.27,-yaw*.26)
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
        end=f0+V((s*(.026+.102*death),fy,fz))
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
        D[l+'Hand']=swing(spread2,angle2-6)
    grip=57 if name in ('Run','Death','Victory','HitReact') else 21
    D['Sign']=D['RightHand']@rot(grip+5*sin(a)-(grip+1)*death,0,0)
    return offset,D,errors
def animate(rig,g):
    sc=bpy.context.scene
    ad=rig.animation_data_create()
    rest={b.name:b.matrix_local.to_quaternion() for b in rig.data.bones}
    clips={};report={}
    for name,count in CLIPS.items():
        label=f'DE_{g}_Anim_{name}'
        act=bpy.data.actions.new(label);act.use_fake_user=True
        ad.action=act
        prior={};metrics=[];keypoints=[]
        for i in range(count+1):
            t=i/count
            offset,D,err=pose(g,name,t)
            metrics.append(err)
            for key,(head,tail,parent) in BONES.items():
                bone=rig.pose.bones[key]
                q=rest[key].inverted()@((D[parent].inverted()@D[key]) if parent else D[key])@rest[key]
                if key in prior and q.dot(prior[key])<0:q.negate()
                prior[key]=q.copy()
                bone.rotation_mode='QUATERNION';bone.rotation_quaternion=q
                bone.keyframe_insert('rotation_quaternion',frame=i+1,group=key)
                if not parent:
                    bone.location=rest[key].inverted()@offset
                    bone.keyframe_insert('location',frame=i+1,group=key)
            bpy.context.view_layer.update()
            keypoints.append({k:tuple(rig.pose.bones[k].head) for k in BONES})
        clips[name]=act
        ad.action=None
        tr=ad.nla_tracks.new();tr.name=label
        strip=tr.strips.new(label,1,act);strip.name=label
        tr.mute=True
        delta=lambda a,b:(V(a)-V(b)).length
        loop=max(delta(keypoints[0][k],keypoints[-1][k]) for k in BONES)
        slide=0.
        if name=='Run':
            for foot,first in [('LeftFoot',0),('RightFoot',9)]:
                for j in range(5):
                    slide=max(slide,delta(V(keypoints[first+j][foot])-Y*(5.5*j/30),keypoints[first][foot]))
        report[name]=dict(frames=count+1,seconds=round(count/30,5),
             loopJointGapMm=round(loop*1000,4) if name in LOOPS else None,
             stanceSlideMm=round(slide*1000,4) if name=='Run' else None,
             reachOverflowMm=round(max(max(e) for e in metrics)*1000,3))
        print(label,report[name],flush=True)
    for p in rig.pose.bones:p.matrix_basis=Matrix.Identity(4)
    sc.frame_start=1;sc.frame_end=79;sc.frame_set(1)
    return clips,report
