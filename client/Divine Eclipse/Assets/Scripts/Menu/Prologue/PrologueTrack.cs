using UnityEngine.Timeline;

namespace DivineEclipse.Menu
{
    [TrackColor(.84f,.59f,.23f)]
    [TrackClipType(typeof(PrologueClip))]
    [TrackBindingType(typeof(PrologueStage))]
    public sealed class PrologueTrack : TrackAsset {}
}
