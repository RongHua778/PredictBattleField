using System;
using UnityEngine;

namespace PredictBattleField.Battle
{
    [Serializable]
    public sealed class BattleParticipantDefinition
    {
        [SerializeField] private string id = "combatant";
        [SerializeField] private string displayName = "Combatant";
        [SerializeField] private TeamId team = TeamId.Player;
        [SerializeField] private BattleRow row = BattleRow.Front;
        [SerializeField] private int attack = 10;
        [SerializeField] private int defense = 5;
        [SerializeField] private int speed = 10;
        [SerializeField] private int health = 100;
        [SerializeField] private SkillDefinition skillSlot = new SkillDefinition();

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        public TeamId Team => team;
        public BattleRow Row => row;
        public int Attack => Mathf.Max(0, attack);
        public int Defense => Mathf.Max(0, defense);
        public int Speed => Mathf.Max(0, speed);
        public int Health => Mathf.Max(1, health);
        public SkillDefinition SkillSlot => skillSlot;

        public BattleParticipantDefinition()
        {
        }

        public BattleParticipantDefinition(
            string id,
            string displayName,
            TeamId team,
            BattleRow row,
            int attack,
            int defense,
            int speed,
            int health,
            SkillDefinition skillSlot = null)
        {
            this.id = id;
            this.displayName = displayName;
            this.team = team;
            this.row = row;
            this.attack = attack;
            this.defense = defense;
            this.speed = speed;
            this.health = health;
            this.skillSlot = skillSlot ?? new SkillDefinition();
        }

        public CombatantState CreateState()
        {
            return new CombatantState(this);
        }
    }
}
