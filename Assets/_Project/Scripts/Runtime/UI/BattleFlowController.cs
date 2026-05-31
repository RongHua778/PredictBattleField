using System;
using System.Collections.Generic;
using PredictBattleField.Battle;
using UnityEngine;
using UnityEngine.UI;

namespace PredictBattleField.UI
{
    public sealed class BattleFlowController : MonoBehaviour
    {
        [SerializeField] private BattleConsoleRunner battleRunner;
        [SerializeField] private BattleConfig battleConfig;
        [SerializeField] private GameObject infoArea;
        [SerializeField] private GameObject funcArea;
        [SerializeField] private Button simButton;
        [SerializeField] private Button randomButton;

        private readonly System.Random random = new System.Random();

        private void Awake()
        {
            ResolveReferences();
            BindButtons();
            ShowFuncArea();
        }

        private void OnDestroy()
        {
            if (simButton != null)
            {
                simButton.onClick.RemoveListener(StartSimulation);
            }

            if (randomButton != null)
            {
                randomButton.onClick.RemoveListener(RandomizeLineup);
            }
        }

        public void StartSimulation()
        {
            ShowInfoArea();

            if (battleRunner == null)
            {
                Debug.LogError("BattleFlowController requires a BattleConsoleRunner.");
                return;
            }

            battleRunner.PlayBattle();
        }

        public void RandomizeLineup()
        {
            ResolveReferences();

            if (battleConfig == null)
            {
                Debug.LogError("BattleFlowController requires a BattleConfig.");
                return;
            }

            battleConfig.ConfigureForTests(
                battleConfig.MaxRounds,
                battleConfig.RandomSeed,
                CreateRandomLineup(TeamId.Player),
                CreateRandomLineup(TeamId.Enemy));

            if (battleRunner != null)
            {
                battleRunner.RefreshLineupUI();
            }
        }

        private void ResolveReferences()
        {
            if (battleRunner == null)
            {
                battleRunner = FindObjectOfType<BattleConsoleRunner>(true);
            }

            if (battleConfig == null && battleRunner != null)
            {
                battleConfig = battleRunner.Config;
            }

            if (infoArea == null)
            {
                infoArea = FindGameObjectByName("InfoArea");
            }

            if (funcArea == null)
            {
                funcArea = FindGameObjectByName("FuncArea");
            }

            if (simButton == null)
            {
                simButton = FindButtonByName("SimBtn");
            }

            if (randomButton == null)
            {
                randomButton = FindButtonByName("RandomBtn");
            }
        }

        private void BindButtons()
        {
            if (simButton != null)
            {
                simButton.onClick.RemoveListener(StartSimulation);
                simButton.onClick.AddListener(StartSimulation);
            }

            if (randomButton != null)
            {
                randomButton.onClick.RemoveListener(RandomizeLineup);
                randomButton.onClick.AddListener(RandomizeLineup);
            }
        }

        private void ShowFuncArea()
        {
            SetAreaActive(infoArea, false);
            SetAreaActive(funcArea, true);
        }

        private void ShowInfoArea()
        {
            SetAreaActive(funcArea, false);
            SetAreaActive(infoArea, true);
        }

        private static void SetAreaActive(GameObject area, bool active)
        {
            if (area != null)
            {
                area.SetActive(active);
            }
        }

        private IEnumerable<BattleParticipantDefinition> CreateRandomLineup(TeamId team)
        {
            yield return CreateRandomParticipant(team, BattleRow.Back);
            yield return CreateRandomParticipant(team, BattleRow.Middle);
            yield return CreateRandomParticipant(team, BattleRow.Front);
        }

        private BattleParticipantDefinition CreateRandomParticipant(TeamId team, BattleRow row)
        {
            var side = team == TeamId.Player ? "A" : "B";
            return new BattleParticipantDefinition(
                CreateId(team, row),
                side + " " + row,
                team,
                row,
                random.Next(30, 51),
                random.Next(10, 31),
                random.Next(5, 16),
                random.Next(100, 151));
        }

        private static string CreateId(TeamId team, BattleRow row)
        {
            var teamName = team == TeamId.Player ? "player" : "enemy";
            return teamName + "-" + row.ToString().ToLowerInvariant();
        }

        private static GameObject FindGameObjectByName(string objectName)
        {
            foreach (var transform in FindObjectsOfType<Transform>(true))
            {
                if (string.Equals(transform.name, objectName, StringComparison.OrdinalIgnoreCase))
                {
                    return transform.gameObject;
                }
            }

            return null;
        }

        private static Button FindButtonByName(string buttonName)
        {
            foreach (var button in FindObjectsOfType<Button>(true))
            {
                if (string.Equals(button.name, buttonName, StringComparison.OrdinalIgnoreCase))
                {
                    return button;
                }
            }

            return null;
        }
    }
}
