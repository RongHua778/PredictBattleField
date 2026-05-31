using System;
using System.Collections;
using PredictBattleField.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PredictBattleField.Battle
{
    public sealed class BattleConsoleRunner : MonoBehaviour
    {
        private const int BatchBattleCount = 100;

        [SerializeField] private BattleConfig battleConfig;
        [SerializeField] private int seed = 12345;
        [SerializeField] private bool useRandomSeed;
        [SerializeField] private CharacterSlotView[] playerCharacterSlots;
        [SerializeField] private CharacterSlotView[] enemyCharacterSlots;
        [SerializeField] private bool playBattleOnStart = true;
        [SerializeField] private float actionPlaybackInterval = 0.5f;
        [SerializeField] private TMP_Text battleLogText;
        [SerializeField] private Text legacyBattleLogText;
        [SerializeField] private ScrollRect battleLogScrollRect;
        [SerializeField] private float scrollToBottomDuration = 0.2f;
        private Coroutine scrollToBottomCoroutine;
        private Coroutine battlePlaybackCoroutine;

        public BattleConfig Config => battleConfig;

        private void Start()
        {
            RefreshLineupUI();

            if (playBattleOnStart)
            {
                PlayBattle();
            }
        }

        public void RefreshLineupUI()
        {
            CharacterLineupUIBinder.BindLineup(battleConfig, playerCharacterSlots, enemyCharacterSlots);
        }

        public void PlayBattle()
        {
            if (battlePlaybackCoroutine != null)
            {
                StopCoroutine(battlePlaybackCoroutine);
            }

            battlePlaybackCoroutine = StartCoroutine(PlayBattleSequence());
        }

        [ContextMenu("Run Battle")]
        public void RunBattle()
        {
            if (battleConfig == null)
            {
                Debug.LogError("BattleConsoleRunner requires a BattleConfig.");
                return;
            }

            var simulator = new BattleSimulator();
            var runSeed = ResolveSeed();
            var state = SimulateBattle(simulator, runSeed);

            foreach (var entry in state.Log)
            {
                Debug.Log(FormatLogEntry(entry));
            }
        }

        [ContextMenu("Run 100 Battles Summary")]
        public void Run100BattlesSummary()
        {
            if (battleConfig == null)
            {
                Debug.LogError("BattleConsoleRunner requires a BattleConfig.");
                return;
            }

            var simulator = new BattleSimulator();
            var playerWins = 0;
            var enemyWins = 0;
            var draws = 0;
            var batchSeed = ResolveSeed();

            for (var i = 0; i < BatchBattleCount; i++)
            {
                var state = simulator.CreateBattle(battleConfig, batchSeed + i);
                simulator.RunToEnd(state);

                switch (state.Result)
                {
                    case BattleResultType.PlayerVictory:
                        playerWins++;
                        break;
                    case BattleResultType.EnemyVictory:
                        enemyWins++;
                        break;
                    case BattleResultType.Draw:
                        draws++;
                        break;
                }
            }

            Debug.Log(
                "=== 100 Battles Summary ===\n" +
                "Batch seed: " + batchSeed + "\n" +
                "Player wins: " + playerWins + " (" + FormatPercent(playerWins, BatchBattleCount) + ")\n" +
                "Enemy wins: " + enemyWins + " (" + FormatPercent(enemyWins, BatchBattleCount) + ")\n" +
                "Draws: " + draws + " (" + FormatPercent(draws, BatchBattleCount) + ")");
        }

        private static string FormatLogEntry(BattleLogEntry entry)
        {
            return "[Round " + entry.Round + "] " + entry.Message;
        }

        private static string FormatPercent(int count, int total)
        {
            return (count * 100f / total).ToString("0.##") + "%";
        }

        private IEnumerator PlayBattleSequence()
        {
            if (battleConfig == null)
            {
                Debug.LogError("BattleConsoleRunner requires a BattleConfig.");
                battlePlaybackCoroutine = null;
                yield break;
            }

            RefreshLineupUI();

            var simulator = new BattleSimulator();
            var runSeed = ResolveSeed();
            var state = SimulateBattle(simulator, runSeed);

            ClearBattleLogText();

            foreach (var entry in state.Log)
            {
                CharacterLineupUIBinder.UpdateHealth(battleConfig, playerCharacterSlots, enemyCharacterSlots, entry.HealthSnapshots);
                AppendBattleLogLine(FormatLogEntry(entry));

                if (ShouldPauseAfter(entry))
                {
                    yield return new WaitForSeconds(Mathf.Max(0f, actionPlaybackInterval));
                }
            }

            battlePlaybackCoroutine = null;
        }

        private BattleState SimulateBattle(BattleSimulator simulator, int runSeed)
        {
            var state = simulator.CreateBattle(battleConfig, runSeed);
            simulator.RunToEnd(state);
            state.AddLog(
                "Battle result: " + state.Result +
                " at round " + state.Round +
                ". Player alive: " + state.GetAliveCount(TeamId.Player) +
                ", Enemy alive: " + state.GetAliveCount(TeamId.Enemy) +
                ", Player total HP: " + state.GetAliveHealthTotal(TeamId.Player) +
                ", Enemy total HP: " + state.GetAliveHealthTotal(TeamId.Enemy) + ".");
            return state;
        }

        private void AppendBattleLogLine(string line)
        {
            if (battleLogText == null && legacyBattleLogText == null)
            {
                FindBattleLogText();
            }

            if (battleLogText != null)
            {
                battleLogText.text = AppendLine(battleLogText.text, line);
                ScheduleScrollBattleLogToBottom();
                return;
            }

            if (legacyBattleLogText != null)
            {
                legacyBattleLogText.text = AppendLine(legacyBattleLogText.text, line);
                ScheduleScrollBattleLogToBottom();
            }
        }

        private void FindBattleLogText()
        {
            var tmpTexts = FindObjectsOfType<TMP_Text>(true);
            foreach (var text in tmpTexts)
            {
                if (text.name.IndexOf("InfoText", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.name.IndexOf("BattleLog", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.name.IndexOf("Log", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    battleLogText = text;
                    return;
                }
            }

            var legacyTexts = FindObjectsOfType<Text>(true);
            foreach (var text in legacyTexts)
            {
                if (text.name.IndexOf("InfoText", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.name.IndexOf("BattleLog", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.name.IndexOf("Log", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    legacyBattleLogText = text;
                    return;
                }
            }
        }

        private static bool ShouldPauseAfter(BattleLogEntry entry)
        {
            return entry.Phase == BattlePhase.Acting ||
                entry.Phase == BattlePhase.Finished;
        }

        private static string AppendLine(string existingText, string line)
        {
            if (string.IsNullOrEmpty(existingText))
            {
                return line;
            }

            return existingText + Environment.NewLine + line;
        }

        private void ClearBattleLogText()
        {
            if (battleLogText == null && legacyBattleLogText == null)
            {
                FindBattleLogText();
            }

            if (battleLogText != null)
            {
                battleLogText.text = string.Empty;
            }

            if (legacyBattleLogText != null)
            {
                legacyBattleLogText.text = string.Empty;
            }

            ScheduleScrollBattleLogToBottom();
        }

        private void ScheduleScrollBattleLogToBottom()
        {
            if (!isActiveAndEnabled)
            {
                ScrollBattleLogToBottomNow();
                return;
            }

            if (scrollToBottomCoroutine != null)
            {
                StopCoroutine(scrollToBottomCoroutine);
            }

            scrollToBottomCoroutine = StartCoroutine(ScrollBattleLogToBottomAfterLayout());
        }

        private IEnumerator ScrollBattleLogToBottomAfterLayout()
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            yield return SmoothScrollBattleLogToBottom();
            scrollToBottomCoroutine = null;
        }

        private void ScrollBattleLogToBottomNow()
        {
            if (battleLogScrollRect == null)
            {
                battleLogScrollRect = FindBattleLogScrollRect();
            }

            if (battleLogScrollRect == null)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(battleLogScrollRect.content);
            Canvas.ForceUpdateCanvases();
            battleLogScrollRect.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
        }

        private IEnumerator SmoothScrollBattleLogToBottom()
        {
            if (battleLogScrollRect == null)
            {
                battleLogScrollRect = FindBattleLogScrollRect();
            }

            if (battleLogScrollRect == null)
            {
                yield break;
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(battleLogScrollRect.content);
            Canvas.ForceUpdateCanvases();

            var startPosition = battleLogScrollRect.verticalNormalizedPosition;
            var duration = Mathf.Max(0f, scrollToBottomDuration);

            if (duration <= 0f)
            {
                battleLogScrollRect.verticalNormalizedPosition = 0f;
                yield break;
            }

            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                t = t * t * (3f - 2f * t);
                battleLogScrollRect.verticalNormalizedPosition = Mathf.Lerp(startPosition, 0f, t);
                yield return null;
            }

            battleLogScrollRect.verticalNormalizedPosition = 0f;
        }

        private ScrollRect FindBattleLogScrollRect()
        {
            if (battleLogText != null)
            {
                return battleLogText.GetComponentInParent<ScrollRect>();
            }

            if (legacyBattleLogText != null)
            {
                return legacyBattleLogText.GetComponentInParent<ScrollRect>();
            }

            return null;
        }

        private int ResolveSeed()
        {
            if (!useRandomSeed)
            {
                return seed;
            }

            seed = unchecked((int)DateTime.UtcNow.Ticks);
            return seed;
        }
    }
}
