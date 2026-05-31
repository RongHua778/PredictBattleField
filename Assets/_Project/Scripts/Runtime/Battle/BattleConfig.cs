using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PredictBattleField.Battle
{
    [CreateAssetMenu(menuName = "Predict Battle Field/Battle Config", fileName = "BattleConfig")]
    public sealed class BattleConfig : ScriptableObject
    {
        [SerializeField] private int maxRounds = 10;
        [SerializeField] private int randomSeed = 12345;
        [SerializeField] private List<BattleParticipantDefinition> playerLineup = new List<BattleParticipantDefinition>();
        [SerializeField] private List<BattleParticipantDefinition> enemyLineup = new List<BattleParticipantDefinition>();

        public int MaxRounds => Mathf.Max(1, maxRounds);
        public int RandomSeed => randomSeed;
        public IReadOnlyList<BattleParticipantDefinition> PlayerLineup => playerLineup;
        public IReadOnlyList<BattleParticipantDefinition> EnemyLineup => enemyLineup;

        public IReadOnlyList<BattleParticipantDefinition> Participants => GetInitialParticipants().ToList();

        public IEnumerable<BattleParticipantDefinition> GetInitialParticipants()
        {
            foreach (var participant in GetTeamParticipants(playerLineup, TeamId.Player, BattleRow.Back, BattleRow.Middle, BattleRow.Front))
            {
                yield return participant;
            }

            foreach (var participant in GetTeamParticipants(enemyLineup, TeamId.Enemy, BattleRow.Front, BattleRow.Middle, BattleRow.Back))
            {
                yield return participant;
            }
        }

        public void ConfigureForTests(
            int maxRounds,
            int randomSeed,
            IEnumerable<BattleParticipantDefinition> playerLineup,
            IEnumerable<BattleParticipantDefinition> enemyLineup)
        {
            this.maxRounds = maxRounds;
            this.randomSeed = randomSeed;
            this.playerLineup = playerLineup == null ? new List<BattleParticipantDefinition>() : playerLineup.ToList();
            this.enemyLineup = enemyLineup == null ? new List<BattleParticipantDefinition>() : enemyLineup.ToList();
        }

        [ContextMenu("Fill Sample 3v3 Lineup")]
        private void FillSampleLineup()
        {
            maxRounds = 10;
            randomSeed = 12345;

            playerLineup = new List<BattleParticipantDefinition>
            {
                new BattleParticipantDefinition("player-back", "A Back", TeamId.Player, BattleRow.Back, 18, 6, 12, 80),
                new BattleParticipantDefinition("player-middle", "A Middle", TeamId.Player, BattleRow.Middle, 14, 8, 10, 100),
                new BattleParticipantDefinition("player-front", "A Front", TeamId.Player, BattleRow.Front, 12, 12, 8, 130)
            };

            enemyLineup = new List<BattleParticipantDefinition>
            {
                new BattleParticipantDefinition("enemy-back", "B Back", TeamId.Enemy, BattleRow.Back, 17, 5, 13, 75),
                new BattleParticipantDefinition("enemy-middle", "B Middle", TeamId.Enemy, BattleRow.Middle, 13, 9, 9, 105),
                new BattleParticipantDefinition("enemy-front", "B Front", TeamId.Enemy, BattleRow.Front, 11, 13, 7, 135)
            };
        }

        private static IEnumerable<BattleParticipantDefinition> GetTeamParticipants(
            IEnumerable<BattleParticipantDefinition> source,
            TeamId team,
            params BattleRow[] rows)
        {
            foreach (var row in rows)
            {
                var participant = source.FirstOrDefault(item => item != null && item.Team == team && item.Row == row);
                if (participant != null)
                {
                    yield return participant;
                }
            }
        }
    }
}
