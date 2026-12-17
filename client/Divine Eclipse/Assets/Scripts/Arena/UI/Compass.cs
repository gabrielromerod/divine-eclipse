using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Arena.UI
{
    // Project east/north onto the same 45-degree axes as the isometric camera.
    internal static class Compass
    {
        static readonly Color Gold=new Color32(255,213,125,255);
        static readonly Color[] Lands={new Color32(59,93,142,255),new Color32(133,61,86,255),
            new Color32(30,103,91,255),new Color32(143,99,55,255)};
        static void Circle(Painter2D p,Vector2 at,float r,Color color,float outline=0)
        {
            p.BeginPath();p.Arc(at,r,0,360);
            if(outline>0){p.lineWidth=outline;p.strokeColor=color;p.Stroke();}
            else {p.fillColor=color;p.Fill();}
        }
        static void Segment(Painter2D p,Vector2 a,Vector2 b)
        {p.MoveTo(a);p.LineTo(b);}
        public static void Arrows(MeshGenerationContext ctx)
        {
            var p=ctx.painter2D;
            var b=ctx.visualElement.contentRect;
            for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI*.5f;
                var n=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var edge=new Vector2(n.y,-n.x)*7f;
                var at=b.center+n*(b.width*.36f);
                p.BeginPath();p.MoveTo(at-edge);p.LineTo(at+n*7);p.LineTo(at+edge);p.LineTo(at+n*2);p.ClosePath();
                p.fillColor=Gold;p.Fill();
            }
        }
        public static void Emblem(MeshGenerationContext ctx)
        {
            var p=ctx.painter2D;
            var b=ctx.visualElement.contentRect;
            Vector2 center=b.center;
            float r=b.width*.5f;
            if(r<1)return;
            Circle(p,center,r*.67f,Gold);
            Circle(p,center+Vector2.up*r*.14f,r*.59f,new Color32(14,22,42,255));
            Circle(p,center,r*.73f,Gold,1);
            p.BeginPath();p.strokeColor=Gold;p.lineWidth=1.4f;
            for(int i=0;i<24;i++)
            {
                float t=i*Mathf.PI/12;
                Vector2 v=new Vector2(Mathf.Cos(t),Mathf.Sin(t))*r;
                Segment(p,center+v*.81f,center+v*(i%3==0?1:.89f));
            }
            p.Stroke();Circle(p,center,2,Gold);
        }
        public static void Draw(MeshGenerationContext ctx,PracticeSession game)
        {
            if(game==null)return;
            var p=ctx.painter2D;
            Rect b=ctx.visualElement.contentRect;
            float r=b.width*.465f,half=game.Map.halfSize;
            if(r<1)return;
            Vector2 center=b.center;
            Vector2 Point(GroundPoint a)=>center+new Vector2(a.x+a.z,a.x-a.z)*(r/(2*half));
            Vector2[] bounds={center+Vector2.down*r,center+Vector2.right*r,center+Vector2.up*r,center+Vector2.left*r};
            for(int i=0;i<4;i++)
            {
                p.BeginPath();p.MoveTo(center);p.LineTo(bounds[i]);p.LineTo(bounds[(i+1)%4]);p.ClosePath();
                p.fillColor=Lands[i];p.Fill();
            }
            Site[] sites=game.Map.sites;
            p.BeginPath();p.lineWidth=r>100?1.8f:1;p.strokeColor=new Color(1,1,1,.24f);
            foreach(var road in game.Map.roads)Segment(p,Point(sites[road.start].point),Point(sites[road.end].point));
            p.Stroke();
            if(game.Clock.Combat)Circle(p,center,r*game.Clock.Radius/(half*Mathf.Sqrt(2)),Gold,1.7f);
            Circle(p,center,3,Gold);
            float scale=r/(half*Mathf.Sqrt(2));
            foreach(var m in game.Markers)
            {
                var at=Point(m.at);
                switch(m.kind)
                {
                    case MarkerKind.Sanctuary:Circle(p,at,m.radius*scale,new Color32(120,235,150,255),1.4f);break;
                    case MarkerKind.Altar:Circle(p,at,3,new Color32(190,120,255,255));Circle(p,at,m.radius*scale,new Color32(190,120,255,255),1.2f);break;
                    case MarkerKind.Loot:Circle(p,at,m.mine?5.2f:4.2f,m.mine?Color.white:Color.black);Circle(p,at,m.mine?3.6f:3f,new Color32(255,221,64,255));break;
                    case MarkerKind.Cache:
                        // Armor cache: a gold diamond, so every free reward on the map reads as gold.
                        p.BeginPath();p.MoveTo(at+Vector2.up*5);p.LineTo(at+Vector2.right*5);p.LineTo(at+Vector2.down*5);p.LineTo(at+Vector2.left*5);p.ClosePath();
                        p.fillColor=new Color32(255,214,64,255);p.Fill();p.strokeColor=Color.white;p.lineWidth=1.2f;p.Stroke();break;
                    case MarkerKind.Shop:Circle(p,at,4.2f,Color.white);Circle(p,at,3,new Color32(255,140,200,255));break;
                    case MarkerKind.LostRelic:Circle(p,at,3,new Color32(255,160,60,255));break;
                    case MarkerKind.Relic:Circle(p,at,4.5f,new Color32(255,90,90,255));Circle(p,at,6.5f,new Color32(255,90,90,255),1.4f);break;
                }
            }
            foreach(var u in game.Units)
            {
                if(u.Hero||u.Kind==Camp.Minor&&r<100)continue;
                // Static landmarks do not disclose unseen kills or target positions.
                Circle(p,Point(u.Home.point),u.Kind==Camp.Boss?3.5f:2,
                    u.Kind==Camp.Boss?Gold:u.Kind==Camp.Buff?Color.cyan:Color.white);
            }
            for(int i=game.Population-1;i>=0;i--)
            {
                var u=game.Units[i];
                if(!game.Sees(game.Player,u))continue;
                var at=Point(u.position);
                float size=i==0?4.4f:2.65f;
                Circle(p,at,size+1,Color.black);
                Circle(p,at,size,i==0?Color.white:game.Ally(game.Player,u)?Color.cyan:new Color(1,.36f,.27f));
            }
        }
    }
}
