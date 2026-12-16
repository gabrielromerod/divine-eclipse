"""A seamless equirectangular sky with a spherical occultation and wind-swept cloud banks."""
from catalog import UNITY, mark, png
import numpy as np

def clamp(x):
    return np.clip(x,0.,1.)

def smooth(x):
    p=clamp(x)
    return p*p*(3-2*p)

def generate():
    rng=np.random.default_rng(49736)
    w,h=2048,1024
    u=(np.arange(w,dtype=np.float32)[None,:]+.5)/w
    v=(np.arange(h,dtype=np.float32)[:,None]+.5)/h
    lon=(u-.5)*np.pi*2
    lat=(.5-v)*np.pi
    cs=np.cos(lat)
    az=np.deg2rad(33.)
    dz=cs*np.cos(lon)
    dx=cs*np.sin(lon)
    dy=np.sin(lat)
    distance=np.arccos(clamp((dz*np.cos(az)+dy*np.sin(az)+1)*.5)*2-1)
    theta=np.arctan2(dy*np.cos(az)-dz*np.sin(az),dx)
    def cloud(nx,ny,x=u,y=v):
        t=rng.random((ny,nx),dtype=np.float32)
        i=np.floor(x*nx).astype(int)
        j=np.floor(y*ny).astype(int)
        s,tau=smooth(x*nx-i),smooth(y*ny-j)
        def row(j):
            return t[j%ny,i%nx]*(1-s)+t[j%ny,(i+1)%nx]*s
        return row(j)*(1-tau)+row(j+1)*tau

    # Deep space, northern arc, ember-colored air above the horizon and indigo below.
    def color(c):return np.array(c,dtype=np.float32)
    def mix(a,b,m):return a+(b-a)*m[...,None]
    def glow(c,n):return color(c)*n[...,None]
    rgb=mix(color([8,12,35]),color([51,63,119]),smooth((v-.03)/.40))
    wake=cloud(7,11)*.047+.014*np.sin(7*lon)
    veil=(cloud(8,37,u,v+wake)+.45*cloud(32,81)+.18*cloud(74,250))
    arc=v-.21-.07*np.sin(lon+.7)-.025*veil
    rgb=rgb+glow([24,17,38],np.exp(-np.abs(arc)*36)*veil*cs)
    rgb+=glow([21,50,76],np.exp(-np.abs(arc-.038)*57)*veil*cs)
    rgb=mix(rgb,color([143,87,132]),smooth((v-.348)/.128))
    rgb=mix(rgb,color([241,156,104]),smooth((v-.451)/.064))
    rgb=mix(rgb,color([55,46,93]),smooth((v-.503)/.061))
    rgb=mix(rgb,color([13,17,39]),smooth((v-.53)/.225))
    rgb+=glow([8,7,12],veil*smooth((v-.52)/.2)*cs)
    # Stars keep constant density per solid angle. A handful carry diffraction points.
    for j in range(2800):
        x=int(rng.integers(5,w-5))
        y=int(rng.integers(7,int(.442*h)))
        if rng.random()>cs[y,0] or distance[y,x]<.224:continue
        z=rng.random()**4
        strength=(.15+z)*(1-smooth((y/h-.276)/.17))
        radius=4 if z>.958 else 1
        yy,xx=np.mgrid[-radius:radius+1,-radius:radius+1]
        power=140*np.exp(-(xx*xx+yy*yy)/(.46+z*.32))
        if radius==4:power+=75*(np.exp(-abs(yy)*4-abs(xx)*.64)+np.exp(-abs(xx)*4-abs(yy)*.64))
        rgb[y-radius:y+radius+1,x-radius:x+radius+1]+=glow([1,.91,.82] if j%3 else [.62,.77,1],strength*power)
    # Distant cloud banks with lower, cool cores and a thin gold rim.
    for level,scale in enumerate((12,21,27,40)):
        plane=v-.427-.033*level
        wave=cloud(scale,6,u,plane)*.034+.005*np.sin(8*lon+level)
        field=sum(cloud(scale*(2**i),scale*3*(2**i),u,plane+wave)*(.51**i) for i in range(6))
        edge=field-.974-(plane-.018)**2*380
        bank=smooth(edge*9)
        shadow=color([69-12*level,55-7*level,99-10*level])
        body=shadow+glow([54,35,34],np.exp(-np.maximum(0,edge)*9))
        rgb=mix(rgb,body,bank*.82)
        rgb+=glow([43,28,17],np.exp(-abs(edge)*28)*smooth((.027-plane)/.019))
    # A dark disc over separate corona streamers. All distances here are angular.
    def pulse(q):return (1+np.cos(q))*.5
    r=distance-.139
    a=r.clip(0)
    rays=.08*pulse(theta*134+1.83)+.19*pulse(theta*27+.2)+.23*pulse(theta*13-1.42)+.26*pulse(theta*6+.5)
    rays+=1.16*pulse(2*theta-.71)**96+.3*pulse(8*theta+.87)**20
    rgb+=glow([104,45,16],np.exp(-a*6.8))
    rgb+=glow([145,77,33],rays*np.exp(-a*20/(.76+rays)))
    rgb+=glow([225,138,72],np.exp(-a*65))
    rgb+=glow([84,135,200],np.exp(-a*177))
    disc=color([14,13,33])+glow([30,15,15],np.exp(np.minimum(0,r)*42))
    rgb=mix(rgb,disc,1-smooth((r+.004)/.003))
    # Diamond flash, tilted to avoid any cross or written symbol.
    flash=np.hypot(dx-.139*np.cos(.74),dy*np.cos(az)-dz*np.sin(az)-.139*np.sin(.74))
    rgb+=glow([250,238,193],np.exp(-flash*90)*(distance<.28))
    rgb+=rng.uniform(-.72,.72,(h,w,1))
    p=UNITY/'Environment/Arena/Textures/DE_Eclipse_Corona.png'
    png(p,np.rint(rgb.clip(0,255)).astype(np.uint8))
    mark('Arena · Eclipse panorama','Generated',p)
