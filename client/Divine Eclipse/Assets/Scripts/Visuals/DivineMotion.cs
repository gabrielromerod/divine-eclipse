using System;
using UnityEngine;

namespace DivineEclipse.Visuals
{
    // Socket coordinates come from the imported FBX bind poses. Only the
    // presentation step reads them, after animation, foot fitting and cloth.
    [DisallowMultipleComponent]
    public sealed class DivineMotion : MonoBehaviour
    {
        [Serializable]
        public struct Socket
        {
            public Transform joint;
            public Vector3 offset;
            public Vector3 Point=>joint.TransformPoint(offset);
        }
        public string champion;
        public Color accent;
        public Socket primary,secondary,exit,rightDrum,leftDrum;
        struct Mark
        {
            public Vector3 tip,grip,left,offHand;
            public float time;
        }
        readonly Mark[] samples=new Mark[12];
        int count,first,action;
        float start,expected,released,impacted;
        bool drawing,confirmed,impact,sky,fixOrigin;
        Vector3 blast,launch,contact,drumR,drumL;
        public Vector3 Launch=>launch;
        public bool HasLaunch=>confirmed && !fixOrigin;
        public int Traces { get; private set; }

        public void ResetMotion()
        {
            count=first=Traces=0;
            drawing=confirmed=impact=sky=fixOrigin=false;
        }
        public void Charge(float now,float windup,int slot)
        {
            start=now;expected=now+windup;action=slot;
            drawing=true;confirmed=false;fixOrigin=false;
            count=first=0;
        }
        // Unity dispatches the preview AnimationEvent named Release to every
        // component on the Animator. Only ChampionReleaseVisual receives that name.
        public void ConfirmRelease(float now,int slot,Vector3 target,bool flight)
        {
            if(!drawing || slot!=action)Charge(now,0,slot);
            released=now;confirmed=true;fixOrigin=true;
            blast=target;
            if(!flight && (champion=="Ra" || champion=="Zeus"))Impact(now,target);
        }
        public void Impact(float now,Vector3 point)
        {
            contact=point;impacted=now;impact=true;
            sky=champion=="Ra"||champion=="Zeus";
        }

        void Record(float now)
        {
            if(count>0 && now<=samples[first].time)return;
            first=(first+1)%samples.Length;
            var sample=new Mark{time=now,tip=primary.Point,grip=primary.joint.position};
            if(secondary.joint){sample.left=secondary.Point;sample.offHand=secondary.joint.position;}
            samples[first]=sample;
            count=Mathf.Min(count+1,samples.Length);
        }

        void Ribbon(ArenaStrokes pen,float now,bool left,bool full,float fade)
        {
            int limit=full?12:7;
            for(int i=1;i<count && i<limit;i++)
            {
                var a=samples[(first+samples.Length-i+1)%samples.Length];
                var b=samples[(first+samples.Length-i)%samples.Length];
                float life=champion=="Poseidon"?.21f:.147f;
                float qa=Mathf.Clamp01(1-(now-a.time)/life);
                float qb=Mathf.Clamp01(1-(now-b.time)/life);
                if(qa<=0)break;
                var p=left?a.left:a.tip;var q=left?b.left:b.tip;
                if((q-p).sqrMagnitude<.000001f)continue;
                var x=left?a.offHand:a.grip;var y=left?b.offHand:b.grip;
                var u=Vector3.Lerp(p,x,.41f*qa);var v=Vector3.Lerp(q,y,.41f*qb);
                pen.Quad(p,u,v,q,ArenaStrokes.Opacity(accent,fade*.51f*qa),ArenaStrokes.Opacity(accent,fade*.51f*qb));
                pen.Beam(p,q,.046f*qa,.046f*qb,ArenaStrokes.Opacity(Color.white,fade*qa),ArenaStrokes.Opacity(accent,fade*qb));
                if(champion=="Poseidon")
                {
                    // Two separated wakes pulled down by gravity. A narrow white lip
                    // follows the leading tine even on a thrust straight at the lens.
                    float age=now-b.time;
                    var drop=q+Vector3.up*(.05f-5*age*age)+pen.Across(q-p)*.073f;
                    pen.Beam(p,drop,.064f*qa,.012f,accent,ArenaStrokes.Opacity(accent,qb*.08f));
                    if(full && (i&1)==1)pen.Flash(drop,accent,.064f,qb*fade);
                }
            }
        }

