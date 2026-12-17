namespace Divine.Core
{
    /// <summary>Only funded rooms can enter combat. Wallets and transports are outside the engine.</summary>
    public interface IGameEngine
    {
        void Start(MatchStart match);
        void AdvanceStep();
        MatchResult? Result { get; }
    }
}
