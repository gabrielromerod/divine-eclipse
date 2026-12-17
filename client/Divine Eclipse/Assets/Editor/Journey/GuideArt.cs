using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Arena;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // Photograph the actual arena, current terrain and game prefabs. Every
        // shot is staged only in play mode, with no changes to the source scene.
        IEnumerator GuideArt()
        {
            var eof=new WaitForEndOfFrame();
            App.Go(Page.Practice);
            for(int i=0;i<2000&&!UI.ArenaReady;i++)yield return eof;
            Expect(UI.ArenaReady,"Arena unavailable");
            View.enabled=false;
            var cfg=View.hud.catalog.settings;
            var match=PracticeSession.ForMatch(View.world.Map,new UnitySurface(),cfg.climate,cfg.progression,
                cfg.combat,new[]{"Zeus","Ra","Amaterasu","Inti"});
            var props=new List<GameObject>();
            var root=View.transform;
            var sites=View.world.Map.sites;
            var markers=new DivineEclipse.Visuals.WorldProps(root);
            var heroCatalog=View.hud.catalog;
            lens.nearClipPlane=.1f;lens.farClipPlane=370;
            string[] names={"Greek","Japanese","Inca","Egyptian"};
            var shots=new List<(string name,Vector3 at,float size,float pitch,float yaw,Action stage)>();
            Vector3 Site(string id)=>ArenaFooting.At(sites.Single(x=>x.id==id).point,out var value)?value:Vector3.zero;
            Vector3 Foot(float x,float z)=>ArenaFooting.At(new GroundPoint(x,z),out var p)?p:new Vector3(x,0,z);
            void Figure(string name,Vector3 pos,float yaw,bool monster=false)
            {
                var source=monster?heroCatalog.Creature(name):heroCatalog.Champion(name).prefab;
                var obj=Object.Instantiate(source,pos,Quaternion.Euler(0,yaw,0),root);
                foreach(var animator in obj.GetComponentsInChildren<Animator>())
                {
                    animator.applyRootMotion=false;animator.fireEvents=false;
                }
                props.Add(obj);
            }
            void Aim(string title,Vector3 pos,float size,float pitch=33,float yaw=-37,Action set=null)
                =>shots.Add((title,pos,size,pitch,yaw,set));
            Aim("Field",new Vector3(0,2,0),64,48,-44);
            Aim("Horizon",new Vector3(0,7,9),28,13,5);
            Aim("Sanctuary",Site("Eclipse.Relic.0")+Vector3.up*1.5f,9.7f,30,-32);
            Aim("Relic",Site("Eclipse.Relic.0")+Vector3.up,4.8f,29,-14);
            Aim("Loot",Foot(0,21)+Vector3.up*.9f,2.6f,25,25,()=>{
                match.Markers.Add(new Marker{kind=MarkerKind.Loot,at=new GroundPoint(0,21)});
                Figure("Inti",Foot(1.85f,21),-105);
            });
            Aim("Lost",Foot(-7,0)+Vector3.up*1.5f,4,22,60,()=>{
                match.Markers.Add(new Marker{kind=MarkerKind.LostRelic,at=new GroundPoint(-7,0)});
                Figure("Ra",Foot(-6,1),180);
            });
            Aim("Altar",Site("Greek.Altar.altar")+Vector3.up,5.6f,32,-21);
            Aim("Refuge",Site("Greek.Sanctuary.shrine")+Vector3.up,6.9f,28,12);
            Aim("Village",Site("Japanese.Village.town")+Vector3.up*1.6f,10,29,-18);
            Aim("Cache",Foot(0,15.55f)+Vector3.up*.65f,2.2f,21,-37);
            Aim("Alliance",Foot(0,12)+Vector3.up,2.6f,22,8,()=>{
                Figure("Zeus",Foot(-1.3f,12),130);Figure("Amaterasu",Foot(1.3f,12),226);
            });
            Aim("Hunt",Foot(0,21)+Vector3.up*.94f,3.3f,25,33,()=>{
                Figure("Inti",Foot(1.4f,21),-90);Figure("Ra",Foot(-1.4f,21),90);
            });
            Aim("Armor",Foot(-1.7f,13.2f)+Vector3.up,1.63f,15,7,()=>Figure("Zeus",Foot(-1.7f,13.2f),154));
            Aim("Guardian",Foot(7,0)+Vector3.up,3.35f,25,82,()=>Figure("Amaterasu",Foot(7,0),242));
            Aim("Eclipse",new Vector3(0,.65f,0),18,39,-20,()=>{View.boundary.SetDamageTier(4);View.boundary.SetRadius(16);});
            for(int i=0;i<4;i++)
            {
                string name=names[i];
                Aim(name,Site(name+".Landmark.temple")+Vector3.up*3.2f,13f,29,i==0?-19:i==1?56:i==2?162:-80);
                var guard=match.Units.First(u=>!u.Hero&&u.Kind==Camp.Boss&&u.Home.region==i);
                var spot=Site(guard.Home.id);
                Aim("Boss"+i,spot+Vector3.up*1.35f,4.4f,18,0,()=>Figure(guard.Name,spot,152,true));
            }
            foreach(Camp classId in new[]{Camp.Minor,Camp.Buff})
            {
                var guard=match.Units.First(u=>!u.Hero&&u.Kind==classId);
                var spot=Site(guard.Home.id);
                Aim(classId.ToString(),spot+Vector3.up*.9f,2.85f,43,22,()=>Figure(guard.Name,spot,213,true));
            }
            string outDir="Assets/Journey/Graphics/Guide";
            Directory.CreateDirectory(outDir);
            foreach(var shot in shots)
            {
                foreach(var extra in props)Object.Destroy(extra);
                props.Clear();
                View.boundary.Hide();
                match.Markers.Clear();shot.stage?.Invoke();
                markers.Sync(match,Time.time);
                var look=Quaternion.Euler(shot.pitch,shot.yaw,0);
                bool panorama=shot.name=="Horizon";
                lens.orthographic=!panorama;
                lens.orthographicSize=shot.size;
                lens.fieldOfView=52;
                lens.transform.SetPositionAndRotation(shot.at-look*Vector3.forward*(panorama?48:Mathf.Max(13,shot.size*1.82f)),look);
                for(int f=0;f<5;f++)yield return eof;
                bool large=panorama||shot.name=="Field";
                var cut=RenderTexture.GetTemporary(large?1280:512,large?720:288,0,RenderTextureFormat.ARGB32);
                Graphics.Blit(scene,cut);
                var before=RenderTexture.active;RenderTexture.active=cut;
                var shotImage=new Texture2D(cut.width,cut.height,TextureFormat.RGB24,false);
                shotImage.ReadPixels(new Rect(0,0,cut.width,cut.height),0,0,false);shotImage.Apply(false);
                RenderTexture.active=before;RenderTexture.ReleaseTemporary(cut);
                File.WriteAllBytes(outDir+"/Guide_"+shot.name+".png",shotImage.EncodeToPNG());
                Object.Destroy(shotImage);
                Log("photographed "+shot.name);
            }
        }
    }
}
