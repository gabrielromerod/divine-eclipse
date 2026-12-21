// In-memory Editor tool for the disposable screening project. Never write to a release checkout.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using DivineEclipse.Art;
using Object = UnityEngine.Object;

public static class TravelProjection
{
    static string Media
    {
        get
        {
            var root=ArtPipeline.Repo;
            if(!root.Replace('\\','/').EndsWith("/presentation/.work/studio"))
                throw new InvalidOperationException("Use a screening copy.");
            return Path.GetFullPath(Path.Combine(root,"../gait/release"));
        }
    }
    static void Check(bool pass, string issue)
    {
        if(!pass)throw new InvalidOperationException(issue);
    }
    static void Transfer(string category, string dest)
    {
        string staged=Path.Combine(Media,category,Path.GetFileName(dest));
        File.Copy(staged,dest,true);
        AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
    }
    static void Walking(string god)
    {
        var name="DE_"+god+"_Anim_Walk";
        var model=ArtPipeline.Model(god);
        var folder=ArtPipeline.Character(god)+"/Animations/";
        var file=folder+name+".fbx";
        Transfer("walk",file);
        var importer=(ModelImporter)AssetImporter.GetAtPath(file);
        var modelImporter=(ModelImporter)AssetImporter.GetAtPath(model);
        importer.animationType=ModelImporterAnimationType.Human;
        importer.avatarSetup=ModelImporterAvatarSetup.CopyFromOther;
        importer.sourceAvatar=AssetDatabase.LoadAssetAtPath<Avatar>(model);
        importer.animationCompression=ModelImporterAnimationCompression.KeyframeReduction;
        importer.animationPositionError=.01f;
        importer.animationRotationError=.025f;
        importer.animationScaleError=.01f;
        importer.importAnimation=true;
        importer.importCameras=false;
        importer.importLights=false;
        var masks=modelImporter.clipAnimations;
        var take=masks.Single(x=>x.name.EndsWith("_Run"));
        var recorded=importer.defaultClipAnimations.Single();
        Check(recorded.name==name,"Walk clip name was "+recorded.name);
        take.name=recorded.name;
        take.takeName=recorded.takeName;
        take.firstFrame=recorded.firstFrame;
        take.lastFrame=recorded.lastFrame;
        take.loopTime=true;
        importer.clipAnimations=new[]{take};
        importer.SaveAndReimport();
        var walk=AssetDatabase.LoadAllAssetsAtPath(file).OfType<AnimationClip>().Single(c=>c.name==name);
        Check(walk.humanMotion && walk.isLooping && Mathf.Abs(walk.length-32/30f)<.001f,god+" walk import");
        var path=folder+name+".anim";
        var dest=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if(!dest)
        {
            dest=Object.Instantiate(walk);
            dest.name=name;
            dest.hideFlags=HideFlags.None;
            AssetDatabase.CreateAsset(dest,path);
        }
        else
        {
            EditorUtility.CopySerialized(walk,dest);
            dest.hideFlags=HideFlags.None;
            EditorUtility.SetDirty(dest);
        }
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(folder+"DE_"+god+"_Controller.controller");
        var graph=ctrl.layers[0].stateMachine;
        var state=graph.states.Select(s=>s.state).FirstOrDefault(s=>s.name==name)??graph.AddState(name,new Vector3(250,450,0));
        state.motion=dest;
        EditorUtility.SetDirty(ctrl);
        EditorUtility.SetDirty(graph);
        EditorUtility.SetDirty(state);
        AssetDatabase.SaveAssets();
    }
    public static string Import(string cast,string label)
    {
        var names=cast.Split(' ');
        foreach(var god in names)
        {
            string fbx=ArtPipeline.Model(god);
            Transfer("models",fbx);
            var importer=(ModelImporter)AssetImporter.GetAtPath(fbx);
            Check(importer.defaultClipAnimations.Length==10,god+" main take count");
        }
        var result=ArtPipeline.ReviewTravel(cast,true,label);
        foreach(var god in names)Walking(god);
        return result+" plus "+names.Length+" walks.";
    }
    public static string Measure(string cast,string label)
    {
        var logs=new List<string>{"god,clip,side,keys,samples,humanBones,minInward,maxPalmUp,minThumbUp,minElbowDeg,maxElbowDeg,maxWristDeg,handAnkleCorrelation,loopMm"};
        foreach(var name in cast.Split(' '))
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(ArtPipeline.Prefab(name));
            var hero=Object.Instantiate(source);
            try
            {
                var a=hero.GetComponentInChildren<Animator>();
                a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                a.fireEvents=false;
                a.applyRootMotion=false;
                a.Rebind();
                var skin=a.GetComponentInChildren<SkinnedMeshRenderer>();
                var binds=skin.sharedMesh.bindposes;
                var bones=skin.bones;
                int Index(string b)=>Array.FindIndex(bones,t=>t.name==b);
                Vector3 Bind(int index)=>binds[index].inverse.MultiplyPoint3x4(Vector3.zero);
                int human=a.avatar.humanDescription.human.Length;
                Check(human==22 && a.avatar.isValid && a.isHuman,name+" avatar");
                var yaw=Quaternion.Euler(0,180,0);
                hero.transform.SetPositionAndRotation(Vector3.zero,yaw);
                foreach(var mode in new[]{"Run","Walk"})
                foreach(string side in new[]{"Left","Right"})
                {
                    int n=mode=="Run"?18:32, count=n*8;
                    int hand=Index(side+"Hand"), elbow=Index(side+"LowerArm"), foot=Index(side+"Foot");
                    int shoulder=Index(side+"UpperArm"), palm=Index("Grip"+side[0]);
                    var along=Bind(hand)-Bind(elbow);
                    var inward=Vector3.ProjectOnPlane(Bind(palm)-Bind(hand),along);
                    var local=binds[palm].MultiplyVector(inward).normalized;
                    var x=binds[palm].MultiplyVector(along).normalized;
                    var up=binds[palm].MultiplyVector(Bind(Index("Head"))-Bind(Index("Hips"))).normalized;
                    var dir=yaw*(side=="Left"?Vector3.right:Vector3.left);
                    var ny=yaw*Vector3.forward;
                    var first=Vector3.zero;
                    float minIn=1,maxUp=-1,minThumb=1,minBend=180,maxBend=0,peak=0,seam=0;
                    double sh=0,sf=0,hh=0,ff=0,hf=0;
                    string state="DE_"+name+"_Anim_"+mode;
                    for(int tick=0;tick<=count;tick++)
                    {
                        a.Play("Base Layer."+state,0,tick/(float)count);
                        a.Update(0);
                        Check(a.GetCurrentAnimatorStateInfo(0).IsName(state),state+" playback");
                        var normal=bones[palm].TransformDirection(local);
                        minIn=Mathf.Min(minIn,Vector3.Dot(dir,normal));
                        maxUp=Mathf.Max(maxUp,normal.y);
                        minThumb=Mathf.Min(minThumb,bones[palm].TransformDirection(up).y);
                        var fore=bones[hand].position-bones[elbow].position;
                        var bend=Vector3.Angle(bones[elbow].position-bones[shoulder].position,fore);
                        minBend=Mathf.Min(minBend,bend);
                        maxBend=Mathf.Max(maxBend,bend);
                        peak=Mathf.Max(peak,Vector3.Angle(fore,bones[palm].TransformDirection(x)));
                        if(tick==0)first=bones[palm].position;
                        if(tick==count)seam=Vector3.Distance(first,bones[palm].position)*1000;
                        else
                        {
                            double h=Vector3.Dot(ny,bones[palm].position),f=Vector3.Dot(ny,bones[foot].position);
                            sh+=h;sf+=f;hh+=h*h;ff+=f*f;hf+=h*f;
                        }
                    }
                    var r=(hf*count-sh*sf)/Math.Sqrt((hh*count-sh*sh)*(ff*count-sf*sf));
                    logs.Add(FormattableString.Invariant($"{name},{mode},{side},{n+1},{count+1},{human},{minIn:F5},{maxUp:F5},{minThumb:F5},{minBend:F3},{maxBend:F3},{peak:F3},{r:F5},{seam:F6}"));
                }
            }
            finally {Object.DestroyImmediate(hero);}
        }
        File.WriteAllLines(Path.Combine(Media,label+".csv"),logs);
        return (logs.Count-1)+" imported arm traces";
    }
}
