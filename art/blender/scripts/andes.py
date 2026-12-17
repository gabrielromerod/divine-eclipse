"""Masonry, ichu and woven trim shared by the Inca settlement and objective kit."""
from random import Random
from form import V, X, Y, Z
from math import sin, cos, ceil, tau

def cut(poly,u,v,c):
    """Clip an ordered convex face against one joint in the fitted pavement."""
    out=[]
    for a,b in zip(poly[-1:]+poly,poly):
        s=a[0]*u+a[1]*v-c
        t=b[0]*u+b[1]*v-c
        if (s>0)!=(t>0):
            f=s/(s-t)
            out.append((a[0]+(b[0]-a[0])*f,a[1]+(b[1]-a[1])*f))
        if t<=0:out.append(b)
    return out

def paving(m,center,width,depth,height,seed,disc=0):
    """Irregular joints on visible horizontal surfaces. The walking plane stays flat."""
    g=Random(seed)
    if disc:
        outline=[(.5*width*cos(tau*j/disc),.5*depth*sin(tau*j/disc)) for j in range(disc)]
    else:
        outline=[(-width/2,-depth/2),(width/2,-depth/2),(width/2,depth/2),(-width/2,depth/2)]
    cols=max(2,round(width/(1.33 if disc else 1.17)))
    rows=max(1,round(depth/(1.14 if disc else .71)))
    pts=[((i+.5+g.uniform(-.28,.28))*width/cols-width/2,
          (j+.5+g.uniform(-.32,.32))*depth/rows-depth/2) for i in range(cols) for j in range(rows)]
    ox,oy=center
    for a,b in pts:
        poly=outline
        for x,y in pts:
            if abs(x-a)>4.5 or abs(y-b)>4.5 or (a,b)==(x,y):continue
            poly=cut(poly,x-a,y-b,.5*(x*x+y*y-a*a-b*b))
            if not poly:break
        poly=[p for p,q in zip(poly,poly[1:]+poly[:1]) if abs(p[0]-q[0])+abs(p[1]-q[1])>.012]
        if len(poly)<3:continue
        x0=sum(p[0] for p in poly)/len(poly)
        y0=sum(p[1] for p in poly)/len(poly)
        slab=g.choice(('skin','skin','ivory','skin','hair') if not disc else ('ivory','skin','skin','skin','skin'))
        line=[]
        for x,y in poly:
            u,v=x*.968+x0*.032,y*.968+y0*.032
            line.append((ox+u,oy+v))
        m.relief(line,height,slab)
        if not disc:
            # Shallow dressed edges catch the grazing sun above the eye line.
            for j,(x,y) in enumerate(line):
                u,v=line[j-1]
                m.face([m.vertex(pt,None) for pt in ((u,v,height-.045),(x,y,height-.045),(x,y,height),(u,v,height))],slab)

def ashlar(m,center,width,depth,bottom,top,seed=17,fine=False,ends=True):
    """Four inward leaning faces. Stones share bisectors and meet at recessed arrises."""
    g=Random(seed)
    h=top-bottom
    at=V((*center,bottom))
    inset=min(.057,.058*min(width,depth))
    if (not ends or top-bottom<1.52) and not fine:
        # The exposed top follows the same inward batter as the faces.
        paving(m,center,width-(.09 if ends else 0),depth-.082,top+.019,seed+53)
    # Continuous dark backing just inside the joints and beneath the cap.
    m.slab(*center,bottom,width-2*inset-.05,depth-2*inset-.05,h,'hair',.025)
    for out,span,thick in ((-Y,width,depth),(Y,width,depth),(-X,depth,width),(X,depth,width)):
        if not ends and out.x:continue
        axis=Z.cross(out)
        cols=max(1,round(span/(.72 if fine else 1.28)))
        rows=max(1,round(h/(.45 if fine else .72)))
        seeds=[((i+.5+g.uniform(-.35,.35))*span/cols-span*.5,
                (j+.5+g.uniform(-.32,.32))*h/rows)
               for j in range(rows) for i in range(cols)]
        for a,b in seeds:
            poly=[(-span*.5,0),(span*.5,0),(span*.5,h),(-span*.5,h)]
            for u,v in seeds:
                if abs(u-a)>3.8 or abs(v-b)>2.8 or (u==a and v==b):continue
                poly=cut(poly,u-a,2.05*(v-b),(u*u-a*a+2.05*(v*v-b*b))*.5)
            # Short edges collapse poorly in the importer. Merge those below 5 mm.
            poly=[p for p,q in zip(poly,poly[1:]+poly[:1]) if abs(p[0]-q[0])+abs(p[1]-q[1])>.005]
            if len(poly)<3:continue
            key=g.choice(['skin','skin','skin','hair','ivory'] if not fine else ['skin','hair','skin','skin'])
            ring=[]
            face=[]
            variation=g.uniform(-.014,.021 if fine else .008)
            for x,z in poly:
                def point(x,z,t):
                    return at+axis*x*(1-(.027 if ends else 0)*z/h)+Z*z+out*(thick*.5-inset*z/h+t)
                ring.append(m.vertex(point(x,z,-.032),None))
                face.append(m.vertex(point(.97*x+.03*a,.955*z+.045*b,variation),None))
            m.face(face,key)
            for i in range(len(face)):
                m.face([ring[i-1],ring[i],face[i],face[i-1]],key)

