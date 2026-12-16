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
    active=name in ('BasicAttack','H1','H2','Ultimate')
    u=releases(g)[name]/CLIPS[name] if active else 0
    a=TAU*t
    for s,l in SIDES:
        socket='Sign' if s<0 else 'LeftSign'
        palm='Grip'+l[0]
        wrist=l+'Hand'
        if s==1 and g not in ('Raijin','Viracocha','Supay'):
            D[socket]=D[palm]=D[wrist]
            continue
        weapon=D['Sign'] if s<0 else rot(11,13,5)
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
        if name in ('Run','Victory','HitReact'):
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