        void Drums(ArenaStrokes pen,Vector3 head,float age,float side,bool full)
        {
            float fade=1-Mathf.Clamp01(age/.23f);
            var dest=head+Vector3.up*.86f+transform.right*side*.42f;
            pen.Fork(head,dest,.044f,.095f,side+age*82,accent,fade,full?9:5);
            pen.Flash(head,accent,.52f,fade);
            if(full)pen.Sparks(head,accent,1-fade,.65f,6);
        }
        void Sky(ArenaStrokes pen,float age,bool full)
        {
            float duration=champion=="Ra"?.31f:.205f;
            float t=Mathf.Clamp01(age/duration);
            if(t>=1)return;
            float fade=1-t;
            var top=contact+Vector3.up*5.4f;
            if(champion=="Ra")
            {
                pen.Beam(top,contact,.11f,.98f,ArenaStrokes.Opacity(accent,0),ArenaStrokes.Opacity(accent,.49f*fade));
                pen.Core(top,contact,.134f,accent,fade);
            }
            else
            {
                pen.Fork(top,contact,.09f,.16f,age*32,accent,fade,full?15:9);
                if(full)pen.Fork(Vector3.Lerp(top,contact,.55f),contact+Vector3.right*.62f,.043f,.13f,age*53,accent,fade,8);
            }
            pen.Flash(contact,accent,.97f,fade);
            pen.Sparks(contact,accent,t,1.22f,full?11:6);
        }
        public void Paint(ArenaStrokes pen,float now,bool full)
        {
            int before=pen.Triangles;
            Traces=0;
            if(impact)
            {
                float age=now-impacted;
                if(age>.32f)impact=false;
                else if(sky)Sky(pen,age,full);
                else if(age<.18f)pen.Sparks(contact,accent,age/.18f,.72f,full?8:4);
            }
            if(!drawing)return;
            float since=now-(confirmed?released:expected);
            float alpha=1-Mathf.Clamp01(since/(confirmed?.28f:.09f));
            if(alpha<=0){drawing=false;count=0;return;}
            Record(now);
            var tip=samples[first].tip;
            if(fixOrigin)
            {
                launch=exit.Point;
                if(champion=="Raijin"){drumR=tip;drumL=secondary.Point;}
                fixOrigin=false;
            }
            float wind=Mathf.Clamp01((now-start)/Mathf.Max(.05f,expected-start));
            float visible=Mathf.SmoothStep(0,1,wind*2)*alpha;
            Ribbon(pen,now,false,full,visible);
            if(secondary.joint)Ribbon(pen,now,true,full,visible);
            pen.Flash(tip,accent,.148f+wind*.091f,visible);
            if(champion=="Zeus")
            {
                var joint=primary.joint.position;
                float t=Mathf.Repeat((now-start)*5.3f,1);
                var lower=joint-(tip-joint);
                pen.Fork(lower,tip,.033f,.052f,now*52,accent,visible,full?12:7);
                pen.Flash(Vector3.Lerp(lower,tip,t),accent,.37f,visible);
            }
            if(confirmed && since<.23f)
            {
                if(champion=="Raijin")
                {
                    Drums(pen,drumR,since,1,full);Drums(pen,drumL,since,-1,full);
                    if(since<.125f && (blast-drumR).sqrMagnitude<16)
                        pen.Fork(drumR,blast,.052f,.093f,since*41,accent,alpha,full?9:6);
                }
                else if(champion=="Athena" || champion=="Neith")
                    pen.Flash(launch,accent,.57f,1-since/.23f);
                else if(champion=="Poseidon")pen.Sparks(tip,accent,since/.23f,.83f,full?8:4);
            }
            Traces=pen.Triangles-before;
        }

        // A visible flight comes from the simulation. Blend its shot-plane height
        // from the true socket to the travelling impact, never predict an enemy.
        public bool Projectile(ArenaStrokes pen,int slot,Vector3 pos,Vector3 dir,float distance,bool full)
        {
            if(!HasLaunch || action!=slot || (champion!="Neith" && (champion!="Athena" || slot!=0)))return false;
            bool spear=champion=="Athena";
            float length=spear?1.45f:1.03f;
            var near=launch+dir*.17f;
            var tip=Vector3.Lerp(near,pos,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,1.92f,distance)));
            float body=Mathf.Min(length,.17f+Vector3.Distance(tip,near));
            var back=tip-dir*body;
            var edge=tip-dir*(body*.25f);
            var shaft=spear?.056f:.032f;
            var core=spear?new Color(1,.97f,.76f):new Color(1,.84f,.58f);
            pen.Core(back,edge,shaft,accent,1);
            var baseTip=tip-dir*body*.37f;
            pen.Beam(baseTip,edge,0,spear?.18f:.095f,accent,core);
            pen.Beam(edge,tip,spear?.18f:.095f,0,core,accent);
            var side=pen.Across(dir);
            for(int i=-1;i<=1;i+=2)
            {
                var notch=back+side*i*(spear?.091f:.056f);
                pen.Beam(notch,back+dir*body*.22f,shaft*.77f,.006f,accent,core);
                if(full || spear)pen.Beam(notch-dir*.41f,notch,.002f,.043f,ArenaStrokes.Opacity(accent,0),accent);
            }
            return true;
        }
    }
}
