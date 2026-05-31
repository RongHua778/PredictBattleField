using NUnit.Framework;
using PredictBattleField.Battle;
using UnityEngine;
using System.Linq;

namespace PredictBattleField.Tests
{
    public sealed class BattleSimulatorTests
    {
        [Test]
        public void CreateBattle_UsesFixedInitialDistances()
        {
            var config = CreateStandardConfig();
            var simulator = new BattleSimulator();

            var state = simulator.CreateBattle(config);

            var playerFront = state.Combatants.First(combatant => combatant.Team == TeamId.Player && combatant.Row == BattleRow.Front);
            var enemyFront = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy && combatant.Row == BattleRow.Front);
            var playerMiddle = state.Combatants.First(combatant => combatant.Team == TeamId.Player && combatant.Row == BattleRow.Middle);
            var enemyMiddle = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy && combatant.Row == BattleRow.Middle);

            Assert.AreEqual(1, state.GetDistance(playerFront, enemyFront));
            Assert.AreEqual(3, state.GetDistance(playerMiddle, enemyMiddle));

            Object.DestroyImmediate(config);
        }

        [Test]
        public void RemoveFromPositionOrder_RecalculatesDistance()
        {
            var config = CreateStandardConfig();
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            var playerFront = state.Combatants.First(combatant => combatant.Team == TeamId.Player && combatant.Row == BattleRow.Front);
            var enemyFront = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy && combatant.Row == BattleRow.Front);
            var enemyMiddle = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy && combatant.Row == BattleRow.Middle);

            enemyFront.TakeDamage(999);
            state.RemoveFromPositionOrder(enemyFront);

            Assert.AreEqual(1, state.GetDistance(playerFront, enemyMiddle));

            Object.DestroyImmediate(config);
        }

        [Test]
        public void CreateActionOrder_SortsBySpeedAndUsesSeededTieShuffle()
        {
            var configA = CreateTieSpeedConfig(77);
            var configB = CreateTieSpeedConfig(77);
            var simulator = new BattleSimulator();

            var orderA = simulator.CreateActionOrder(simulator.CreateBattle(configA)).Select(combatant => combatant.Id).ToArray();
            var orderB = simulator.CreateActionOrder(simulator.CreateBattle(configB)).Select(combatant => combatant.Id).ToArray();

            CollectionAssert.AreEqual(orderA, orderB);
            Assert.AreEqual("fast", orderA[0]);

            Object.DestroyImmediate(configA);
            Object.DestroyImmediate(configB);
        }

        [Test]
        public void GetNormalAttackTargets_ReturnsEnemyFrontline()
        {
            var config = CreateStandardConfig();
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);
            var playerBack = state.Combatants.First(combatant => combatant.Team == TeamId.Player && combatant.Row == BattleRow.Back);

            var targets = simulator.GetNormalAttackTargets(state, playerBack);

            Assert.AreEqual(1, targets.Count);
            Assert.AreEqual(BattleRow.Front, targets[0].Row);
            Assert.AreEqual(TeamId.Enemy, targets[0].Team);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void GetNormalAttackTargets_EnemyReturnsPlayerFrontline()
        {
            var config = CreateStandardConfig();
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);
            var enemyBack = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy && combatant.Row == BattleRow.Back);

            var targets = simulator.GetNormalAttackTargets(state, enemyBack);

            Assert.AreEqual(1, targets.Count);
            Assert.AreEqual(BattleRow.Front, targets[0].Row);
            Assert.AreEqual(TeamId.Player, targets[0].Team);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void GetNormalAttackTargets_WhenConfusedCanTargetAnyOtherCombatant()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-back", "Player Back", TeamId.Player, BattleRow.Back, 1, 0, 10, 100),
                new BattleParticipantDefinition("player-middle", "Player Middle", TeamId.Player, BattleRow.Middle, 1, 0, 1, 100)
            };
            var enemy = new BattleParticipantDefinition[0];
            var config = CreateConfig(30, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);
            var actor = state.Combatants.First(combatant => combatant.Id == "player-back");
            actor.SetConfused(true);

            var targets = simulator.GetNormalAttackTargets(state, actor);

            Assert.AreEqual(1, targets.Count);
            Assert.AreEqual("player-middle", targets[0].Id);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void CalculateNormalAttackDamage_CeilsFormulaResult()
        {
            var attacker = new BattleParticipantDefinition("attacker", "Attacker", TeamId.Player, BattleRow.Front, 10, 0, 1, 100).CreateState();
            var target = new BattleParticipantDefinition("target", "Target", TeamId.Enemy, BattleRow.Front, 1, 5, 1, 100).CreateState();
            var simulator = new BattleSimulator();

            var damage = simulator.CalculateNormalAttackDamage(attacker, target);

            Assert.AreEqual(8, damage);
        }

        [Test]
        public void SkillFactories_UseConfiguredActiveSkillValues()
        {
            var cleave = SkillDefinition.Cleave();
            var heal = SkillDefinition.Heal();

            Assert.AreEqual(SkillId.Cleave, cleave.SkillId);
            Assert.AreEqual(SkillKind.Active, cleave.Kind);
            Assert.AreEqual(35, cleave.TriggerChancePercent);
            Assert.AreEqual(3, cleave.Range);
            Assert.AreEqual(1, cleave.TargetCount);
            Assert.AreEqual(SkillTargetSelection.Enemy, cleave.TargetSelection);

            Assert.AreEqual(SkillId.Heal, heal.SkillId);
            Assert.AreEqual(SkillKind.Active, heal.Kind);
            Assert.AreEqual(50, heal.TriggerChancePercent);
            Assert.AreEqual(3, heal.Range);
            Assert.AreEqual(1, heal.TargetCount);
            Assert.AreEqual(SkillTargetSelection.Ally, heal.TargetSelection);
        }

        [Test]
        public void Step_ActiveCleaveCanTriggerBeforeNormalAttack()
        {
            var cleave = new SkillDefinition(SkillId.Cleave, SkillKind.Active, "Cleave", 100, 3, 1, SkillTargetSelection.Enemy);
            var player = new[]
            {
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 10, 0, 10, 100, cleave)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 1, 0, 1, 100)
            };
            var config = CreateConfig(1, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            simulator.Step(state);

            var target = state.Combatants.First(combatant => combatant.Team == TeamId.Enemy);
            Assert.AreEqual(75, target.CurrentHealth);
            Assert.IsTrue(state.Log.Any(entry => entry.Message.Contains("triggers Cleave")));

            Object.DestroyImmediate(config);
        }

        [Test]
        public void Step_ActiveHealCanTargetAlly()
        {
            var heal = new SkillDefinition(SkillId.Heal, SkillKind.Active, "Heal", 100, 3, 1, SkillTargetSelection.Ally);
            var player = new[]
            {
                new BattleParticipantDefinition("player-back", "Player Back", TeamId.Player, BattleRow.Back, 1, 0, 10, 50, heal),
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 1, 0, 1, 100)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 0, 0, 1, 100)
            };
            var config = CreateConfig(1, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);
            var actor = state.Combatants.First(combatant => combatant.Id == "player-back");
            var ally = state.Combatants.First(combatant => combatant.Id == "player-front");
            actor.TakeDamage(20);
            ally.TakeDamage(20);
            var healthBefore = state.GetAliveHealthTotal(TeamId.Player);

            simulator.Step(state);

            Assert.AreEqual(healthBefore + 15, state.GetAliveHealthTotal(TeamId.Player));
            Assert.IsTrue(state.Log.Any(entry => entry.Message.Contains("triggers Heal")));

            Object.DestroyImmediate(config);
        }

        [Test]
        public void Step_FinishesWhenEnemyTeamDefeated()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 999, 0, 10, 100)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 1, 0, 1, 10)
            };
            var config = CreateConfig(10, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            simulator.Step(state);

            Assert.AreEqual(BattlePhase.Finished, state.Phase);
            Assert.AreEqual(BattleResultType.PlayerVictory, state.Result);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void Step_FinishesAfterCompletingMaxRound()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 1, 0, 10, 100)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 1, 0, 1, 100)
            };
            var config = CreateConfig(1, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            simulator.Step(state);

            Assert.AreEqual(BattlePhase.Finished, state.Phase);
            Assert.AreEqual(BattleResultType.Draw, state.Result);
            Assert.AreEqual(1, state.Round);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void Step_PlayerWinsAtMaxRoundsWithMoreSurvivors()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-back", "Player Back", TeamId.Player, BattleRow.Back, 1, 0, 10, 100),
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 1, 0, 9, 100)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 1, 0, 1, 100)
            };
            var config = CreateConfig(1, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            simulator.Step(state);

            Assert.AreEqual(BattleResultType.PlayerVictory, state.Result);

            Object.DestroyImmediate(config);
        }

        [Test]
        public void Step_EnemyWinsAtMaxRoundsWithHigherTotalHealthWhenSurvivorsTie()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 1, 0, 10, 80)
            };
            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 1, 0, 1, 100)
            };
            var config = CreateConfig(1, 1, player, enemy);
            var simulator = new BattleSimulator();
            var state = simulator.CreateBattle(config);

            simulator.Step(state);

            Assert.AreEqual(BattleResultType.EnemyVictory, state.Result);

            Object.DestroyImmediate(config);
        }

        private static BattleConfig CreateStandardConfig()
        {
            var player = new[]
            {
                new BattleParticipantDefinition("player-back", "Player Back", TeamId.Player, BattleRow.Back, 10, 5, 3, 100),
                new BattleParticipantDefinition("player-middle", "Player Middle", TeamId.Player, BattleRow.Middle, 10, 5, 4, 100),
                new BattleParticipantDefinition("player-front", "Player Front", TeamId.Player, BattleRow.Front, 10, 5, 5, 100)
            };

            var enemy = new[]
            {
                new BattleParticipantDefinition("enemy-back", "Enemy Back", TeamId.Enemy, BattleRow.Back, 10, 5, 3, 100),
                new BattleParticipantDefinition("enemy-middle", "Enemy Middle", TeamId.Enemy, BattleRow.Middle, 10, 5, 4, 100),
                new BattleParticipantDefinition("enemy-front", "Enemy Front", TeamId.Enemy, BattleRow.Front, 10, 5, 5, 100)
            };

            return CreateConfig(30, 12345, player, enemy);
        }

        private static BattleConfig CreateTieSpeedConfig(int seed)
        {
            var player = new[]
            {
                new BattleParticipantDefinition("tie-a", "Tie A", TeamId.Player, BattleRow.Back, 10, 5, 10, 100),
                new BattleParticipantDefinition("tie-b", "Tie B", TeamId.Player, BattleRow.Middle, 10, 5, 10, 100),
                new BattleParticipantDefinition("fast", "Fast", TeamId.Player, BattleRow.Front, 10, 5, 20, 100)
            };

            var enemy = new[]
            {
                new BattleParticipantDefinition("tie-c", "Tie C", TeamId.Enemy, BattleRow.Front, 10, 5, 10, 100)
            };

            return CreateConfig(30, seed, player, enemy);
        }

        private static BattleConfig CreateConfig(
            int maxRounds,
            int randomSeed,
            BattleParticipantDefinition[] player,
            BattleParticipantDefinition[] enemy)
        {
            var config = ScriptableObject.CreateInstance<BattleConfig>();
            config.ConfigureForTests(maxRounds, randomSeed, player, enemy);
            return config;
        }
    }
}
