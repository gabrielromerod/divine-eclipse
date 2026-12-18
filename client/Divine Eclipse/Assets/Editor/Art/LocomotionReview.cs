using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        const string HandFolder="art/evidence/online/visuals/hands/";
        static readonly string[] TravelClips={"Idle","Run"};

        // Updating the model alone leaves the Animator using the old copies.
        // Preserve the controller, GUIDs, poses and gameplay events of all
        // eight other clips. Review the result through the actual prefab.
        static void ImportTravel(string god)
        {
            var imported=AssetDatabase.LoadAllAssetsAtPath(Model(god)).OfType<AnimationClip>().ToArray();
            foreach(string move in TravelClips)
            {
                string clipId=$"DE_{god}_Anim_{move}";
                var clip=imported.Single(m=>m.name==clipId);
                var file=$"{Character(god)}/Animations/{clipId}.anim";
                var old=Load<AnimationClip>(file);
                Require(clip.humanMotion && clip.isLooping && Mathf.Abs(clip.length-old.length)<.0001f,clipId);
                var next=Object.Instantiate(clip);
                next.name=clipId;next.hideFlags=HideFlags.None;
                Save(next,file);
            }
            AssetDatabase.SaveAssets();
            var fileName=Prefab(god);
            if(Load<GameObject>(fileName).GetComponent<DivineEclipse.Visuals.PoseFooting>().staffs.Length==0)return;
            var instance=Object.Instantiate(Load<GameObject>(fileName));
            try
            {
                instance.name=Path.GetFileNameWithoutExtension(fileName);
                FitSupport(instance,god,true);
                Require(PrefabUtility.SaveAsPrefabAsset(instance,fileName),fileName);
            }
            finally { Object.DestroyImmediate(instance); }
        }

        public static string ReviewTravel(string names="",bool import=false,string label="current")
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetSceneByPath(ArenaPath).isLoaded)
                throw new InvalidOperationException("Open Menu outside Play Mode.");
            var group=names==""?Roster().Select(a=>a.god).ToArray():names.Split(' ');
            var active=SceneManager.GetActiveScene();
            var arena=EditorSceneManager.OpenScene(ArenaPath,OpenSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(arena);
                Physics.SyncTransforms();
                var lines=new List<string>{"champion,clip,frames,humanBones,minInward,maxUp,maxWristBendDeg,peakPlantGapMm,peakPoleGapMm"};
                var checks=new List<string>{"champion,frame,bone,bend,residualMm,poleGapMm,surface"};
                using var review=new Review();
                foreach(var id in group)
                {
                    if(import)ImportTravel(id);
                    using var pose=new PoseSample(id,Prefab(id));
                    Require(pose.actor.isHuman && pose.actor.avatar.isValid && pose.actor.avatar.humanDescription.human.Length==22,id);
                    var mesh=pose.skin.sharedMesh;
                    var bind=mesh.bindposes;
                    var bones=pose.skin.bones;
                    int Bone(string key)=>Array.FindIndex(bones,v=>v.name==key);
                    Vector3 Rest(int index)=>bind[index].inverse.MultiplyPoint3x4(Vector3.zero);
                    var grip=new[]{Bone("GripL"),Bone("GripR")};
                    var wrist=new[]{Bone("LeftHand"),Bone("RightHand")};
                    var arm=new[]{Bone("LeftLowerArm"),Bone("RightLowerArm")};
                    var normals=new Vector3[2];
                    var axis=new Vector3[2];
                    for(int i=0;i<2;i++)
                    {
                        // Project the wrist-to-handle offset off the forearm
                        // to recover the sculpted palm normal in bind space.
                        var along=Rest(wrist[i])-Rest(arm[i]);
                        var offset=Rest(grip[i])-Rest(wrist[i]);
                        var normal=Vector3.ProjectOnPlane(offset,along);
                        normals[i]=bind[grip[i]].MultiplyVector(normal).normalized;
                        axis[i]=bind[grip[i]].MultiplyVector(along).normalized;
                    }
                    Layer(pose.obj);
                    var sheet=new Texture2D(5*336,336,TextureFormat.RGB24,false);
                    int photo=0;
                    var facing=Quaternion.Euler(0,180,0);
                    foreach(var clip in TravelClips)
                    {
                        bool run=clip=="Run";
                        int count=run?18:72;
                        float inward=1,up=-1,bend=0,foot=0,pole=0;
                        for(int f=0;f<=count;f++)
                        {
                            var ground=SitePoint(9,-29.93f-(run?pose.fit.metresPerCycle*f/18f:0));
                            pose.Sample(ground,facing,clip,f/(float)count,!run||f==0,1/30f,run);
                            for(int i=0;i<2;i++)
                            {
                                var normal=bones[grip[i]].TransformDirection(normals[i]);
                                var inboard=facing*(i==0?Vector3.right:Vector3.left);
                                inward=Math.Min(inward,Vector3.Dot(normal,inboard));
                                up=Math.Max(up,normal.y);
                                var fore=bones[wrist[i]].position-bones[arm[i]].position;
                                bend=Math.Max(bend,Vector3.Angle(fore,bones[grip[i]].TransformDirection(axis[i])));
                            }
                            if(!run||f%9<=4)
                            {
                                if(!run||f%18<9)foot=Math.Max(foot,Mathf.Abs(pose.Gap("LeftFoot",out _)));
                                if(!run||f%18>=9)foot=Math.Max(foot,Mathf.Abs(pose.Gap("RightFoot",out _)));
                            }
                            foreach(var staff in pose.fit.staffs)
                            {
                                var gap=pose.Gap(staff.bone.name,out var surface);
                                int side=staff.bone.name=="Sign"?1:0;
                                var dir=bones[wrist[side]].position-bones[arm[side]].position;
                                float angle=Vector3.Angle(dir,bones[grip[side]].TransformDirection(axis[side]));
                                pole=Math.Max(pole,Mathf.Abs(gap));
                                if(run)checks.Add(FormattableString.Invariant($"{id},{f},{staff.bone.name},{angle:F2},{pose.fit.ArmResidual*1000:F4},{gap:F5},{surface}"));
                            }
                            if(!run?f==0:f==0||f==4||f==9||f==13)
                            {
                                float yaw=photo==0?0:photo==1?27:photo==2?86:photo==3?-30:-86;
                                review.Frame(ground+Vector3.up*1.22f,Quaternion.Euler(12,yaw,0),1.61f);
                                var frame=Read(review.camera,336,336);
                                sheet.SetPixels(photo++*336,0,336,336,frame.GetPixels());
                                Object.DestroyImmediate(frame);
                            }
                        }
                        lines.Add(FormattableString.Invariant($"{id},{clip},{count+1},22,{inward:F4},{up:F4},{bend:F2},{foot:F5},{pole:F5}"));
                    }
                    sheet.Apply();
                    File.WriteAllBytes(Output(HandFolder+label+"/"+id+".jpg"),sheet.EncodeToJPG(94));
                    Object.DestroyImmediate(sheet);
                }
                File.WriteAllLines(Output(HandFolder+label+"/measured.csv"),lines);
                File.WriteAllLines(Output(HandFolder+label+"/staffs.csv"),checks);
                return $"Checked {group.Length} avatars and {lines.Count-1} travel clips";
            }
            finally
            {
                SceneManager.SetActiveScene(active);
                EditorSceneManager.CloseScene(arena,true);
            }
        }
    }
}
