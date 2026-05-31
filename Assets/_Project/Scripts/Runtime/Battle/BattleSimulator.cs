using System;
using System.Collections.Generic;
using System.Linq;

namespace PredictBattleField.Battle
{
    public sealed class BattleSimulator : IBattleSimulator
    {
        public BattleState CreateBattle(BattleConfig config)
        {
            return CreateBattle(config, config.RandomSeed);
        }

        public BattleState CreateBattle(BattleConfig config, int randomSeed)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var state = new BattleState(config, randomSeed);
            state.AdvancePhase(BattlePhase.Setup);

            foreach (var participant in config.GetInitialParticipants())
            {
                state.AddCombatant(participant.CreateState());
            }

            return state;
        }

        public void Step(BattleState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (state.Phase == BattlePhase.Finished)
            {
                return;
            }

            if (TryFinishByDefeat(state))
            {
                return;
            }

            state.AdvanceRound();
            state.AdvancePhase(BattlePhase.RoundStart);

            var actionOrder = CreateActionOrder(state);

            foreach (var actor in actionOrder)
            {
                if (!actor.IsAlive)
                {
                    continue;
                }

                state.AdvancePhase(BattlePhase.TurnStart);
                state.AdvancePhase(BattlePhase.Acting);
                TryExecuteActiveSkill(state, actor);
                var normalAttackSucceeded = ExecuteNormalAttack(state, actor);
                TryExecuteChaseSkill(state, actor, normalAttackSucceeded);
                state.AdvancePhase(BattlePhase.TurnEnd);

                if (TryFinishByDefeat(state))
                {
                    return;
                }
            }

            state.AdvancePhase(BattlePhase.RoundEnd);

            if (state.Round >= state.Config.MaxRounds)
            {
                FinishByMaxRounds(state);
            }
        }

        public IReadOnlyList<CombatantState> CreateActionOrder(BattleState state)
        {
            return state.AliveCombatants
                .GroupBy(combatant => combatant.Speed)
                .OrderByDescending(group => group.Key)
                .SelectMany(group => Shuffle(group.ToList(), state.Random))
                .ToList();
        }

        public int CalculateNormalAttackDamage(CombatantState attacker, CombatantState target)
        {
            var denominator = attacker.Attack + target.Defense * 0.8f;
            if (denominator <= 0f)
            {
                return 0;
            }

            var damage = attacker.Attack * attacker.Attack / denominator;
            return (int)Math.Ceiling(damage);
        }

        public void RunToEnd(BattleState state)
        {
            while (state.Phase != BattlePhase.Finished)
            {
                Step(state);
            }
        }

        private void TryExecuteActiveSkill(BattleState state, CombatantState actor)
        {
            var skill = actor.SkillSlot;
            if (skill == null || !skill.IsConfigured || skill.Kind != SkillKind.Active)
            {
                return;
            }

            var roll = state.Random.Next(100);
            if (roll >= skill.TriggerChancePercent)
            {
                return;
            }

            ExecuteSkill(state, actor, skill);
        }

        private void TryExecuteChaseSkill(BattleState state, CombatantState actor, bool normalAttackSucceeded)
        {
            var skill = actor.SkillSlot;
            if (!normalAttackSucceeded || skill == null || !skill.IsConfigured || skill.Kind != SkillKind.Chase)
            {
                return;
            }

            var roll = state.Random.Next(100);
            if (roll >= skill.TriggerChancePercent)
            {
                return;
            }

            ExecuteSkill(state, actor, skill);
        }

        private void ExecuteSkill(BattleState state, CombatantState actor, SkillDefinition skill)
        {
            var targets = GetTargetsInRange(state, actor, skill.Range, skill.TargetSelection)
                .OrderBy(_ => state.Random.Next())
                .Take(skill.TargetCount)
                .ToList();

            if (targets.Count == 0)
            {
                state.AddLog(actor.DisplayName + " triggers " + skill.DisplayName + " but has no legal target in range " + skill.Range + ".");
                return;
            }

            state.AddLog(actor.DisplayName + " triggers " + skill.DisplayName + ".");

            foreach (var target in targets)
            {
                ApplySkillEffect(state, actor, skill, target);
            }
        }

        private void ApplySkillEffect(BattleState state, CombatantState actor, SkillDefinition skill, CombatantState target)
        {
            switch (skill.SkillId)
            {
                case SkillId.Cleave:
                    ApplyCleave(state, actor, target);
                    break;
                case SkillId.Heal:
                    ApplyHeal(state, actor, target);
                    break;
                default:
                    state.AddLog(skill.DisplayName + " has no implemented effect.");
                    break;
            }
        }

