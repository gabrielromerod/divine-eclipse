using System;
using DivineEclipse.Arena;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Visuals
{
    // Visual time comes from the practice clock. This observer never mutates health
    // and receives the terrain sampler's decision about roads and storm exposure.
    public sealed class OlympusStorm : IDisposable
    {
        public enum Phase { Clear, Telegraph, Contact, Sparks, Wind }
        struct Discharge
        {
            public bool exposed,scheduled;
            public double start;
            public int sounded;
            public Phase state;
        }
        readonly Discharge[] subjects;
        readonly Transform stage;
        public float Gain {get;set;}=1;
        AudioSource source;
        AudioClip clip;
        bool soundRequested;
        double lastSound=-1;
        public int ThunderCount { get; private set; }
        public Phase State(int i)=>subjects[i].state;

        public OlympusStorm(Transform parent,int population)
        {
            stage=parent;
            subjects=new Discharge[population];
        }

        public void Observe(PracticeSession game)
        {
            double now=game.Clock.Now;
            foreach(var u in game.Units)
            {
                if(!u.Hero)continue;
                ref var s=ref subjects[u.Id];
                var ground=u.ground;
                if(!u.Alive || !ground.charged || !game.Sees(game.Player,u))
                {
                    s=default;
                    continue;
                }
                bool exposed=!ground.trail;
                if(game.Clock.Strike)
                {
                    // The map-wide strike has already had its own five-second warning.
                    s.scheduled=true;
                    s.start=now-.16;s.sounded=-1;
                }
                else if(s.scheduled && now-s.start>=.59)s.scheduled=false;
                if(!s.scheduled && !exposed){s=default;continue;}
                if(!s.scheduled && !s.exposed){s.start=now;s.sounded=-1;}
                s.exposed=exposed;
            }
        }

        public void Begin(double now,Vector3 player)
        {
            // Keep the storm motion locked to the same sample when paused.
            Shader.SetGlobalVector("_DE_StormObserver",new Vector4(player.x,player.y+1.15f,player.z,1+(float)now));
            soundRequested=false;
        }
        public void Paint(int index,Vector3 position,double now,ArenaStrokes pen,bool full)
        {
            ref var s=ref subjects[index];
            if(!s.exposed && !s.scheduled)return;
            int number=(int)(now-s.start);
            float age=(float)(now-s.start-number);
            float seed=index*5.1f+number*4.7f;
            Vector3 shoulder=position+Vector3.up*1.66f;
            Vector3 source=position+Vector3.up*5.69f+new Vector3(.62f*Mathf.Cos(seed),0,.49f*Mathf.Sin(seed));
            Color ice=new Color(.46f,.84f,1);
            Color lilac=new Color(.51f,.54f,1);
            if(age<.15f)
            {
                s.state=Phase.Telegraph;
                float charge=.37f+.63f*age/.15f;
                pen.Flash(shoulder+Vector3.up*.65f,ice,.42f,charge);
                pen.Flash(source,lilac,1.46f,charge);
                pen.Fork(source,Vector3.Lerp(source,shoulder,charge*.41f),.054f,.136f,seed+age*31,ice,charge,6);
                return;
            }
            if(age>=.58f){s.state=Phase.Wind;return;}
            if(s.sounded!=number)
            {
                s.sounded=number;
                soundRequested=true;
            }
            float t=(age-.15f)/.43f;
            s.state=Phase.Sparks;
            if(age<.35f)
            {
                s.state=Phase.Contact;
                float f=1-(age-.15f)/.2f;
                pen.Fork(source,shoulder,.156f,.172f,seed+Mathf.Floor(age*30),ice,.56f+f*.44f,full?15:10);
                var elbow=Vector3.Lerp(shoulder,source,.56f);
                pen.Fork(elbow,shoulder+Vector3.right*.41f,.067f,.19f,seed-age*21,lilac,f,full?9:5);
                if(full)pen.Fork(source,elbow+Vector3.left*.83f,.051f,.11f,age*23,ice,f,8);
                pen.Flash(source,ice,1.11f,f);
                pen.Flash(shoulder,ice,1.25f,f);
                pen.Fork(shoulder,position+Vector3.up*.16f,.064f,.23f,age*16,ice,f,6);
            }
            pen.Sparks(shoulder,ice,t,1.58f,full?18:9);
            pen.Sparks(position+Vector3.up*.14f,lilac,t,.83f,full?11:6);
        }

        // A short filtered crack and pitched rumble, generated once on first use.
        // All visible strikes in a single wave share one sound to avoid clipping.
        public static float[] ThunderSamples(int rate)
        {
            var data=new float[rate];
            uint seed=11891;
            float rumble=0,crackle=0;
            for(int i=0;i<rate;i++)
            {
                float t=i/(float)rate;
                seed=unchecked(1664525u*seed+1013904223u);
                float noise=(seed>>8)/8388608f-1;
                rumble+=.021f*(noise-rumble);
                crackle+=.43f*(noise-crackle);
                float snap=.54f*Mathf.Exp(-38*t)+.34f*Mathf.Exp(-53*Mathf.Abs(t-.061f));
                float resonance=Mathf.Sin(2*Mathf.PI*t*(89-36*t));
                float body=(rumble*2.1f+.41f*resonance)*Mathf.Exp(-4.7f*t);
                float envelope=Mathf.Min(1,t*650)*Mathf.Clamp01(10*(1-t));
                data[i]=Mathf.Clamp((body+snap*crackle)*envelope,-.93f,.93f);
            }
            return data;
        }
        public void Finish(double now)
        {
            if(!soundRequested || now-lastSound<.16)return;
            soundRequested=false;lastSound=now;ThunderCount++;
            if(!Application.isPlaying || !stage)return;
            if(!source)
            {
                const int rate=24000;
                clip=AudioClip.Create("Olympus thunder",rate,1,rate,false);
                clip.SetData(ThunderSamples(rate),0);
                source=stage.gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;source.spatialBlend=0;source.volume=.56f;
                source.clip=clip;
            }
            source.volume=.56f*Gain;
            source.Play();
        }
        public void Freeze(bool pause)
        {
            if(!source)return;
            if(pause)source.Pause();else source.UnPause();
        }
        public void Dispose()
        {
            Shader.SetGlobalVector("_DE_StormObserver",Vector4.zero);
            if(source){source.Stop();Object.Destroy(source);}
            if(clip)Object.Destroy(clip);
        }
    }
}
