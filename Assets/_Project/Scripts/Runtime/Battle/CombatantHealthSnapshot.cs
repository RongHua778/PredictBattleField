namespace PredictBattleField.Battle
{
    public readonly struct CombatantHealthSnapshot
    {
        public CombatantHealthSnapshot(string combatantId, int currentHealth, int maxHealth)
        {
            CombatantId = combatantId;
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }

        public string CombatantId { get; }
        public int CurrentHealth { get; }
        public int MaxHealth { get; }
    }
}