        private void ApplyCleave(BattleState state, CombatantState actor, CombatantState target)
        {
            var damage = (int)Math.Ceiling(CalculateNormalAttackDamage(actor, target) * 1.5f);
            target.TakeDamage(damage);

            state.AddLog(
                actor.DisplayName + " cleaves " + target.DisplayName +
                " for " + damage +
                " damage. " + target.DisplayName +
                " HP: " + target.CurrentHealth + "/" + target.MaxHealth + ".");

            RemoveIfDefeated(state, target);
        }

        private static void ApplyHeal(BattleState state, CombatantState actor, CombatantState target)
        {
            var heal = target.Heal(15);

            state.AddLog(
                actor.DisplayName + " heals " + target.DisplayName +
                " for " + heal +
                " HP. " + target.DisplayName +
                " HP: " + target.CurrentHealth + "/" + target.MaxHealth + ".");
        }

        private bool ExecuteNormalAttack(BattleState state, CombatantState actor)
        {
            var targets = GetNormalAttackTargets(state, actor);
            if (targets.Count == 0)
            {
                state.AddLog(actor.DisplayName + " has no valid normal attack target.");
                return false;
            }

            var target = targets[0];
            var damage = CalculateNormalAttackDamage(actor, target);
            target.TakeDamage(damage);

            state.AddLog(
                actor.DisplayName + " attacks " + target.DisplayName +
                " for " + damage +
                " damage. " + target.DisplayName +
                " HP: " + target.CurrentHealth + "/" + target.MaxHealth + ".");

            RemoveIfDefeated(state, target);
            return true;
        }

        public IReadOnlyList<CombatantState> GetNormalAttackTargets(BattleState state, CombatantState actor)
        {
            if (actor.IsConfused)
            {
                return state.AliveCombatants
                    .Where(target => target != actor)
                    .OrderBy(_ => state.Random.Next())
                    .Take(1)
                    .ToList();
            }

            var enemyTargets = state.PositionOrder
                .Where(target => target.IsAlive && target.Team != actor.Team)
                .ToList();

            if (actor.Team == TeamId.Enemy)
            {
                enemyTargets.Reverse();
            }

            return enemyTargets.Take(1).ToList();
        }

        private IReadOnlyList<CombatantState> GetTargetsInRange(
            BattleState state,
            CombatantState actor,
            int range,
            SkillTargetSelection targetSelection)
        {
            return state.AliveCombatants
                .Where(target => IsLegalTarget(actor, target, targetSelection))
                .Where(target => state.GetDistance(actor, target) <= range)
                .ToList();
        }

        private static bool IsLegalTarget(
            CombatantState actor,
            CombatantState target,
            SkillTargetSelection targetSelection)
        {
            if (actor.IsConfused)
            {
                return target != actor;
            }

            if (targetSelection == SkillTargetSelection.Ally)
            {
                return target.Team == actor.Team;
            }

            return target.Team != actor.Team;
        }

        private static void RemoveIfDefeated(BattleState state, CombatantState target)
        {
            if (target.IsAlive)
            {
                return;
            }

            state.RemoveFromPositionOrder(target);
        }

        private static IEnumerable<CombatantState> Shuffle(IList<CombatantState> source, Random random)
        {
            for (var i = source.Count - 1; i > 0; i--)
            {
                var swapIndex = random.Next(i + 1);
                var current = source[i];
                source[i] = source[swapIndex];
                source[swapIndex] = current;
            }

            return source;
        }

        private static bool TryFinishByDefeat(BattleState state)
        {
            if (state.IsTeamDefeated(TeamId.Player) && state.IsTeamDefeated(TeamId.Enemy))
            {
                state.Finish(BattleResultType.Draw);
                return true;
            }

            if (state.IsTeamDefeated(TeamId.Enemy))
            {
                state.Finish(BattleResultType.PlayerVictory);
                return true;
            }

            if (state.IsTeamDefeated(TeamId.Player))
            {
                state.Finish(BattleResultType.EnemyVictory);
                return true;
            }

            return false;
        }

        private static void FinishByMaxRounds(BattleState state)
        {
            var playerAliveCount = state.GetAliveCount(TeamId.Player);
            var enemyAliveCount = state.GetAliveCount(TeamId.Enemy);
            var playerHealthTotal = state.GetAliveHealthTotal(TeamId.Player);
            var enemyHealthTotal = state.GetAliveHealthTotal(TeamId.Enemy);

            if (playerAliveCount > enemyAliveCount)
            {
                state.Finish(BattleResultType.PlayerVictory);
                return;
            }

            if (enemyAliveCount > playerAliveCount)
            {
                state.Finish(BattleResultType.EnemyVictory);
                return;
            }

            if (playerHealthTotal > enemyHealthTotal)
            {
                state.Finish(BattleResultType.PlayerVictory);
                return;
            }

            if (enemyHealthTotal > playerHealthTotal)
            {
                state.Finish(BattleResultType.EnemyVictory);
                return;
            }

            state.Finish(BattleResultType.Draw);
        }
    }
}
