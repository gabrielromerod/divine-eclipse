using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace DivineEclipse.Menu
{
    public sealed partial class PrologueStage
    {
        Ribbons lights;
        readonly Color[] air={new(.93f,.47f,.27f),new(1,.42f,.13f),new(1,.32f,.48f),new(.98f,.55f,.18f)};
        readonly Color night=new(.205f,.142f,.32f);
        static readonly Vector3 U=Vector3.up;

        void Lens(Vector3 eye,Vector3 aim,float fov,float roll=0)
        {
            var facing=Quaternion.LookRotation(aim-eye,U)*Quaternion.Euler(0,0,roll);
            lens.transform.SetPositionAndRotation(eye,facing);
            float aspect=lens.aspect;
            float factor=Clamp((16f/9)/Max(1,aspect),1,1.32f);
            lens.fieldOfView=2*Mathf.Rad2Deg*Atan(Tan(.5f*fov*Deg2Rad)*factor);
            focusMark=Vector3.Distance(eye,aim);lights.Orient();
        }

        float focusMark;
        void Sun(int index,float eclipse,Vector3 axis,float size=.092f,float flash=0,float fog=.011f)
        {
            FrameLens(focusMark,eclipse);
            var tint=air[index];
            filmSky.SetColor("_Tint",tint);
            axis.Normalize();
            filmSky.SetVector("_Disc",new Vector4(axis.x,axis.y,axis.z,size));
            filmSky.SetFloat("_TimeOfDay",eclipse);filmSky.SetFloat("_Drift",time);
            RenderSettings.fogColor=Color.Lerp(night,tint,.48f-.2f*eclipse);
            RenderSettings.fogDensity=fog;
            RenderSettings.ambientSkyColor=Color.Lerp(new Color(.63f,.55f,.61f),new Color(.235f,.237f,.395f),eclipse);
            RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.64f,.47f,.43f),new Color(.25f,.228f,.34f),eclipse);
            RenderSettings.ambientGroundColor=Color.Lerp(new Color(.53f,.37f,.34f),new Color(.24f,.166f,.23f),eclipse);
            if(!sun)return;
            var back=approach[index];
            sun.transform.rotation=Quaternion.LookRotation(-back*.67f+Horizontal(back)*.44f-U*.64f);
            sun.color=Color.Lerp(Color.Lerp(Color.white,tint,.3f),Color.white,flash);
            sun.intensity=Lerp(1.68f,.77f,eclipse)+flash*1.85f;
        }
        void Card(int id,float age)
        {
            ui.FilmRealm=id<4?places[id]:"Sanctuary";
            ui.RealmOpacity=Ease(0,.4f,age)*(1-Ease(1.95f,2.5f,age));
        }
        void Photograph(string shot,float t,float p,bool cut)
        {
            if(cut)foreach(var actor in cast)actor.Hide();
            ui.FilmBlack=1-Ease(.04f,1.23f,time);
            Vector3 middle=U*.43f;
            switch(shot)
            {
                case "Penumbra":
                    float shadow=Ease(-1.5f,4.39f,t);
                    var gaze=new Vector3(0,.244f,1).normalized;
                    var place=new Vector3(0,8+1.8f*p,-19+8*p);
                    Sun(0,shadow,gaze,.134f,0,.008f);
                    Lens(place,place+gaze+Vector3.right*(p-.86f)*.093f-U*(.011f+.086f*p),Lerp(45,31,p));
                    break;
                case "Confluence":
                    var e=Quaternion.Euler(0,-13+17*p,0)*new Vector3(4,Lerp(63,29,p),Lerp(-53,-43,p));
                    Sun(0,1,new Vector3(.15f,.32f,1),.096f,0,.0103f);
                    Lens(e,U*1.25f,53);
                    lights.Ring(middle,5.32f,radiance,.45f,t*.2f);
                    for(int i=0;i<4;i++)
                    {
                        var start=-approach[i]*20f+middle;
                        lights.River(start,middle,t,hue[i],2f,.50f,i);
                    }
                    break;
                case "FourRoads":
                    Sun(3,1,new Vector3(0,.25f,-1),.09f,0,.0085f);
                    var eye=Quaternion.Euler(0,18-23*p,0)*new Vector3(-7,47+50*p,-11-7*p);
                    Lens(eye,Vector3.zero,56);
                    float entry=Ease(.03f,.89f,p);
                    lights.Ring(middle,5.68f,radiance,entry,t*.37f);
                    for(int i=0;i<4;i++)
                    {
                        Vector3 origin=courtyards[i];
                        var source=OnFloor(origin)+U*1.6f;
                        var end=Vector3.Lerp(source,middle,entry);
                        lights.River(source,end,t,hue[i],3.5f,1,i);
                        lights.Ray(source,end,.22f,hue[i],.79f);
                        lights.Flicker(end,3.4f,hue[i],.74f);
                    }
                    lights.Flicker(middle,8f,radiance,Ease(.74f,.95f,p));
                    break;
                case "Approach":
                case "LastStand":
                case "Seal":Sanctuary(shot,t,p,cut);break;
                default:
                    int id=shot[^1]-'0';
                    if(shot.StartsWith("Realm",StringComparison.Ordinal))Vista(id,t,p);
                    else if(shot.StartsWith("Journey",StringComparison.Ordinal))Travel(id,t,p,cut);
                    else Meeting(id,shot,t,p,cut);
                    break;
            }
        }

        void Vista(int i,float t,float p)
        {
            var forward=i==1?Vector3.right:approach[i];var side=Horizontal(forward);
            var site=OnFloor(monuments[i]);
            float distance=i==1?25:i==3?34:22;
            var point=site+U*(i==1?3.6f:3.15f);
            if(i==2)point+=side*4;
            var track=site+forward*(distance-5*p)+side*((i==1||i==3?-1:1)*(9-p*7))+
                U*(Lerp(10,6,p)+(i==3?4:0));
            Lens(track,point,47);
            Sun(i,Ease(-2.75f,2.26f,t),-forward+side*(i==2?.32f:-.33f)+U*.16f,.09f,0,.015f);
            Card(i,t);
        }

        void Meeting(int id,string shot,float t,float p,bool cut)
        {
            bool group=shot[0]=='C'&&shot[1]=='o';
            bool power=shot[0]=='P';
            float beat=group?t:power?4.9f+t:3.75f+t;
            var axis=approach[id];var side=Horizontal(axis);
            Vector3 middle=OnFloor(courtyards[id]);
            float flash=group?0:power?.44f:Exp(-Abs(p-.56f)*16);
            Sun(id,1,-axis+side*(id==1?-.33f:.35f)+U*.22f,.095f,flash,.029f);
            if(group)
            {
                float x=Lerp(-1.55f,1.23f,p);
                // Track inside the torii crossbeam throughout the shrine council.
                float dolly=id==2?Lerp(6.23f,5.64f,p):Lerp(7.47f,6.54f,p);
                var pos=middle+axis*dolly+side*x+U*Lerp(2.63f,1.65f,p);
                Lens(pos,middle+U*1.36f+side*.07f,id==2?51.5f:44);
                FrameLens(focusMark,1);
            }
            else
            {
                var hero=middle+side*.72f-axis*.2f;
                float index=power?(id%2==0?-1:1)*Lerp(1.5f,.19f,p):Lerp(-1.29f,.65f,p);
                var eye=hero+axis*(power?3.65f-p*.55f:3.22f+.34f*p)+side*index+U*(power?(id%2==0?.79f:1.7f):1.77f-p*1.02f);
                Lens(eye,hero+U*(power?1.41f:1.62f),power?39:38);
                FrameLens(focusMark,1);
            }
            var actor=Council(id,beat,cut,power);
            if(group)return;
            float glow=power?.84f:Ease(0,.63f,p);
            lights.Ring(actor.Head-axis*.79f+U*.14f,1.09f,hue[id],glow,-.5f*t,1);
            lights.Vow(actor.Feet,beat,hue[id],glow*.47f);
            var origin=actor.Head+U*.83f-axis*.45f;
            if(power)
            {
                float spark=Exp(-Abs(p-.56f)*7);
                lights.Ring(actor.Center-axis*.76f,1.55f,hue[id],.76f,t*.9f,1);
                lights.Flicker(actor.Head+axis*.44f+U*.78f,.47f,hue[id],spark);
            }
            lights.Flicker(origin,.66f,hue[id],glow*.62f);
            if(id==0)
            {
                float bolt=power?1:Ease(.22f,.49f,p)*(1-Ease(.61f,.83f,p));
                var pt=actor.Feet+U*2.39f-side*.89f;
                for(int k=0;k<15;k++)
                {
                    var next=pt+U*.37f+side*(.42f*Sin(k*4.3f+Floor(15*beat)));
                    lights.Ray(pt,next,.087f,hue[id],bolt);
                    pt=next;
                }
            }
        }
        void Travel(int id,float t,float p,bool cut)
        {
            var f=id switch {
                1=>new Vector3(.36f,0,-.93f).normalized,
                2=>new Vector3(-2,0,-1).normalized,
                _=>approach[id]
            };
            var side=Horizontal(f);
            var mark=OnFloor(gates[id]+f*(5.5f*t));
            float flank=id==2?-.18f:id==1?Lerp(-.29f,-.72f,p):id==3?-.31f:.27f;
            var offset=f*Lerp(5.9f,4.2f,p)+side*flank*(5.25f-p*1.76f);
            var eye=mark+offset+U*(1.82f+.69f*Cos(p*PI)+(id==1?1.4f:0));
            Lens(eye,mark+U*1.29f+f*.29f,40,1.15f*Sin(PI*p));
            Sun(id,1,-f+U*.27f,.09f,.08f,.021f);
            var runner=cast[id*4];
            runner.Act(mark,f,3,1,0,3,0,delta,cut);
            if(id==1)
            {
                // Half-cycle footfalls at the ford, on the surface of the water.
                for(int step=0;step<4;step++)
                {
                    float impact=.44f+step*.30f;
                    float age=t-impact;
                    if(age<0||age>.68f)continue;
                    var center=OnFloor(gates[id]+f*(impact*5.5f)+side*(step%2==0?.18f:-.18f));
                    center.y+=.092f;
                    var foam=new Color(.47f,.78f,.99f);
                    lights.Ring(center,.13f+1.33f*age,foam,1.25f*(1-age/.68f),0,2);
                    for(int n=0;n<9;n++)
                    {
                        var q=center+new Vector3(age*Sin(n*2.4f),age*(2.7f+.18f*n-8.6f*age),age*Cos(n*2.4f));
                        if(q.y>center.y)lights.Flicker(q,.034f,foam,.8f,1.16f);
                    }
                }
            }
            for(int k=1;k<18;k++)
            {
                var q=mark-f*(k*.145f)+U*(.9f+.031f*k)+side*(.52f*Sin(10*t-.65f*k));
                lights.Flicker(q,.063f,hue[id],(1-k/18f)*.58f);
            }
        }
        void Sanctuary(string shot,float t,float p,bool cut)
        {
            var center=OnFloor(Vector3.zero);
            bool walking=shot=="Approach";
            bool title=shot=="Seal";
            float beat=walking?t:title?t+5:t+2.5f;
            float distance=walking?Lerp(13.4f,3.45f,p):3.45f;
            if(walking)
            {
                var high=Quaternion.Euler(0,-20-17*p,0)*new Vector3(0,18-10*p,-15+p*6);
                Lens(high,center+U,50);
                Card(4,t);
            }
            else if(title)
            {
                var up=Quaternion.Euler(0,-21-9*p,0)*new Vector3(0,7+14*Ease(0,.8f,p),-8);
                Lens(up,center+U,52);
                ui.FilmBlack=.93f*Ease(0,.41f,p);
            }
            else
            {
                var low=Quaternion.Euler(0,52+21*p,0)*new Vector3(0,3.55f-p*1.14f,-8.1f);
                Lens(low,center+U*1.32f,43);
            }
            Sun(0,1,Vector3.forward+U*.22f,.092f,title?0:Ease(1.43f,2.49f,t)*.4f,.017f);
            for(int i=0;i<4;i++)
            {
                var actor=cast[i*4];
                var f=approach[i];
                var foot=OnFloor(-f*distance);
                float gesture=Ease(0,.77f,t);
                actor.Act(foot,f,walking?3:4,walking?1:gesture,t*.33f,-2,0,delta,cut);
                lights.Ring(foot+U*.05f,1.02f,hue[i],.85f,beat*.44f);
                if(!walking)
                    lights.River(actor.Center,center+U*1.79f,beat,hue[i],.81f,title?.74f:Ease(1.2f,1.86f,t),i);
            }
            lights.Ring(center+U*.13f,distance,radiance,.55f,-beat*.19f);
            lights.Flicker(center+U*1.8f,1.27f,radiance,walking?.55f:Ease(.77f,1.91f,t));
        }
    }
}
