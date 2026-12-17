"""Nine original camp guardians. Weighted, articulated mesh, independent NLA takes and FBX."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from form import *
from motion import rot,env,soft
from routes import REALMS
from math import radians
import random
KINDS={
    'Harpy':(0,False,'7E657D','D69161','D4EBF2'),
    'Cyclops':(0,True,'C38663','572F36','B6BCCA'),
    'Kappa':(1,False,'54A788','18454D','D0D680'),
    'Oni':(1,True,'B43D46','272847','76BCD2'),
    'Condor':(2,False,'52457D','202336','F4E0C2'),
    'Puma':(2,False,'E69D4E','90424B','FFF0C5'),
    'Amaru':(2,True,'3A695B','383733','EBB843'),
    'Scarab':(3,False,'24B7AE','122B57','FFE269'),
    'Sphinx':(3,True,'CE8752','133153','FCD788')}
HOME=UNITY/'Environment/Guardians'
CACHE=CHECK/'Practice/Guardians'
def location(name):return HOME/REALMS[KINDS[name][0]]/name

class Beast(Mesh):
    def __init__(self,name):
        super().__init__()
        self.name=name;self.boss=KINDS[name][1]
        self.n,self.t=(13,7) if self.boss else (8,4)
        self.bones={}
        self.joint('Root',(0,0,0),None)
    def joint(self,name,a,parent='Body'):
        self.bones[name]=(V(a),parent)
        return name
    def oval(self,p,r,color,bone='Body',q=None,n=0,t=0):
        self.orb(p,r,color,bone,n or self.n,t or self.t,q,smooth=False)
    def rod(self,p,q,a,b,color,bone='Body',n=0):
        self.bar(p,q,a,color,bone,n or self.n,b,False)
    def ring(self,p,r,t,k,bone,axis=Z):
        self.hoop(p,r,t,k,bone,self.n+2,6 if self.boss else 4,axis)
    def diamond(self,p,w,h,color,bone,axis=Y):
        a=V(p)
        self.panel([a+Z*h,a+X*w,a-Z*h,a-X*w],color,bone,.033,axis)
    def rig(self):
        data=bpy.data.armatures.new(self.name+' joints')
        rig=bpy.data.objects.new('Armature',data)
        bpy.context.collection.objects.link(rig)
        bpy.context.view_layer.objects.active=rig;rig.select_set(True)
        bpy.ops.object.mode_set(mode='EDIT')
        for k,(p,parent) in self.bones.items():
            b=data.edit_bones.new(k)
            b.head=p;b.tail=p+Z*.22
            if parent:b.parent=data.edit_bones[parent]
            b.align_roll(Y)
        bpy.ops.object.mode_set(mode='OBJECT')
        return rig

def wings(m,p,w,shade='cloth',tip='ivory',count=9):
    for s in (-1,1):
        a=V(p);a.x*=s
        limb=m.joint('Wing'+str(s),a)
        elbow=a+V((s*w*.56,.03,w*.28))
        end=elbow+V((s*w*.37,w*.24,.069*w))
        finger=m.joint('Quill'+str(s),elbow,limb)
        m.rod(a,elbow,w*.13,w*.085,shade,limb,8)
        m.rod(elbow,end,w*.09,w*.03,'gold',finger,7)
        for j in range(count):
            f=j/(count-1)
            base=a.lerp(elbow,f*2) if f<.5 else elbow.lerp(end,(f-.5)*2)
            k=limb if f<.5 else finger
            def feather(u,t):
                return base+V((w*s*u,w*t,w*(-.14*t-.02)))
            m.panel([base+V((-w*.056*s,0,0)),feather(.078,.018),feather(.17+.17*f,.34),
                     feather(.06+f*.39,.61-.23*f),feather(.014+.178*f,.34)],tip if j%3==0 else shade,k,.066,Z)
            m.panel([base+V((-w*.056*s,0,.07)),feather(.095,0)+Z*.067,
                     feather(.15+.09*f,.23)+Z*.08,feather(.03+f*.17,.33)+Z*.064],shade if j%3==0 else 'hair',k,.067,Z)
        m.ring(elbow,w*.103,.024,'gold',finger,Y)
def bird(m):
    harpy=m.name=='Harpy'
    m.joint('Body',(0,0,1.16),'Root')
    m.joint('Head',(0,-.28,1.47))
    m.oval((0,.02,1.24),(.38,.51,.43),'skin')
    wings(m,(.23,-.1,1.37),1.245 if harpy else 1.46,'cloth' if harpy else 'hair','ivory',8)
    for j in range(-2,3):
        m.panel([(-.08,.34,1.31),(.08,.34,1.31),(.14+j*.168,1.13-.066*abs(j),1.13),
                 (j*.19,1.29-.09*abs(j),1.06),(-.14+j*.171,1.13-.064*abs(j),1.13)],'hair' if j%2 else 'cloth','Body',.06,Z)
    m.ring((0,-.23,1.48),.274,.113,'ivory','Body')
    m.oval((0,-.397,1.68),(.251,.255,.243),'ivory' if harpy else 'copper','Head')
    if harpy:
        for j in range(5):
            a=j-2
            m.rod((.072*a,-.26,1.71),(.17*a,.057,1.92-.039*abs(a)),.093,.019,'hair','Head',6)
        m.diamond((0,-.637,1.869),.054,.121,'gold','Head')
    else:
        m.rod((0,-.56,1.67),(0,-.86,1.61),.125,.073,'gold','Head',7)
        m.rod((0,-.84,1.62),(0,-.83,1.49),.073,.006,'edge','Head',6)
        m.oval((0,-.41,1.89),(.079,.21,.117),'lips','Head',n=6,t=3)
    for s in (-1,1):
        m.oval((.108*s,-.619,1.736),(.075,.038,.044),'ink','Head',rot(0,-16*s,0),6,3)
        m.oval((.106*s,-.653,1.739),(.036,.012,.021),'light','Head',n=5,t=3)
        leg=m.joint('Foot'+str(s),(.135*s,0,1.014))
        m.rod((.13*s,.02,1.043),(.165*s,.21,.69),.129,.065,'skin',leg,6)
        m.rod((.165*s,.21,.71),(.15*s,-.07,.444),.059,.048,'gold',leg,6)
        for j in range(3):
            m.rod((s*.15,-.062,.45),(s*.15+.103*(j-1),-.241,.348),.041,.006,'edge',leg,5)
    m.diamond((0,-.509,1.19),.12,.165,'gold','Body')
    for s in (-1,1):
        bone='Wing'+str(s)
        m.oval((.65*s,.014,1.628),(.21,.17,.084),'gold',bone,rot(0,-25*s,0),8,4)
        m.oval((.63*s,.017,1.695),(.112,.108,.061),'light',bone,n=7,t=3)

def scarab(m):
    m.joint('Body',(0,0,.51),'Root')
    m.joint('Head',(0,-.47,.48))
    # Keep the top at 0.97 m and clear the riser between the front and
    # middle claws. The abdomen sits inside the same articulated shell.
    m.oval((0,.1,.58),(.603,.735,.39),'hair')
    for s in (-1,1):
        cover=m.joint('Wing'+str(s),(.06*s,-.21,.81))
        m.oval((.267*s,.13,.735),(.324,.65,.241),'skin',cover,rot(0,17*s,0),10,5)
        for j in range(3):
            m.rod((.061*s,.33*j-.32,.97-.021*abs(j-1)),(.55*s,.35*j-.37,.77-.061*abs(j-1)),
                  .033,.04,'gold',cover,6)
        for j in range(3):
            a=(s*.42,.42*(j-1),.49)
            limb=m.joint('Foot'+str(s)+'_'+str(j),a)
            knee=(s*.78,.63*(j-1),.38)
            end=(s*.93,.78*(j-1),.046)
            m.rod(a,knee,.105,.061,'cloth',limb,6)
            m.rod(knee,end,.094,.013,'edge',limb,6)
            m.oval(knee,.106,'gold',limb,n=6,t=3)
        m.rod((s*.188,-.69,.41),(s*.275,-1,.67),.133,.036,'gold','Head',6)
        m.rod((s*.275,-1,.67),(s*.092,-1.08,.78),.071,.008,'gold','Head',6)
    m.oval((0,-.62,.551),(.401,.342,.266),'cloth','Head')
    m.oval((0,-.144,.981),(.207,.228,.114),'copper',n=9,t=4)
    m.ring((0,-.144,.989),.201,.037,'gold','Body')
    for j in range(9):
        v=V((sin(j*TAU/9),cos(j*TAU/9),0))
        m.rod(v*.22+V((0,-.144,.989)),v*.388+V((0,-.144,.973)),.052,.029,'edge','Body',7)
    for s in (-1,1):m.oval((.174*s,-.897,.611),(.075,.06,.084),'light','Head',n=6,t=3)

def biped(m):
    oni=m.name=='Oni';kappa=m.name=='Kappa'
    size=1 if kappa else 1.9
    m.joint('Body',(0,0,.71),'Root')
    m.joint('Head',(0,0,1.34))
    m.stack([(.53,.33,.218),(.799,.36,.28),(.98,.455,.304),(1.24,.521,.331),(1.39,.25,.22)],'skin','Body',m.n,True)
    m.oval((0,-.03,1.646),(.349,.331,.365),'skin','Head')
    m.stack([(.47,.454,.315),(.671,.374,.287),(.803,.359,.276)],['trim','cloth'],'Body',m.n,False)
    m.ring((0,0,.775),.337,.058,'gold','Body')
    m.diamond((0,-.342,.748),.11,.142,'gold','Body')
    if kappa:
        m.oval((0,.266,1.074),(.503,.261,.569),'hair')
        m.ring((0,.443,1.089),.365,.06,'ivory','Body',Y)
        m.oval((0,-.318,1.525),(.239,.227,.077),'gold','Head',n=7,t=3)
        m.ring((0,-.011,1.935),.281,.058,'ivory','Head')
        m.oval((0,-.012,1.95),(.248,.247,.042),'light','Head',n=8,t=3)
        for j in range(9):
            a=2.4*j
            m.rod((.25*sin(a),.24*cos(a),1.889),(.438*sin(a),.409*cos(a),1.798),.07,.006,'hair','Head',5)
    else:
        m.oval((0,-.203,1.498),(.292,.228,.19),'skin','Head')
        m.oval((0,-.398,1.474),(.211,.051,.079),'ink','Head')
        m.oval((0,-.389,1.584),(.118,.103,.078),'skin','Head')
        if oni:m.oval((0,.139,1.771),(.379,.334,.319),'hair','Head')
        else:
            # The smith has a low bronze circlet, basalt shoulder and a dense curled beard.
            m.ring((0,-.026,1.895),.285,.038,'gold','Head')
            m.diamond((0,-.314,1.929),.071,.092,'light','Head')
            for j in range(-4,5):
                x=.071*j
                m.sweep([(x,-.286+.009*j*j,1.52),(x,-.429+.01*j*j,1.366),
                         (x*.78,-.458,1.207+.026*abs(j)),(x*.61,-.413,.983+.049*abs(j))],
                        [.07,.099,.093,.013],'hair','Head',8)
                m.oval((x,-.403+.007*j*j,1.342),(.078,.092,.09),'hair','Head',n=7,t=4)
            for j in range(3):
                m.box((.514+j*.105,.061,1.477-j*.102),(.396,.654,.185),'copper','Arm1',rot(0,17+10*j,0),.067)
                m.rod((.59+.107*j,-.251,1.523-.125*j),(.43+.093*j,-.251,1.58-.115*j),.049,.051,'gold','Arm1')
            m.oval((0,-.402,.699),(.155,.075,.146),'gold',n=9,t=5)
        for j in range(9 if oni else 0):
            a=j*TAU/9
            m.rod((.244*sin(a),.18+.187*cos(a),1.916),(.445*sin(a),.32+.314*cos(a),2.048+.154*cos(a)),.129,.014,'hair','Head',8)
        m.ring((0,.02,1.253),.424,.051,'gold','Body')
        for j in range(9):
            a=(j-4)*.38
            m.oval((.435*sin(a),-.371*cos(a),1.21-.056*cos(a)),.071,'light' if oni else 'ivory','Body',n=7,t=4)
    for s in (-1,1):
        if not kappa:
            if oni:m.rod((.161*s,-.435,1.393),(.204*s,-.459,1.575),.047,.007,'ivory','Head',8)
            m.oval((s*.197,-.202,1.83),(.184,.122,.069),'hair','Head',rot(0,-23*s,0))
            m.ring((.387*s,0,1.542),.098,.02,'gold','Head',Y)
            if oni:m.rod((s*.298,.012,1.6),(s*.53,.073,1.784),.105,.023,'skin','Head')
            else:m.oval((s*.343,.012,1.591),(.083,.054,.115),'skin','Head')
        if oni or kappa:
            m.oval((.15*s,-.309,1.716),(.106,.057,.065),'ink','Head',rot(0,-19*s,0))
            m.oval((.119*s,-.347,1.717),(.058,.026,.046),'light','Head',n=7,t=3)
            if oni:m.sweep([(.19*s,-.148,1.929),(.3*s,-.184,2.127),(.329*s,-.154,2.357)],[.103,.069,.006],'ivory','Head',9,True)
        elif s==1:
            m.ring((0,-.315,1.754),.139,.049,'leather','Head',Y)
            m.oval((0,-.339,1.756),(.135,.096,.137),'ivory','Head')
            m.oval((0,-.421,1.747),(.067,.035,.079),'light','Head')
            m.oval((0,-.454,1.744),(.032,.015,.049),'ink','Head')
        arm=m.joint('Arm'+str(s),(.418*s,0,1.235))
        m.oval((.482*s,.01,1.204),(.226,.236,.226),'cloth',arm)
        m.rod((s*.52,0,1.192),(s*.712,-.043,.839),.179,.139,'skin',arm)
        hand=m.joint('Hand'+str(s),(s*.712,-.043,.839),arm)
        m.rod((s*.712,-.043,.839),(s*.753,-.335,.701),.173,.131,'skin',hand)
        m.rod((s*.735,-.141,.781),(s*.753,-.282,.729),.179,.167,'trim',hand)
        m.oval((s*.752,-.385,.689),(.173,.162,.143),'skin',hand)
        if not kappa:
            for j in range(3):
                m.oval((s*.75+(j-1)*.083,-.503,.667),(.053,.092,.065),'skin',hand,n=7,t=4)
                m.rod((.399*s+s*j*.093,.041,1.368),((.4+j*.16)*s,.07,1.562-.042*j),.069,.002,'gold',arm,7)
        leg=m.joint('Foot'+str(s),(.191*s,0,.581))
        m.rod((.191*s,0,.622),(.255*s,-.094,.337),.163,.12,'skin',leg)
        m.rod((.255*s,-.094,.371),(.292*s,.003,.106),.151,.11,'leather',leg)
        m.oval((.292*s,-.09,.11),(.159,.238,.111),'hair',leg)
        m.rod((.261*s,-.074,.324),(.263*s,-.058,.282),.154,.153,'gold',leg,7)
        if not kappa:
            # Beaten shoulder plates, articulated bracers and greaves.
            m.oval((s*.527,-.008,1.336),(.269,.261,.124),'hair' if oni else 'cloth',arm,rot(0,s*19,0))
            m.ring((s*.539,-.008,1.312),.238,.022,'gold',arm,unit((.24*s,0,1)))
            m.oval((s*.297,-.186,.292),(.127,.083,.192),'cloth',leg)
            m.diamond((s*.288,-.27,.309),.081,.13,'gold',leg)
            for j in range(4):
                a=j*.48-.72
                m.oval((s*(.564+.199*sin(a)),-.211*cos(a)-.027,1.318),.043,'gold',arm,n=6,t=3)
            m.ring((s*.742,-.193,.765),.161,.024,'gold',hand,unit((.01,-.8,-.4)))
            m.oval((s*.742,-.216,.936),(.071,.083,.052),'light',hand,n=7,t=4)
            m.rod((s*.072,-.26,.71),(s*.367,-.126,.646),.044,.027,'gold','Body')
    scale=Matrix.Diagonal(V((1.22,1.13,1.025))) if m.name=='Cyclops' else Matrix.Identity(3)
    m.v=[tuple(scale@V(v)*size) for v in m.v]
    m.bones={k:(scale@p*size,a) for k,(p,a) in m.bones.items()}

def feline_face(m,c,great=False):
    c=V(c);b='Head'
    m.oval(c,(.323,.314,.302),'skin',b)
    for s in (-1,1):
        if not great:
            m.oval(c+V((.235*s,.025,.203)),(.131,.078,.148),'hair',b,n=7,t=3)
            m.oval(c+V((.235*s,-.038,.21)),(.071,.031,.082),'ivory',b,n=6,t=3)
        m.oval(c+V((s*.134,-.266,.04)),(.087,.027,.049),'ink',b,rot(0,-21*s,0))
        m.oval(c+V((s*.127,-.284,.041)),(.051,.022,.026),'light',b,rot(0,-21*s,0),6,3)
        m.oval(c+V((s*.084,-.263,-.083)),(.117,.149,.109),'ivory',b)
        m.rod(c+V((s*.119,-.33,-.122)),c+V((s*.123,-.372,-.234)),.046,.008,'ivory',b,6)
        if great:
            m.oval(c+V((s*.156,-.221,.112)),(.112,.073,.047),'hair',b,rot(0,-17*s,0))
            for j in range(5):
                m.rod(c+V((s*.28,-.051,.08-j*.058)),c+V((s*.362,-.244,.011-j*.091)),.07,.007,'ivory',b,7)
    m.oval(c+V((0,-.376,-.029)),(.093,.053,.056),'ink',b)
    m.diamond(c+V((0,-.317,.164)),.057,.093,'gold',b)

def cat(m):
    big=m.boss
    m.joint('Body',(0,0,.745),'Root')
    m.joint('Head',(0,-.491,.931))
    m.oval((0,0,.691),(.35,.707,.31),'skin')
    m.oval((0,-.352,.842),(.382,.368,.406),'skin')
    m.oval((0,.428,.721),(.331,.351,.311),'skin')
    feline_face(m,(0,-.663,1.03))
    m.ring((0,-.473,.91),.302,.055,'gold','Body',unit((0,-1,.75)))
    for s in (-1,1):
        for j in (0,1):
            a=(.265*s,.431 if j else -.434,.728)
            leg=m.joint('Foot'+str(s)+'_'+str(j),a)
            knee=(.273*s,a[1]+(.164 if j else .049),.317)
            m.oval(a,(.17,.232,.241),'skin',leg)
            m.rod(a,knee,.151,.108,'skin',leg)
            m.rod(knee,(.286*s,a[1],.113),.109,.083,'skin',leg)
            m.oval((.286*s,a[1]-.068,.098),(.131,.172,.099),'ivory',leg)
            if big:
                m.rod((.271*s,a[1]+.039,.21),(.284*s,a[1],.13),.112,.106,'gold',leg)
                for n in range(3):
                    m.rod((.278*s+(n-1)*.074,a[1]-.191,.089),(.288*s+(n-1)*.074,a[1]-.281,.033),.042,.004,'gold',leg,7)
    pts=[(0,.592,.792),(.031,.879,.81),(.157,1.142,1.079),(.29,1.27,1.173),(.42,1.244,1.055)]
    for j in range(4):
        k=m.joint('Tail'+str(j),pts[j],'Tail'+str(j-1) if j else 'Body')
        m.rod(pts[j],pts[j+1],.061,.062,'skin' if j<3 else 'hair',k,7)
    if big:
        wings(m,(.29,0,.992),1.14,'cloth','gold',11)
        m.oval((0,-.567,1.183),(.426,.221,.347),'hair','Head')
        for s in (-1,1):
            for j in range(7):
                z=1.29-j*.092
                m.rod((s*.289,-.62,z),(s*(.41-.01*j),-.56,z-.089),.136,.143,'gold' if j%2==0 else 'cloth','Head',7)
        m.ring((0,-.695,1.381),.243,.032,'gold','Head')
        m.oval((0,-.869,1.387),(.089,.075,.15),'light','Head')
        for j in range(11):
            t=(j-5)*.262
            v=V((.361*sin(t),-.39-.348*cos(t),.79+.106*abs(sin(t))))
            m.oval(v,(.06,.087,.119),'gold' if j%2 else 'cloth','Body',rot(-24,0,t*57),8,4)
            m.oval(v-Z*.083,.045,'light','Body',n=6,t=3)
        m.v=[tuple(V(v)*2.22) for v in m.v]
        m.bones={k:(p*2.22,a) for k,(p,a) in m.bones.items()}

def amaru(m):
    m.joint('Body',(0,0,1.36),'Root')
    # River coil. Each tessellated course is seated tangent to the spine.
    pts=[]
    for j in range(19):
        t=j/18;a=t*TAU*1.11+.68
        pts.append(V(((1.36-.21*t)*sin(a),(.96+.13*t)*cos(a)+.21,
                      .176+.315*min(1,t*1.41)+.58*t**4)))
    pts.extend([V((.494,.19,1.17)),V((0,.36,1.62)),V((0,.18,2.09)),V((0,-.35,2.5))])
    for j,(a,b) in enumerate(zip(pts,pts[1:])):
        width=.134+min(1,j/12)*.315
        bone='Body' if j>=18 else 'Root'
        m.rod(a,b,width,width+.016,'skin',bone,11)
        m.oval(a,(width*1.04,)*3,'skin',bone,n=10,t=5)
        forward=unit(b-a)
        u=unit(forward.cross(Z if abs(forward.z)<.89 else Y))
        v=unit(forward.cross(u))
        if j in (1,6,11,16,20):m.ring(a,width*1.03,.032,'gold',bone,b-a)
        for i in range(10):
            w=TAU*(i+.5*(j%2))/10
            n=cos(w)*u+sin(w)*v
            tangent=unit(forward.cross(n))*width*.31
            ctr=a.lerp(b,.45)+n*(width+.048)
            along=forward*(a-b).length*.54
            k='gold' if (2*i+j)%7<2 else ('hair','skin','shadow')[(i+j)%3]
            m.panel([ctr+along*.87,ctr+along*.56+tangent,ctr-along*.4+tangent,
                     ctr-along*1.23,ctr-along*.4-tangent,ctr+along*.56-tangent],
                    k,bone,.071,-n)
    m.joint('Head',(0,-.35,2.475))
    b='Head'
    m.oval((0,-.606,2.641),(.615,.554,.534),'skin',b)
    m.oval((0,-1.051,2.372),(.383,.346,.175),'gold',b)
    m.oval((0,-1.077,2.421),(.362,.369,.114),'ink',b)
    for s in (-1,1):
        # Paired rounded ears, wide cheek arches, split muzzle and short fangs.
        m.oval((.458*s,-.504,3.023),(.197,.13,.217),'gold',b,rot(0,24*s,0))
        m.oval((.458*s,-.601,3.022),(.123,.062,.151),'hair',b)
        m.oval((.436*s,-.817,2.591),(.199,.217,.261),'hair',b)
        m.oval((.31*s,-1.025,2.781),(.176,.083,.109),'ink',b,rot(0,-17*s,0))
        m.oval((.304*s,-1.088,2.781),(.116,.047,.072),'light',b,rot(0,-17*s,0))
        m.oval((.297*s,-1.131,2.781),(.023,.016,.057),'ink',b,n=7,t=4)
        m.rod((.205*s,-1.112,2.856),(.534*s,-.712,2.97),.083,.137,'gold',b)
        m.oval((.175*s,-1.157,2.575),(.235,.236,.182),'ivory',b)
        m.rod((.252*s,-1.287,2.496),(.23*s,-1.319,2.222),.069,.015,'ivory',b)
        for j in range(3):
            m.diamond((s*(.469+.049*j),-1.006+j*.039,2.587-j*.071),.046,.074,'gold',b)
            m.oval((s*(.125+.061*j),-1.39,2.584-j*.027),.019,'hair',b,n=6,t=3)
    m.oval((0,-1.312,2.657),(.166,.136,.096),'ink',b)
    m.diamond((0,-1.087,2.941),.159,.211,'gold',b)
    m.diamond((0,-1.102,2.941),.083,.132,'cloth',b)

MODELS={'Harpy':bird,'Condor':bird,'Kappa':biped,'Oni':biped,'Cyclops':biped,'Scarab':scarab,'Sphinx':cat,'Puma':cat,'Amaru':amaru}

def create_shape(name):
    m=Beast(name)
    MODELS[name](m)
    # Rest the actual shell, paws, claws or coil on the FBX origin. Retain
    # the shape and relative joint placements, including the flight rigs.
    low=min(v[2] for v in m.v)
    m.v=[tuple(V(v)-Z*low) for v in m.v]
    m.bones={k:(p-Z*low if parent else p,parent) for k,(p,parent) in m.bones.items()}
    tri=sum(len(f)-2 for f in m.f)
    print('TRIANGLES',name,tri,flush=True)
    return m,tri
if __name__=='__main__' and 'Measure' in sys.argv:
    for name in KINDS:create_shape(name)

def key_pose(m,clip,t):
    turn=TAU*t
    hit=env(t,0,.32,.37,1) if clip=='HitReact' else 0
    step=sin(turn) if clip=='Run' else 0
    attack=clip=='Attack';special=clip=='Special'
    beat=.67 if special else .52
    back=env(t,0,beat-.16,beat-.12,beat) if attack or special else 0
    strike=env(t,beat-.15,beat,beat+.069,1) if attack or special else 0
    fall=soft((t-.13)/.85) if clip=='Death' else 0
    fly=m.name in ('Condor','Harpy')
    coiled=m.name=='Amaru'
    scale=1.45 if m.boss else 1
    beat=sin(turn*(2 if fly else 1))
    leap=(.54 if special else .094)*back
    offset=V((0,scale*(.078*back-.19*strike+.117*hit),
              leap+(.106*beat if fly else .069*abs(step))))
    # Root stays in place. Oscillation, a brief attack lunge and the fall remain local to the skeleton.
    pose={'Root':rot(0,0,0),
          'Body':rot(2*beat+13*back-19*strike-5*hit,5*step+11*hit,(-13*back+17*strike)+step*6),
          'Head':rot(4*sin(turn+.3)+19*back-27*strike+14*hit,0,11*sin(turn)*(.67 if not coiled else 1.75))}
    for bone in m.bones:
        sign=-1 if '-' in bone else 1
        if bone.startswith('Wing'):
            flap=(26 if fly else 5)*sin(2*turn)
            pose[bone]=rot(0,sign*(flap-23*back+16*strike+41*fall),sign*(6*beat+8*back))
        if bone.startswith('Quill'):pose[bone]=rot(0,sign*16*sin(2*turn-.93),sign*(13*strike-13*back))
        if bone.startswith('Foot'):
            alt=-1 if bone.endswith('_1') else 1
            pose[bone]=rot(sign*alt*step*31+sign*6*back-13*fall,0,sign*4*step)
        if bone.startswith('Arm'):
            pose[bone]=rot(sign*step*32+(-72*back if special or sign<0 else -18*back)
                          +(-94*strike if special or sign>0 else 27*strike)+14*hit+43*fall,
                          sign*(-19*back-11*strike-22*fall),sign*(8*step+7*strike))
        if bone.startswith('Hand'):pose[bone]=rot(-42*back+11*strike-17*hit,sign*10*back,0)
        if bone.startswith('Tail'):pose[bone]=rot(6*beat,0,16*sin(turn-int(bone[-1])*.57))
    if fly:
        offset.z-=.728*fall
        pose['Body']=pose['Body']@rot(-27*fall,0,0)
    elif coiled:
        pose['Body']=pose['Body']@rot(-48*fall,16*fall,0)
        pose['Head']=pose['Head']@rot(11*fall,0,0)
    else:
        pose['Root']=rot(0,78*fall,0)
        offset.z+=fall*(.76 if m.boss else .405)
    return pose,offset

def bounds_at_frame(obj):
    mesh=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    coords=np.empty(3*len(mesh.vertices),dtype=np.float32)
    mesh.vertices.foreach_get('co',coords)
    return float(coords[2::3].min())

def animate_beast(m,rig,obj):
    ad=rig.animation_data_create()
    basis={b.name:b.matrix_local.to_quaternion() for b in rig.data.bones}
    actions={};take=[]
    counts=dict(Idle=60,Run=21,Attack=27,HitReact=13,Death=38)
    if m.boss:counts['Special']=45
    for name,n in counts.items():
        label=f'DE_{m.name}_Anim_{name}'
        act=bpy.data.actions.new(label);act.use_fake_user=True
        ad.action=act
        start={};delta=0;feedback=0;clearance=[]
        for j in range(n+1):
            pose,offset=key_pose(m,name,j/n)
            # The perch carries the weight. Let the body breathe, keep all
            # planted limbs still, and allow wing, tail and head animation.
            if name=='Idle':offset=V((0,0,0))
            if m.name=='Amaru':
                # The serpent rears above the same supporting coil.
                body=offset.copy();offset=V((0,0,0))
            else:body=V((0,0,0))
            for k in m.bones:
                b=rig.pose.bones[k]
                b.rotation_mode='QUATERNION'
                local=V((0,0,0))
                if k=='Root':local=offset
                if k=='Body':local=body
                if k.startswith('Foot') and name=='Idle':
                    rel=m.bones[k][0]-m.bones['Body'][0]
                    pose[k]=pose['Body'].inverted()
                    local=pose[k]@rel-rel
                b.rotation_quaternion=basis[k].inverted()@pose[k]@basis[k]
                b.keyframe_insert('rotation_quaternion',frame=j+1,group=k)
                if k.startswith('Foot') or k in ('Root','Body'):
                    b.location=basis[k].inverted()@local
                    b.keyframe_insert('location',frame=j+1,group=k)
            bpy.context.view_layer.update()
            # Evaluate all posed vertices. A tip or curled claw can be lower
            # than the anatomical ankle. Preserve the intentional boss leap.
            air=.54*env(j/n,0,.51,.55,.67) if name=='Special' and m.name!='Amaru' else 0.
            b=rig.pose.bones['Root']
            b.location+=basis['Root'].inverted()@(Z*(air-bounds_at_frame(obj)))
            b.keyframe_insert('location',frame=j+1,group='Root')
            bpy.context.view_layer.update()
            clearance.append(1000*(bounds_at_frame(obj)-air))
            for b in rig.pose.bones:
                if j==0:start[b.name]=b.tail.copy()
                d=(start[b.name]-b.tail).length
                feedback=max(feedback,d)
                if j==n:delta=max(delta,d)
        assert feedback>.01 and (name not in ('Idle','Run') or delta<.00001),(name,feedback,delta)
        ad.action=None
        tr=ad.nla_tracks.new();tr.name=label;strip=tr.strips.new(label,1,act)
        strip.name=label;strip.extrapolation='NOTHING';tr.mute=True
        actions[name]=act
        residual=max(abs(v) for v in clearance)
        print('CONTACT',m.name,name,'max residual mm',round(residual,6),flush=True)
        assert residual<.005,(m.name,name,residual)
        take.append(dict(clip=name,frames=n+1,seconds=round(n/30,5),travel=round(feedback,6),
                         endpoint=round(delta,7),supportErrorMm=round(residual,6)))
    return actions,take

def produce(name):
    sc=init()
    i,boss,skin,hair,copper=KINDS[name]
    folder=location(name)
    tex=folder/'Textures'/f'DE_{name}_Atlas.png'
    mats=atlas(name,REALMS[i],tex,dict(skin=skin,hair=hair,copper=copper))
    mark(name+' · Atlas','1024 px',tex)
    m,tri=create_shape(name)
    assert (8000<=tri<=15000 if boss else 1500<=tri<=4000)
    rig=m.rig()
    m.mi=[0]*len(m.f)
    obj=m.object('DE_'+name+'_Mantle',[mats[0]],rig)
    actions,clips=animate_beast(m,rig,obj)
    for tr in rig.animation_data.nla_tracks:tr.mute=False
    sc.frame_set(0)
    for b in rig.pose.bones:b.matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
    output=folder/'Models'/f'DE_{name}_Guardian.fbx'
    fbx([rig,obj],output,True)
    mark(name+' · Model',str(tri)+' triangles',output)
    for act in actions:mark(name+' · '+act,'Baked',output)
    for tr in rig.animation_data.nla_tracks:tr.mute=True
    rig.animation_data.action=actions['Idle'];sc.frame_set(1)
    stage=SRC/f'DE_{name}.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(stage),compress=True)
    mark(name+' · Source','Saved',stage)
    report=CACHE/(name+'.json')
    write_json(report,dict(id=name,region=REALMS[i],boss=boss,bones=len(m.bones),triangles=tri,
                           materials=len(obj.data.materials),texture=1024,clips=clips))
    mark(name+' · Movement','Verified',report)
if __name__=='__main__' and 'Measure' not in sys.argv:
    args=sys.argv[sys.argv.index('--')+1:]
    for name in args or list(KINDS):produce(name)
    if all((CACHE/(name+'.json')).exists() for name in KINDS):
        write_json(UA/'Editor/Art/Guardians.json',dict(items=[json.loads((CACHE/(n+'.json')).read_text()) for n in KINDS]))
