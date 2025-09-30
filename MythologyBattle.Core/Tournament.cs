using System;
using System.Collections.Generic;
using System.Linq;

namespace MythologyBattle.Core
{
    public class Tournament
    {
        private readonly Random _rng = new Random();

        public Dictionary<Deity, int> Run(int rounds)
        {
            var values = Enum.GetValues<Deity>();
            var scores = values.ToDictionary(d => d, d => 0);

            for (int i = 0; i < rounds; i++)
            {
                var d1 = GetRandomDeity();
                var d2 = GetRandomDeity();

                var result = BattleService.Fight(d1, d2);
                if (!result.IsDraw && result.Winner.HasValue)
                {
                    scores[result.Winner.Value]++;
                }
            }

            return scores;
        }

        private Deity GetRandomDeity()
        {
            var values = Enum.GetValues<Deity>();
            return values[_rng.Next(values.Length)];
        }
    }
}
