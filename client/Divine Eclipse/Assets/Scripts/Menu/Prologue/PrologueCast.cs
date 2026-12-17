using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace DivineEclipse.Menu
{
    public sealed partial class PrologueStage
    {
        // Each performer samples the roster's own Humanoid clips on the
        // director's clock. Head turns and an incline of the chest give the
        // council a common point of attention before the choice.
        sealed class Performer
        {
            static readonly string[] takes={"Idle","Channel","Victory","Run","Ultimate"};
            readonly AnimationClip[] motion;
            readonly Transform skull,spine;
            readonly AnimationClipPlayable[] clips;
            readonly AnimationMixerPlayable mixer;
            readonly PlayableGraph graph;
            readonly PoseFooting support;
            readonly PoseSprings springs;
            readonly Animator animator;
            readonly Transform body;
            public Vector3 Head=>skull.position;
            public Vector3 Center=>body.position+Vector3.up*1.39f;
            public Vector3 Feet=>body.position;
            public Performer(GameObject template,string id,int slot,Transform parent)
            {
                body=Object.Instantiate(template,parent).transform;
                body.name="DE_"+id+"_Prologue";
                support=body.GetComponent<PoseFooting>();
                animator=body.GetComponentInChildren<Animator>();
                animator.fireEvents=false;animator.applyRootMotion=false;
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                skull=animator.GetBoneTransform(HumanBodyBones.Head);
                spine=animator.GetBoneTransform(HumanBodyBones.Chest);
                springs=new PoseSprings(body,slot,id=="Neith");
                var library=animator.runtimeAnimatorController.animationClips;
                motion=takes.Select(t=>library.First(c=>c.name=="DE_"+id+"_Anim_"+t)).ToArray();
                animator.runtimeAnimatorController=null;
                graph=PlayableGraph.Create("Chronicle "+id);
                graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                mixer=AnimationMixerPlayable.Create(graph,takes.Length);
                clips=new AnimationClipPlayable[takes.Length];
                for(int i=0;i<takes.Length;i++)
                {
                    clips[i]=AnimationClipPlayable.Create(graph,motion[i]);
                    clips[i].SetApplyFootIK(false);
                    graph.Connect(clips[i],0,mixer,i);
                }
                var output=AnimationPlayableOutput.Create(graph,id,animator);
                output.SetSourcePlayable(mixer);graph.Play();
                Hide();
            }
            public void Hide(){body.gameObject.SetActive(false);}
            public void Release(){if(graph.IsValid())graph.Destroy();}
            public void Act(Vector3 p,Vector3 towards,int action,float weight,float phase,
                float tilt,float turn,float dt,bool snap)
            {
                if(!body.gameObject.activeSelf){snap=true;body.gameObject.SetActive(true);}
                springs.Restore();support.Restore();
                body.SetPositionAndRotation(p,Quaternion.LookRotation(towards));
                bool moving=action==3;
                support.Advance(moving,action==4,false,snap,dt);
                springs.Advance(dt,snap,MotionQuality.Detailed);
                for(int i=0;i<clips.Length;i++)
                {
                    float blend=action==0?(i==0?1:0):i==0?1-weight:i==action?weight:0;
                    mixer.SetInputWeight(i,blend);
                    if(blend==0)continue;
                    float cycle=i==3?support.Phase:i==2||i==4?Clamp01(phase):Repeat(phase,1);
                    clips[i].SetTime(cycle*motion[i].length);
                }
                graph.Evaluate(0);
                if(spine)
                    spine.rotation=Quaternion.AngleAxis(turn*.22f,Vector3.up)*
                        Quaternion.AngleAxis(tilt*.24f,body.right)*spine.rotation;
                skull.rotation=Quaternion.AngleAxis(turn*.8f,Vector3.up)*
                    Quaternion.AngleAxis(tilt*.84f,body.right)*skull.rotation;
                support.Fit();springs.Apply();
            }
        }
        readonly List<Performer> cast=new();
        readonly string[][] players={
            new[]{"Zeus","Athena","Poseidon","Ares"},
            new[]{"Ra","Horus","Neith","Anubis"},
            new[]{"Amaterasu","Tsukuyomi","Raijin","Susanoo"},
            new[]{"Inti","Pachamama","Viracocha","Supay"}
        };
        readonly Vector3[] approach={Vector3.back,Quaternion.Euler(0,-22,0)*Vector3.right,Vector3.left,Vector3.forward};
        readonly Vector3[] courtyards={new(0,0,51),new(-47,0,1),new(44,0,-23),new(0,0,-49)};
        readonly Vector3[] gates={new(0,0,48),new(-55.8f,0,42.8f),new(48.5f,0,17.75f),new(-7,0,-47.65f)};
        readonly Vector3[] monuments={new(-1,0,67),new(-66,0,12),new(58,0,-11),new(8,0,-68)};
        readonly string[] places={"Olympus","Egypt","Japan","Andes"};
        readonly Color[] hue={new(.30f,.70f,1),new(1,.42f,.066f),new(1,.16f,.30f),new(1,.65f,.09f)};
        readonly Color radiance=new(1,.78f,.4f);
        void PrepareCast()
        {
            foreach(var team in players)
                foreach(var id in team)
                    cast.Add(new Performer(view.hud.catalog.Champion(id).prefab,id,cast.Count,transform));
        }
        void CloseCast()
        {
            foreach(var actor in cast)actor.Release();
            cast.Clear();
        }
        static Vector3 OnFloor(Vector3 v)=>ArenaFooting.At(ArenaFooting.Flat(v),out var p)?p:v;
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static Vector3 Horizontal(Vector3 f)=>new(-f.z,0,f.x);

        Performer Council(int i,float beat,bool cut,bool calling)
        {
            var f=approach[i];var side=Horizontal(f);
            var at=courtyards[i];
            float arrival=Ease(0,.58f,beat),resolve=Ease(2.3f,4.4f,beat);
            for(int j=0;j<4;j++)
            {
                var actor=cast[i*4+j];
                var along=j switch {0=>.72f,1=>-1.38f,2=>-3.25f,_=>3.04f};
                float depth=j==0?-.2f:j==1?.12f:.79f;
                var floor=OnFloor(at+side*along+depth*f);
                float look=Sin(beat*2.1f+j);
                float tilt=Lerp(-15,4,arrival)+4*look;
                float turn=(j==0?-1:1)*(15f*Sin(beat*1.1f+j*.26f));
                float face=0;
                if(j==0)
                {
                    face=Lerp(-.88f,.07f,resolve);
                    tilt=Lerp(tilt,-7,resolve);
                }
                else
                {
                    face=j==3?-1.7f:1.65f;
                    if(j==1)face=Lerp(.94f,1.52f,resolve);
                    tilt+=10*Sin(beat*3+j)*Ease(2.9f,.4f,beat);
                }
                var facing=(f+side*face).normalized;
                float attune=Ease(1.7f+j*.27f,2.85f+j*.27f,beat);
                float lift=Ease(3.6f,4.9f,beat);
                if(calling&&j==0)
                {
                    float sample=(beat-4.9f)/1.25f;
                    actor.Act(floor,Quaternion.AngleAxis(12*Sin(sample*PI),Vector3.up)*f,
                        4,1,Lerp(.13f,.76f,sample),0,turn*.5f,delta,cut);
                    continue;
                }
                actor.Act(floor,facing,j==0?2:1,j==0?lift:attune,
                    j==0?Clamp01((beat-3.68f)/4.4f):beat*.44f+.12f*j,tilt,turn,delta,cut);
            }
            var champion=cast[i*4];
            float trust=Ease(2.8f,4.82f,beat)*(1-Ease(6.3f,7.65f,beat));
            if(trust>0&&!calling)
                for(int j=1;j<4;j++)
                    lights.River(cast[i*4+j].Center,champion.Center,beat,hue[i],.61f,trust,j);
            return champion;
        }
    }
}
