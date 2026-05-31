using System;
using System.Collections.Generic;
using System.Linq;
using PredictBattleField.Battle;
using UnityEngine;

namespace PredictBattleField.UI
{
    public static class CharacterLineupUIBinder
    {
        public static void BindLineup(
            BattleConfig battleConfig,
            CharacterSlotView[] playerSlots,
            CharacterSlotView[] enemySlots)
        {
            if (battleConfig == null)
            {
                Debug.LogWarning("CharacterLineupUIBinder requires a BattleConfig.");
                return;
            }

            var participants = battleConfig.GetInitialParticipants().ToList();
            var playerParticipants = participants.Where(participant => participant.Team == TeamId.Player).ToList();
            var enemyParticipants = participants.Where(participant => participant.Team == TeamId.Enemy).ToList();
            var resolvedPlayerSlots = GetConfiguredSlots(playerSlots);
            var resolvedEnemySlots = GetConfiguredSlots(enemySlots);

            if (resolvedPlayerSlots.Count == 0 || resolvedEnemySlots.Count == 0)
            {
                ResolveAutoSlots(out resolvedPlayerSlots, out resolvedEnemySlots);
            }

            BindGroup(resolvedPlayerSlots, playerParticipants, "Player");
            BindGroup(resolvedEnemySlots, enemyParticipants, "Enemy");
        }

        public static void UpdateHealth(
            BattleConfig battleConfig,
            CharacterSlotView[] playerSlots,
            CharacterSlotView[] enemySlots,
            IReadOnlyList<CombatantHealthSnapshot> healthSnapshots)
        {
            if (battleConfig == null || healthSnapshots == null || healthSnapshots.Count == 0)
            {
                return;
            }

            var participants = battleConfig.GetInitialParticipants().ToList();
            var playerParticipants = participants.Where(participant => participant.Team == TeamId.Player).ToList();
            var enemyParticipants = participants.Where(participant => participant.Team == TeamId.Enemy).ToList();
            var resolvedPlayerSlots = GetConfiguredSlots(playerSlots);
            var resolvedEnemySlots = GetConfiguredSlots(enemySlots);

            if (resolvedPlayerSlots.Count == 0 || resolvedEnemySlots.Count == 0)
            {
                ResolveAutoSlots(out resolvedPlayerSlots, out resolvedEnemySlots);
            }

            var snapshotMap = healthSnapshots.ToDictionary(snapshot => snapshot.CombatantId);
            UpdateHealthGroup(resolvedPlayerSlots, playerParticipants, snapshotMap);
            UpdateHealthGroup(resolvedEnemySlots, enemyParticipants, snapshotMap);
        }

        private static void BindGroup(IReadOnlyList<CharacterSlotView> slots, IReadOnlyList<BattleParticipantDefinition> participants, string label)
        {
            if (slots.Count == 0)
            {
                Debug.LogWarning("No " + label + " CharacterSlot objects found. Assign them in BattleConsoleRunner.");
                return;
            }

            var count = Mathf.Min(slots.Count, participants.Count);
            for (var i = 0; i < count; i++)
            {
                slots[i].Bind(participants[i]);
            }

            if (slots.Count != participants.Count)
            {
                Debug.LogWarning(label + " character slot count (" + slots.Count + ") does not match lineup count (" + participants.Count + "). Updated " + count + " slots.");
            }
        }

        private static List<CharacterSlotView> GetConfiguredSlots(CharacterSlotView[] configuredSlots)
        {
            return configuredSlots == null
                ? new List<CharacterSlotView>()
                : configuredSlots.Where(slot => slot != null).ToList();
        }

        private static void ResolveAutoSlots(
            out List<CharacterSlotView> playerSlots,
            out List<CharacterSlotView> enemySlots)
        {
            var allSlots = GetAllSlots();
            playerSlots = allSlots.Where(IsPlayerSlot).ToList();
            enemySlots = allSlots.Where(IsEnemySlot).ToList();

            if ((playerSlots.Count > 0 && enemySlots.Count > 0) || allSlots.Count < 6)
            {
                return;
            }

            playerSlots = allSlots.Take(3).ToList();
            enemySlots = allSlots.Skip(3).Take(3).ToList();
        }

        private static List<CharacterSlotView> GetAllSlots()
        {
            return UnityEngine.Object.FindObjectsOfType<CharacterSlotView>(true)
                .OrderBy(slot => slot.name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(slot => GetHierarchyPath(slot.transform), StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static bool IsPlayerSlot(CharacterSlotView slot)
        {
            var path = GetHierarchyPath(slot.transform);
            return ContainsAnyKey(path, new[] { "player", "team_a", "teama", "ally", "left", "\u6211\u65b9", "\u53cb\u65b9", "a\u65b9" });
        }

        private static bool IsEnemySlot(CharacterSlotView slot)
        {
            var path = GetHierarchyPath(slot.transform);
            return ContainsAnyKey(path, new[] { "enemy", "team_b", "teamb", "right", "\u654c\u65b9", "b\u65b9" });
        }

        private static void UpdateHealthGroup(
            IReadOnlyList<CharacterSlotView> slots,
            IReadOnlyList<BattleParticipantDefinition> participants,
            IReadOnlyDictionary<string, CombatantHealthSnapshot> snapshotMap)
        {
            var count = Mathf.Min(slots.Count, participants.Count);
            for (var i = 0; i < count; i++)
            {
                CombatantHealthSnapshot snapshot;
                if (snapshotMap.TryGetValue(participants[i].Id, out snapshot))
                {
                    slots[i].UpdateHealth(snapshot);
                }
            }
        }

        private static bool ContainsAnyKey(string source, IEnumerable<string> keys)
        {
            return keys.Any(key => source.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static string GetHierarchyPath(Transform transform)
        {
            var parts = new Stack<string>();
            var current = transform;

            while (current != null)
            {
                parts.Push(current.name);
                current = current.parent;
            }

            return string.Join("/", parts);
        }
    }
}
