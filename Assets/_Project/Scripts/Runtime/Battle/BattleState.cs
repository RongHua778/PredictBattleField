using System.Collections.Generic;
using System.Linq;

namespace PredictBattleField.Battle
{
    public sealed class BattleState
    {
        private readonly List<CombatantState> combatants = new List<CombatantState>();
        private readonly List<CombatantState> positionOrder = new List<CombatantState>();
        private readonly List<BattleLogEntry> log = new List<BattleLogEntry>();

        public BattleState(BattleConfig config)
            : this(config, config.RandomSeed)
        {
        }

        public BattleState(BattleConfig config, int randomSeed)
        {
            Config = config;
            Random = new System.Random(randomSeed);
        }

        public BattleConfig Config { get; }
        public System.Random Random { get; }
        public BattlePhase Phase { get; private set; } = BattlePhase.NotStarted;
        public int Round { get; private set; }
        public BattleResultType Result { get; private set; } = BattleResultType.None;
        public IReadOnlyList<CombatantState> Combatants => combatants;
        public IReadOnlyList<CombatantState> PositionOrder => positionOrder;
        public IEnumerable<CombatantState> AliveCombatants => positionOrder.Where(combatant => combatant.IsAlive);
        public IReadOnlyList<BattleLogEntry> Log => log;

        public void AddCombatant(CombatantState combatant)
        {
            combatants.Add(combatant);
            positionOrder.Add(combatant);
        }

        public void AdvancePhase(BattlePhase phase)
        {
            Phase = phase;
        }

        public void AdvanceRound()
        {
            Round++;
        }

        public void Finish(BattleResultType result)
        {
            Result = result;
            AdvancePhase(BattlePhase.Finished);
        }

        public int GetDistance(CombatantState attacker, CombatantState target)
        {
            var attackerIndex = positionOrder.IndexOf(attacker);
            var targetIndex = positionOrder.IndexOf(target);

            if (attackerIndex < 0 || targetIndex < 0)
            {
                return int.MaxValue;
            }

            return System.Math.Abs(attackerIndex - targetIndex);
        }

        public void RemoveFromPositionOrder(CombatantState combatant)
        {
            positionOrder.Remove(combatant);
        }

        public void AddLog(string message)
        {
            log.Add(new BattleLogEntry(Round, Phase, message, CreateHealthSnapshots()));
        }

        public bool IsTeamDefeated(TeamId team)
        {
            return !positionOrder.Any(combatant => combatant.Team == team && combatant.IsAlive);
        }

        public int GetAliveCount(TeamId team)
        {
            return positionOrder.Count(combatant => combatant.Team == team && combatant.IsAlive);
        }

        public int GetAliveHealthTotal(TeamId team)
        {
            return positionOrder
                .Where(combatant => combatant.Team == team && combatant.IsAlive)
                .Sum(combatant => combatant.CurrentHealth);
        }

        private CombatantHealthSnapshot[] CreateHealthSnapshots()
        {
            return combatants
                .Select(combatant => new CombatantHealthSnapshot(combatant.Id, combatant.CurrentHealth, combatant.MaxHealth))
                .ToArray();
        }
    }
}
