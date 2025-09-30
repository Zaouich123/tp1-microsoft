using System.Collections.Generic;
using System.Linq;

namespace MythologyBattle.Core
{
    public static class BattleService
    {
        private static readonly Dictionary<Deity, (Deity[] beats, Deity[] losesTo)> Rules =
            new Dictionary<Deity, (Deity[], Deity[])>
        {
            { Deity.Zeus, (new[] { Deity.Ares, Deity.Poseidon }, new[] { Deity.Athena, Deity.Hades }) },
            { Deity.Athena, (new[] { Deity.Zeus, Deity.Ares }, new[] { Deity.Artemis, Deity.Poseidon }) },
            { Deity.Hades, (new[] { Deity.Zeus, Deity.Artemis }, new[] { Deity.Poseidon, Deity.Ares }) },
            { Deity.Ares, (new[] { Deity.Hades, Deity.Artemis }, new[] { Deity.Zeus, Deity.Athena }) },
            { Deity.Poseidon, (new[] { Deity.Athena, Deity.Hades }, new[] { Deity.Zeus, Deity.Artemis }) },
            { Deity.Artemis, (new[] { Deity.Poseidon, Deity.Athena }, new[] { Deity.Hades, Deity.Ares }) },
        };

        public static BattleResult Fight(Deity d1, Deity d2)
        {
            if (d1 == d2)
                return new BattleResult { IsDraw = true };

            if (Rules[d1].beats.Contains(d2))
                return new BattleResult { Winner = d1, Loser = d2 };

            if (Rules[d2].beats.Contains(d1))
                return new BattleResult { Winner = d2, Loser = d1 };

            return new BattleResult { IsDraw = true };
        }
    }
}
