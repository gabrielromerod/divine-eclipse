using System.Collections.Generic;

namespace Divine.Core
{
    public interface IBotSeats
    {
        List<string> Available(int count);
        void OnHumanPayments(MatchEntry room);
    }
}
