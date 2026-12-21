// Probe the same fixed-time transition as PracticeActor. No script installed in Assets.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using DivineEclipse.Art;
using Object = UnityEngine.Object;

public static class TravelBlends
{
    public static string Test(string names,string label)
    {
        if(!ArtPipeline.Repo.Replace('\\','/').EndsWith("/presentation/.work/studio"))
            throw new InvalidOperationException("Screening project only.");
        string folder=Path.GetFullPath(Path.Combine(ArtPipeline.Repo,"../gait/release"));
        var rows=new List<string>{"god,from,to,arm,samples,maxPalmUp,minInward,minThumbUp,peakFrame,peakStep"};
        foreach(var g in names.Split(' '))
        {
            var hero=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ArtPipeline.Prefab(g)));
            try
            {
                var a=hero.GetComponentInChildren<Animator>();
                a.applyRootMotion=false;
                a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                a.fireEvents=false;
                a.Rebind();
                var skin=hero.GetComponentInChildren<SkinnedMeshRenderer>();
                var bind=skin.sharedMesh.bindposes;
                var bones=skin.bones;
                int Bone(string k)=>Array.FindIndex(bones,t=>t.name==k);
                Vector3 Rest(int index)=>bind[index].inverse.MultiplyPoint3x4(Vector3.zero);
                var yaw=Quaternion.Euler(0,180,0);
                hero.transform.SetPositionAndRotation(Vector3.zero,yaw);
                string State(string key)=>"Base Layer.DE_"+g+"_Anim_"+key;
                foreach(var side in new[]{"Left","Right"})
                {
                    int hand=Bone(side+"Hand"),wrist=Bone("Grip"+side[0]),elbow=Bone(side+"LowerArm");
                    var fore=Rest(hand)-Rest(elbow);
                    var normal=bind[wrist].MultiplyVector(Vector3.ProjectOnPlane(Rest(wrist)-Rest(hand),fore)).normalized;
                    var thumb=bind[wrist].MultiplyVector(Rest(Bone("Head"))-Rest(Bone("Hips"))).normalized;
                    var dir=yaw*(side=="Left"?Vector3.right:Vector3.left);
                    foreach(var take in new[]{"Run","Walk","Idle"})
                    foreach(var other in new[]{"Run","Walk","Idle"})
                    {
                        if(take==other)continue;
                        int count=take=="Idle"?72:take=="Run"?18:32;
                        float max=-1,min=1,tip=1;
                        int when=0,pos=0;
                        const int sub=12;
                        for(int f=0;f<count;f++)
                        {
                            a.Play(State(take),0,f/(float)count);
                            a.Update(0);
                            if(!a.GetCurrentAnimatorStateInfo(0).IsName(State(take)))throw new Exception(State(take));
                            a.CrossFadeInFixedTime(State(other),.075f,0,0);
                            for(int j=0;j<=sub;j++)
                            {
                                a.Update(j==0?0:.075f/sub);
                                var n=bones[wrist].TransformDirection(normal);
                                min=Mathf.Min(min,Vector3.Dot(dir,n));
                                tip=Mathf.Min(tip,bones[wrist].TransformDirection(thumb).y);
                                if(n.y>max){max=n.y;when=f;pos=j;}
                            }
                            a.Update(.0001f);
                            if(!a.GetCurrentAnimatorStateInfo(0).IsName(State(other)))throw new Exception(State(other));
                        }
                        rows.Add(FormattableString.Invariant($"{g},{take},{other},{side},{count*(sub+1)},{max:F5},{min:F5},{tip:F5},{when},{pos}"));
                    }
                }
            }
            finally{Object.DestroyImmediate(hero);}
        }
        File.WriteAllLines(Path.Combine(folder,label+".csv"),rows);
        return (rows.Count-1)+" transition traces";
    }
}
