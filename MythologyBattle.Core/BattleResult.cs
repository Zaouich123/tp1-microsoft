namespace MythologyBattle.Core
{
    public class BattleResult
    {
        public Deity? Winner { get; set; }
        public Deity? Loser { get; set; }
        public bool IsDraw { get; set; }
    }
}
