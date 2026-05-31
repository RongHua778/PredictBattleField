using System;
using UnityEngine;

namespace PredictBattleField.Battle
{
    [Serializable]
    public sealed class SkillDefinition
    {
        [SerializeField] private SkillId skillId = SkillId.None;
        [SerializeField] private SkillKind kind = SkillKind.None;
        [SerializeField] private string displayName = "None";
        [SerializeField] private int triggerChancePercent;
        [SerializeField] private int range;
        [SerializeField] private int targetCount;
        [SerializeField] private SkillTargetSelection targetSelection = SkillTargetSelection.Enemy;

        public SkillId SkillId => skillId;
        public SkillKind Kind => kind;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? skillId.ToString() : displayName;
        public int TriggerChancePercent => Mathf.Clamp(triggerChancePercent, 0, 100);
        public int Range => Mathf.Max(0, range);
        public int TargetCount => Mathf.Max(0, targetCount);
        public SkillTargetSelection TargetSelection => targetSelection;
        public bool IsConfigured => skillId != SkillId.None && kind != SkillKind.None;

        public SkillDefinition()
        {
        }

        public SkillDefinition(
            SkillId skillId,
            SkillKind kind,
            string displayName,
            int triggerChancePercent,
            int range,
            int targetCount,
            SkillTargetSelection targetSelection)
        {
            this.skillId = skillId;
            this.kind = kind;
            this.displayName = displayName;
            this.triggerChancePercent = triggerChancePercent;
            this.range = range;
            this.targetCount = targetCount;
            this.targetSelection = targetSelection;
        }

        public static SkillDefinition Cleave()
        {
            return new SkillDefinition(SkillId.Cleave, SkillKind.Active, "Cleave", 35, 3, 1, SkillTargetSelection.Enemy);
        }

        public static SkillDefinition Heal()
        {
            return new SkillDefinition(SkillId.Heal, SkillKind.Active, "Heal", 50, 3, 1, SkillTargetSelection.Ally);
        }
    }
}

