using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace DivineEclipse.Menu
{
    public enum CueKind { Camera, Voice, Accent }
    public sealed class PrologueClip : PlayableAsset,ITimelineClipAsset
    {
        public CueKind kind;
        public string key;
        public float gain;
        public AudioClip recording;
        public ClipCaps clipCaps=>ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph,GameObject owner)
        {
            var clip=ScriptPlayable<Frame>.Create(graph);
            var node=clip.GetBehaviour();
            node.cue=this;
            node.scene=owner.GetComponent<PrologueStage>();
            return clip;
        }
        public sealed class Frame:PlayableBehaviour
        {
            internal PrologueStage scene;
            internal PrologueClip cue;
            public override void ProcessFrame(Playable input,FrameData info,object data)
            {
                if(!scene||info.effectiveWeight<=0||!Application.isPlaying)return;
                scene.Paint(cue,(float)input.GetTime(),(float)input.GetDuration());
            }
        }
    }
}