def panel(m,origin,normal,w,b,h,k,projection=.019,ratio=.73):
    axis=Z.cross(normal)
    pts=[]
    for u,z in [(-1,0),(1,0),(ratio,1),(-ratio,1)]:
        pts.append(m.vertex(origin+axis*(u*w*.5)+Z*(b+h*z)+normal*projection,None))
    m.face(pts,k,[(0,0),(1,0),(1,1),(0,1)])

def portal(m,center,normal,width,sill,h,door=False):
    # The light catches the jamb and the top of the sill inside a deep recess.
    base=V((*center,0))
    axis=Z.cross(normal)
    panel(m,base,normal,width+.24,sill-.07,h+.19,'hair',.047)
    panel(m,base,normal,width,sill,h,'ink',.052)
    panel(m,base,normal,width-.17,sill+.048,h-.113,'leather' if door else 'ink',.057)
    for side in (-1,1):
        a=base+axis*(side*width*.50)+Z*sill
        b=base+axis*(side*width*.365)+Z*(sill+h)
        m.bar(a+normal*.069,b+normal*.069,.102,'skin',None,5,.088,False)
    v=base+Z*(sill+h+.09)+normal*.035
    m.bar(v-axis*width*.54,v+axis*width*.54,.15,'ivory',None,5,.138,False)
    if not door:
        panel(m,base,normal,width-.1,sill,.091,'ivory',.071,1)
    else:
        panel(m,base,normal,width*.73,sill+.42,h*.45,'trim',.073,.91)

def thatch(m,w,d,h,seed,high=False):
    """A pitched straw roof with separate ridge bundles, tied eaves and uneven tips."""
    g=Random(seed)
    span=w*.5+.34
    run=d*.5+.48
    rise=run*(1.02 if high else .88)
    peak=h+rise
    for side in (-1,1):
        x=side*(w*.5-.085)
        m.panel([(x,-d*.5,h-.13),(x,d*.5,h-.13),(x,0,peak-.08)],'skin',None,.095,X)
        for row in range(5):
            t=row/5
            a=V((0,side*t*run,peak-t*rise))
            b=V((0,side*(t+.232)*run,peak-(t+.232)*rise))
            pts=[a-X*span,b-X*span,b+X*span,a+X*span]
            if side>0:pts.reverse()
            m.panel(pts,'black',None,.165,Z)
        count=ceil(w*7)
        for j in range(count):
            x=span*(2*(j+.5)/count-1)
            a=V((x,0,peak+.088))
            t=g.uniform(1.02,1.11)
            b=V((x+g.uniform(-.07,.07),side*run*t,peak-t*rise+.088))
            m.bar(a,b,.102,g.choice(['black','black','black','edge','leather']),None,4,.094,False)
        for j in (1,3):
            t=j*.26
            a=V((0,side*(t*run+.09),peak-t*rise+.158))
            m.bar(a-X*span,a+X*span,.043,'leather',None,5)
    m.bar((-span-.07,0,peak+.09),(span+.07,0,peak+.09),.185,'black',None,7)
    for j in range(-3,4):
        m.hoop((j*span*.31,0,peak+.09),.191,.025,'leather',None,8,4,X)

def house(m,kind):
    large=kind=='Kallanka'
    stop=kind=='Tambo'
    w,d,h=(6.3,4.3,3.1) if large else (5.8,3.35,2.4) if stop else (4.45,3.51,2.55)
    # Foundations continue below the downhill wall on uneven slopes.
    ashlar(m,(0,0),w,d,-1.86,h,seed=14+int(w),fine=not large)
    for side in (-1,1):
        for u in (-1,1):
            portal(m,(u*w*.326,d*side*.5),Y*side,.77,h*.435,h*.33)
        portal(m,(0,d*side*.5),Y*side,1.21,.05,h*.752,True)
        portal(m,(w*side*.5,0),X*side,.79,h*.432,h*.31)
    thatch(m,w,d,h,44 if large else 172,large)
    if stop:
        for side in (-1,1):
            for j in (-1,1):
                panel(m,V((j*1.79,side*d*.5,0)),side*Y,1.95,.45,.37,'trim',.09,1)
    return w,h,d

def standard(m):
    # One flowing textile mesh. Flat woven inlays move with the fabric.
    for j in range(6):
        z=j*.242
        for i in range(4):
            x=i*.244-.488
            ids=[]
            for u,v in ((0,0),(1,0),(1,1),(0,1)):
                ids.append(m.vertex((x+u*.244,.042*sin((j+v)*1.7),z+v*.242),None))
            m.face(ids,'trim' if (i+j)%2==0 else 'trim2',[(0,0),(.25,0),(.25,1),(0,1)])
