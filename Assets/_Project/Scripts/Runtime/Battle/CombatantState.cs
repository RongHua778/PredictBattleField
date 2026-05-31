using System;

namespace PredictBattleField.Battle
{
    [Serializable]
    public sealed class CombatantState
    {
        public CombatantState(BattleParticipantDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (string.IsNullOrWhiteSpace(definition.Id))
            {
                throw new ArgumentException("Combatant id cannot be empty.", nameof(definition));
            }

            Id = definition.Id;
            DisplayName = definition.DisplayName;
            Team = definition.Team;
            Row = definition.Row;
            Attack = definition.Attack;
            Defense = definition.Defense;
            Speed = definition.Speed;
            MaxHealth = definition.Health;
            CurrentHealth = definition.Health;
            SkillSlot = definition.SkillSlot;
            IsActive = true;
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public TeamId Team { get; private set; }
        public BattleRow Row { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int Speed { get; private set; }
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        public SkillDefinition SkillSlot { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsConfused { get; private set; }
        public bool IsAlive => IsActive && CurrentHealth > 0;

        public int TakeDamage(int damage)
        {
            var appliedDamage = Math.Max(0, damage);
            CurrentHealth = Math.Max(0, CurrentHealth - appliedDamage);

            if (CurrentHealth <= 0)
            {
                IsActive = false;
            }

            return appliedDamage;
        }

        public int Heal(int amount)
        {
            var appliedHeal = Math.Max(0, Math.Min(amount, MaxHealth - CurrentHealth));
            CurrentHealth += appliedHeal;
            return appliedHeal;
        }

        public void SetConfused(bool isConfused)
        {
            IsConfused = isConfused;
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
