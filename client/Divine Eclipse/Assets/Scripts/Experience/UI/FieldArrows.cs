using DivineEclipse.Arena;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Experience
{
    // Use the same visible targets as the minimap. Never read hidden rival positions.
    public sealed class FieldArrows
    {
        readonly VisualElement parent;
        readonly List<Label> labels=new List<Label>();
        readonly List<Vector2> used=new List<Vector2>();
        readonly Color altar=new Color32(255,201,90,255),contract=new Color32(112,240,233,255),
            prize=new Color32(255,130,157,255),shelter=new Color32(167,226,130,255);
        public FieldArrows(VisualElement page){parent=page;}

        public static bool Project(Vector3 view,Vector2 size,out Vector2 edge)
        {
            edge=default;
            if(size.x<160||size.y<160||view.z>=0&&view.x>=0&&view.x<=1&&view.y>=0&&view.y<=1)return false;
            var dir=new Vector2((view.x-.5f)*size.x,(.5f-view.y)*size.y);
            if(view.z<0)dir=-dir;
            if(dir.sqrMagnitude<.001f)dir=Vector2.down;
            var limit=new Vector2(size.x*.5f-45, size.y*.5f-Mathf.Min(100,size.y*.18f));
            edge=size*.5f+dir/Mathf.Max(Mathf.Abs(dir.x)/limit.x,Mathf.Abs(dir.y)/limit.y);
            return true;
        }

        // Keep the bearing even when a label must move around the HUD.
        public static bool ClearOfHud(Vector2 center,Vector2 size)
        {
            float scale=Mathf.Min(1f,size.y/720f);
            float x=center.x/scale,y=center.y/scale;
            size/=scale;
            if(x<380 && y<242 || x>size.x-218 && y<354)return false;
            if(Mathf.Abs(x-size.x*.5f)<190 && y<124)return false;
            if(y>size.y-183 && (x<226 || x>size.x-470))return false;
            return true;
        }

        public void Draw(Camera camera,PracticeSession game,PlayerJourney app)
        {
            used.Clear();
            var size=parent.contentRect.size;
            if(camera && game.Player.Alive && app.Match.Playing && size.x>0 && size.y>0)
            {
                var world=app.Match.World;
                bool delivery=world?.carrying>0 || world?.lostRelic?.mine==true;
                void Pin(GroundPoint p,Color color)
                {
                    var v=camera.WorldToViewportPoint(new Vector3(p.x,game.Surface.Height(p),p.z));
                    if(!Project(v,size,out var edge))return;
                    var dir=(edge-size*.5f).normalized;
                    bool side=edge.x<46||edge.x>size.x-46;
                    var offset=side?new Vector2(0,40):new Vector2(66,0);
                    for(int j=0;j<=2*(used.Count+10);j++)
                    {
                        var at=edge+offset*((j+1)/2*(j%2==1?1:-1));
                        if(at.x<34||at.y<22||at.x>size.x-34||at.y>size.y-22)continue;
                        if(!ClearOfHud(at,size))continue;
                        if(used.Exists(o=>Mathf.Abs(o.x-at.x)<64&&Mathf.Abs(o.y-at.y)<38))continue;
                        if(used.Count==labels.Count)Add();
                        var l=labels[used.Count];used.Add(at);
                        l.style.display=DisplayStyle.Flex;
                        l.style.left=at.x-30;l.style.top=at.y-16;l.style.color=color;
                        l.text=Words.T("hud.edgeDistance",Mathf.RoundToInt(game.Player.position.Distance(p)));
                        l.userData=dir;l.MarkDirtyRepaint();
                        break;
                    }
                }
                foreach(var m in game.Markers)
                {
                    if(m.kind==MarkerKind.Relic)Pin(m.at,prize);
                    if(m.kind==MarkerKind.LostRelic)Pin(m.at,contract);
                    if(m.kind==MarkerKind.Sanctuary&&delivery)Pin(m.at,shelter);
                    if(m.kind==MarkerKind.Altar)Pin(m.at,world?.altarOpen==true?contract:altar);
                }
                foreach(var job in app.Match.Contracts)
                    if(app.OpenObjective(job) && (job.kind=="Explorer"||job.kind=="Guardian"))
                        foreach(var site in game.Map.sites)
                            if(site.kind==job.kind)Pin(site.point,contract);
            }
            for(int i=used.Count;i<labels.Count;i++)labels[i].style.display=DisplayStyle.None;
        }
        void Add()
        {
            var l=new Label{pickingMode=PickingMode.Ignore};
            l.style.position=Position.Absolute;l.style.width=60;l.style.height=32;
            l.style.fontSize=15;l.style.paddingLeft=16;l.style.unityTextAlign=TextAnchor.MiddleCenter;
            l.style.backgroundColor=(Color)new Color32(18,14,36,218);
            l.generateVisualContent+=ctx=>{
                if(!(l.userData is Vector2 d))return;
                var pen=ctx.painter2D;
                var center=new Vector2(10,16);var side=new Vector2(-d.y,d.x)*6;
                pen.fillColor=l.resolvedStyle.color;
                pen.BeginPath();pen.MoveTo(center+d*8);pen.LineTo(center-d*5+side);
                pen.LineTo(center-d*5-side);pen.ClosePath();pen.Fill();
            };
            parent.Add(l);labels.Add(l);
        }
    }
}
