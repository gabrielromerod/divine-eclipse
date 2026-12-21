namespace Divine.Combat
{
    /// <summary>
    /// Independent switches for the latency work, read from the Netcode section. Turning one off returns
    /// that feature to the earlier behavior. The cast buffer and the target hint change the simulation,
    /// so each room journals the values it started with and recovery replays it with those. A change
    /// to either reaches rooms that start after the restart. The other switches apply at once.
    /// </summary>
    public sealed class NetcodeOptions
    {
        public bool InputAck { get; set; } = true;
        public bool CastStatus { get; set; } = true;
        /// <summary>Steps an early cast request may wait for its cooldown. 0 drops it as before.</summary>
        public int CastBufferSteps { get; set; } = 3;
        public bool TargetHint { get; set; } = true;
        public bool Protocol2 { get; set; } = true;
        public bool StepAlignedPump { get; set; } = true;
        public bool ReadPath { get; set; } = true;

        /// <summary>These options with a room's own simulation values.</summary>
        public NetcodeOptions For(int buffer, bool hint)
        {
            var copy = (NetcodeOptions)MemberwiseClone();
            copy.CastBufferSteps = buffer;
            copy.TargetHint = hint;
            return copy;
        }

        /// <summary>The journal row that lets recovery replay a room with the same simulation values.</summary>
        public string Journal() => "{\"buffer\":" + CastBufferSteps + ",\"target\":" + (TargetHint ? "true" : "false") + "}";
    }
}
