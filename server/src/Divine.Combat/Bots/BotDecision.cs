namespace Divine.Combat
{
    // Seat indices and public game facts only. Never log challenges or credentials.
    public sealed record BotDecision(long Step,int Seat,string Difficulty,string Role,string Intent,int Target,
        float X,float Z,int Slot,float HpFraction);
}
