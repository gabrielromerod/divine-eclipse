using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        static void Place(VisualElement el,float x,float y,float size)
        {
            el.style.position=Position.Absolute;el.style.width=size;el.style.height=size;
            el.style.left=x-size*.5f;el.style.top=y-size*.5f;
        }
        void Sky(bool title=false,bool single=false,string hero=null)
        {
            sky.style.backgroundColor=(Color)new Color32(9,10,28,255);
            Picture(sky,Art.Image("Firmament"),"fill cover");
            var sun=Picture(sky,Art.Image("Umbral"),"","eclipse");
            var ring=new Seal(4,new Color32(235,184,120,102));sky.Add(ring);
            var figures=new VisualElement[4];
            if(title||single)
            {
                var ids=title?new[]{"Ra","Inti","Zeus","Amaterasu"}:new[]{hero??"Zeus"};
                for(int i=0;i<ids.Length;i++)
                    {
                    string key="Invocation_"+ids[i];
                    var art=Art.Image(key);
                    if(!art)art=Resources.Load<Texture2D>("Journey/Champions/"+key);
                    figures[i]=Picture(sky,art,"fit",ids[i]);
                }
            }
            var mist=Picture(sky,Art.Image("Veil"),"fill");
            if(title)
            {
                mist.style.top=Length.Percent(-25);
                mist.style.bottom=0;
            }
            if(!title)mist.style.opacity=.87f;
            if(single)Picture(sky,Art.Image("Shade"),"fill");
            if(!title&&!single)Box(sky,"fill").style.backgroundColor=new Color(0.025f,.028f,.11f,.69f);
            var stars=new VisualElement[23];
            for(int i=0;i<stars.Length;i++)
            {
                var s=stars[i]=Box(sky);
                s.style.position=Position.Absolute;s.style.width=s.style.height=1+i%4;
                s.style.left=Length.Percent(i*73%100);s.style.top=Length.Percent(i*17%86+4);
                s.style.backgroundColor=(Color)new Color32(255,198,123,232);s.style.rotate=new Rotate(Angle.Degrees(45));
            }
            float oldW=0,oldH=0;
            void Frame(float t)
            {
                float w=sky.resolvedStyle.width,h=sky.resolvedStyle.height;
                if(float.IsNaN(h)||h<=0||w<=0)return;
                if(w!=oldW||h!=oldH)
                {
                    oldW=w;oldH=h;
                    float u=title?.5f:single?.68f:.72f;
                    float s=h*(title?.99f:1.25f);
                    Place(sun,w*u,h*(title?.295f:.37f),s);
                    Place(ring,w*u,h*(title?.295f:.37f),s*.78f);
                    if(title)
                    {
                        float d=Mathf.Min(w*.5f,h*.97f);
                        Place(figures[0],w*.5f-d*.71f,h*.458f,d*.87f);
                        Place(figures[1],w*.5f+d*.71f,h*.46f,d*.87f);
                        Place(figures[2],w*.5f-d*.36f,h*.532f,d*1.03f);
                        Place(figures[3],w*.5f+d*.36f,h*.54f,d*1.03f);
                    }
                    else if(single)Place(figures[0],w*.67f,h*.58f,h*1.15f);
                }
                sun.style.rotate=new Rotate(Angle.Degrees(t*1.3f));
                float pulse=1+.017f*Mathf.Sin(t*.76f);
                sun.style.scale=new Scale(new Vector3(pulse,pulse,1));
                ring.style.rotate=new Rotate(Angle.Degrees(-t*2));
                for(int i=0;i<figures.Length;i++)
                    if(figures[i]!=null)figures[i].style.translate=new Translate((i%2==0?-1:1)*Mathf.Sin(t*.25f)*4,Mathf.Cos(t*.44f+i)*2.6f);
                for(int i=0;i<stars.Length;i++)
                {
                    float p=Mathf.Repeat(.12f*t+i*.137f,1);
                    stars[i].style.opacity=Mathf.Sin(p*Mathf.PI)*.85f;
                    stars[i].style.translate=new Translate(12*Mathf.Sin(i+t*.86f),-80*p);
                }
            }
            RegisterTick(Frame);sky.schedule.Execute(()=>Frame(0));
        }
    }
}
