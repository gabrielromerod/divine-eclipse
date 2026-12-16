"""Event art. Distances stay local to the scene. Pack the three masks as linear data."""
from arena import BASE,noise
from catalog import SRC,mark,png
from form import bpy,init,fbx
from icons import Pen,field,polar,clamp
from math import sin,cos,pi,tau
import numpy as np

def weather_masks():
    x,y=field(512)
    rng=np.random.default_rng(3471)
    n=noise(rng,512)
    m=noise(rng,512)
    grains=clamp((rng.random(n.shape)-.97)*42)
    waves=np.abs(np.sin(tau*(y*7+.19*n+.049*m)))**12
    img=np.dstack((.5+n*.38,.32+m*.32+waves*.45,grains))
    p=BASE/'Textures'/'DE_Eclipse_Wind.png'
    png(p,np.uint8(255*clamp(img)))
    mark(p.stem,'Generated',p)
    # R holds the sign, G holds the advancing rim, B holds the danger footprint.
    for realm in ('Greek','Japanese','Inca','Egyptian'):
        sig=Pen((x,y));trim=Pen((x,y))
        rho=np.hypot(x,y)
        if realm=='Greek':
            sig.bolt(.0,.0,.456,-.15)
            for i in (-1,1):
                sig.bolt(.32*i,-.016*i,.203,i*.27)
                sig.star(.385*i,.214*i,.065)
        elif realm=='Japanese':
            for j in (-1,0,1):
                sig.line([(-.44,.15*j-.03),(.44,.15*j-.03)],[.016,.053])
                sig.arc(.235,.15*j+.042,.066,-pi*.5,pi*1.38,.045)
            for i in (-1,1):
                sig.star(-.1*i,.356*i,.087)
                sig.star(.036*i,.353*i,.033)
        elif realm=='Egyptian':
            sig.arc(0,0,.385,-pi*.27,pi*1.78,.031)
            sig.arc(.028,.021,.285,pi*.06,pi*1.65,.063)
            sig.arc(.024,.006,.171,-pi*.914,pi*1.76,.053)
            sig.star(.017,.032,.115,4,.55)
            sig.poly([(-.336,.113),(-.47,-.002),(-.20,.01)])
            sig.poly([(.217,-.243),(.455,-.03),(.466,-.28)])
        if realm=='Inca':
            # Wide terrace, so work in meters along the narrow axis.
            ax=3.26*x
            rho=np.maximum(abs(x),abs(y))
            sig=Pen((ax,y))
            for k in (-1,0,1):
                sig.poly([(k*1.12-.483,-.43),(k*1.12-.247,-.02),(k*1.12-.052,.044),
                          (k*1.12+.157,.386),(k*1.12+.524,-.43)])
                sig.poly([(k*1.12+.161,.30),(k*1.12+.212,-.21),(k*1.12+.377,-.298)],True)
                sig.disc(k*1.12-.362,.245,.074)
            trim.add(np.maximum(abs(abs(y)-.844)-.047,abs(x)-.94))
            trim.add(np.maximum(abs(abs(x)-.908)-.017,abs(y)-.893))
            trim.add(np.maximum(abs(abs(x)-.67)-.103,abs(y)-.423))
            trim.add(np.maximum(abs(abs(x)-.657)-.114,abs(y)-.317),True)
        else:
            for i in range(12):
                a=i*tau/12
                trim.poly([polar(a-.103,.849),polar(a,.672),polar(a+.103,.849),polar(a,.802)])
                trim.arc(0,0,.88,a-.174,.349,.021)
            trim.ring(0,0,.931,.027)
            trim.ring(0,0,.493,.014)
            trim.add(abs(rho-.57)-.006)
        def emissive(d):
            return np.maximum(clamp(.58-184*d),np.exp(-np.maximum(0,d)*27)*.62)
        img=np.dstack([emissive(sig.s),emissive(trim.s),clamp((.955-rho)*108)])
        file=BASE/'Textures'/f'DE_{realm}_Caution.png'
        png(file,np.uint8(255*clamp(img)))
        mark(file.stem,'Generated',file)

