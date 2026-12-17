using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Experience
{
    // The four marks use the same scale and stroke. No external icon font.
    public sealed class Seal : VisualElement
    {
        readonly int realm;
        readonly Color ink;
        public Seal(int realm,Color? tint=null)
        {
            this.realm=realm;
            ink=tint??new Color32(246,205,134,255);
            pickingMode=PickingMode.Ignore;
            generateVisualContent+=Paint;
        }
        void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;
            float s=Mathf.Min(contentRect.width,contentRect.height)*.49f;
            if(s<2||float.IsNaN(s))return;
            var center=contentRect.center;
            Vector2 Pt(float x,float y)=>center+s*new Vector2(x,y);
            void Line(params float[] pairs)
            {
                p.BeginPath();p.MoveTo(Pt(pairs[0],pairs[1]));
                for(int i=2;i<pairs.Length;i+=2)p.LineTo(Pt(pairs[i],pairs[i+1]));
                p.Stroke();
            }
            void Arc(float radius,float alpha=1)
            {
                var c=ink;c.a*=alpha;p.strokeColor=c;
                p.BeginPath();p.Arc(center,radius*s,0,360);p.Stroke();
                p.strokeColor=ink;
            }
            if(s>100)
            {
                p.strokeColor=ink;p.lineWidth=1.25f;Arc(.94f,.48f);Arc(.90f,.4f);
                Arc(.585f,.43f);Arc(.557f,.46f);
                for(int i=0;i<100;i++)
                {
                    float a=i*Mathf.PI/50,x=Mathf.Cos(a),y=Mathf.Sin(a);
                    float tip=i%5==0?.529f:.569f;
                    Line(x*.612f,y*.612f,x*tip,y*tip);
                    if(i%25!=0)continue;
                    Line(x*.54f,y*.54f,.44f*x-.038f*y,.44f*y+.038f*x,x*.32f,y*.32f,
                        .44f*x+.038f*y,.44f*y-.038f*x,x*.54f,y*.54f);
                }
                return;
            }
            p.strokeColor=ink;p.lineWidth=Mathf.Max(1,s*.027f);Arc(.81f,.6f);Arc(.91f,.26f);
            p.lineWidth=Mathf.Max(1.5f,s*.055f);
            switch(realm)
            {
                case 0: // lightning and a broken meander
                    Line(.22f,-.62f,-.27f,.04f,-.05f,.04f,-.23f,.62f,.28f,-.05f,.07f,-.05f,.22f,-.62f);
                    Line(-.49f,.09f,-.49f,-.25f,-.31f,-.25f);Line(.49f,-.09f,.49f,.25f,.31f,.25f);break;
                case 1: // winged sun
                    Arc(.19f);Line(-.63f,-.24f,-.25f,-.14f,0,-.31f,.25f,-.14f,.63f,-.24f);
                    for(int d=-1;d<=1;d+=2)
                    {
                        Line(.27f*d,0,.57f*d,-.06f,.32f*d,.23f,.12f*d,.27f,0,.52f);
                        Line(.38f*d,.16f,.29f*d,.36f);
                    }
                    break;
                case 2: // torii
                    Line(-.61f,-.38f,0,-.31f,.61f,-.38f);Line(-.51f,-.11f,.51f,-.11f);
                    Line(-.4f,.46f,-.31f,-.35f);Line(.4f,.46f,.31f,-.35f);Line(0,-.31f,0,-.12f);break;
                case 3: // Andean textile steps
                    for(int k=0;k<4;k++)
                    {
                        var v=new Vector2(Mathf.Cos(k*Mathf.PI/2),Mathf.Sin(k*Mathf.PI/2));
                        var u=new Vector2(-v.y,v.x);
                        p.BeginPath();p.MoveTo(center+s*(.58f*v-.21f*u));
                        foreach(var q in new[]{.58f*v+.21f*u,.39f*v+.21f*u,.39f*v+.39f*u,.21f*v+.39f*u,.21f*v+.58f*u})p.LineTo(center+s*q);
                        p.Stroke();
                    }
                    Line(-.16f,0,0,-.16f,.16f,0,0,.16f,-.16f,0);break;
                default:
                    Arc(.43f);p.lineWidth=Mathf.Max(1,s*.035f);
                    for(int i=0;i<12;i++)
                    {
                        float a=i*Mathf.PI/6,x=Mathf.Cos(a),y=Mathf.Sin(a),r=i%3==0?.99f:.68f;
                        Line(x*.51f,y*.51f,x*r,y*r);
                    }
                    break;
            }
        }
    }
}
