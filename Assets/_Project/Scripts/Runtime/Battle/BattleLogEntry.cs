namespace PredictBattleField.Battle
{
    public readonly struct BattleLogEntry
    {
        public BattleLogEntry(int round, BattlePhase phase, string message, CombatantHealthSnapshot[] healthSnapshots)
        {
            Round = round;
            Phase = phase;
            Message = message;
            HealthSnapshots = healthSnapshots;
        }

        public int Round { get; }
        public BattlePhase Phase { get; }
        public string Message { get; }
        public CombatantHealthSnapshot[] HealthSnapshots { get; }
    }
}