def mesh(kind,verts,faces,uv,index):
    key='DE_Eclipse_'+kind
    data=bpy.data.meshes.new(key)
    data.from_pydata(verts,[],faces)
    tex=data.uv_layers.new(name='Flow')
    for loop in data.loops:tex.data[loop.index].uv=uv[loop.vertex_index]
    data.update()
    assert not data.validate(verbose=True)
    ob=bpy.data.objects.new(key,data)
    bpy.context.collection.objects.link(ob)
    p=BASE/'Models'/(key+'.fbx')
    fbx([ob],p)
    ob.location.x=index*4
    mark(key+' · Model','Exported',p)

def volume():
    verts=[];faces=[];uv=[]
    # Tilt overlapping curtains into the isometric sightline. Leave space between banks.
    # UV rows 0..1 are billows. Rows 2..3 are long thin streamers at their edges.
    def ribbon(row,z0,x0,width,y0,height,slope,thin):
        columns=16
        for k in range(2 if thin else 4):
            t=k/(1 if thin else 3)
            for j in range(columns+1):
                u=j/columns
                a=u*2-1
                pulse=sin(a*2.72+row*3.72)*.143+sin(a*7.3+row*2.675)*.041
                x=x0+width*a+(t-.5)*slope
                z=z0+.15*sin(a*3.2-row*1.27)+(.09 if thin else .445)*(t-.5)
                y=y0+t*height+pulse*(.45 if thin else 1)+(.141*a if thin else .09*cos(row*2.73+a*4))
                verts.append((-x,-z,y))
                uv.append((u,t+(2 if thin else 0)))
                n=len(verts)-1
                if k*j:faces.append((n-columns-2,n-columns-1,n,n-1))
    for row,(z,x,w,y,h) in enumerate(((-.58,.035,.788,-.117,.68),(-.29,-.037,1.016,.068,.695),
                (.009,.087,.93,-.163,.812),(.22,-.129,.92,.08,.878),(.565,.06,.83,.05,.76),
                (.005,-.04,.707,.473,.58))):
        ribbon(row,z,x,w,y,h,(-.11,.18,.19)[row%3],False)
        ribbon(row+2,z+.08,x-.18*cos(row*4),w*1.05,y+.279,.072,.13,True)
        ribbon(row+3,z-.13,x+.29*sin(row*6),w*.87,y+.532,.039,.035,True)
    mesh('Veil',verts,faces,uv,1)

def strike():
    # Cross two tapering ribbons at each bend to give the fork depth from any view.
    verts=[];faces=[];uv=[]
    def ribbon(points,width):
        for a in (.7854,2.3562):
            for j,(x,y,z) in enumerate(points):
                amp=width*(1-.264*j/len(points))
                for sign in (-1,1):
                    verts.append((x+sign*amp*cos(a),y+sign*amp*sin(a),z))
                    uv.append(((sign+1)/2,z/10))
                n=len(verts)
                if j:faces.append((n-4,n-3,n-1,n-2))
    trunk=[(.17,-.08,9.5),(-.49,-.22,7.64),(-.195,-.01,7.02),
           (-1.24,-.35,5.319),(-.629,-.392,5.532),(.371,.083,3.107),
           (-.307,-.023,3.327),(.135,.096,1.59),(-.24,-.081,1.84),(0,0,0)]
    ribbon(trunk,.479)
    ribbon([trunk[2],(.642,.497,6.612),(.548,.37,6.358),(1.206,1.389,5.31),
            (1.019,1.129,5.491),(1.51,1.376,3.82)],.147)
    ribbon([trunk[3],(-1.934,-.36,4.76),(-1.699,-.41,4.11),(-2.27,-1.34,3.585)],.123)
    ribbon([trunk[5],(.423,.86,2.61),(1.04,1.385,2.253),(.95,1.176,1.884),(1.31,1.495,1.12)],.124)
    for k in range(9):
        a=tau*k/9
        pts=[(0,0,.0)]
        for distance,da,z in ((.63,.16,.631),(1.06,.274,.352),(1.13,.043,.513),(2.39,-.21,.021)):
            pts.append((distance*cos(a+da),distance*sin(a+da),z))
        ribbon(pts,.123)
    mesh('Fork',verts,faces,uv,2)

def generate():
    init()
    weather_masks()
    mesh('Footprint',[(1,1,0),(-1,1,0),(-1,-1,0),(1,-1,0)],[(0,1,2,3)],[(0,0),(1,0),(1,1),(0,1)],0)
    volume()
    strike()
    p=SRC/'Weather.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(p),compress=True)
    mark('Arena · Event sources','Saved',p)
