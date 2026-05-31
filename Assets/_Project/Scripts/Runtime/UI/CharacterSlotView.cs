using System;
using System.Collections.Generic;
using System.Linq;
using PredictBattleField.Battle;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PredictBattleField.UI
{
    [DisallowMultipleComponent]
    public sealed class CharacterSlotView : MonoBehaviour
    {
        private static readonly string[] HealthKeys = { "health", "hp", "life", "\u751f\u547d", "\u8840\u91cf" };
        private static readonly string[] AttackKeys = { "attack", "atk", "\u653b\u51fb" };
        private static readonly string[] DefenseKeys = { "defense", "def", "defend", "\u9632\u5fa1" };
        private static readonly string[] SpeedKeys = { "speed", "spd", "\u901f\u5ea6" };
        private static readonly string[] HealthFillKeys = { "healthbarfill", "healthfill", "hpfill", "barfill", "fill", "\u8840\u6761" };

        [Header("Text")]
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text attackText;
        [SerializeField] private TMP_Text defenseText;
        [SerializeField] private TMP_Text speedText;

        [Header("Health Bar")]
        [SerializeField] private Image healthFill;

        private void Awake()
        {
            AutoWireMissingReferences();
        }

        private void OnValidate()
        {
            AutoWireMissingReferences();
        }

        public void Bind(BattleParticipantDefinition participant)
        {
            if (participant == null)
            {
                return;
            }

            SetHealth(participant.Health, participant.Health);
            SetText(attackText, participant.Attack.ToString());
            SetText(defenseText, participant.Defense.ToString());
            SetText(speedText, participant.Speed.ToString());
        }

        public void UpdateHealth(CombatantHealthSnapshot snapshot)
        {
            SetHealth(snapshot.CurrentHealth, snapshot.MaxHealth);
        }

        public void SetHealth(int currentHealth, int maxHealth)
        {
            SetText(healthText, FormatHealth(currentHealth, maxHealth));

            if (healthFill == null)
            {
                return;
            }

            healthFill.fillAmount = maxHealth <= 0
                ? 0f
                : Mathf.Clamp01((float)currentHealth / maxHealth);
        }

        private void AutoWireMissingReferences()
        {
            healthText = healthText != null ? healthText : FindTmpTextTarget(HealthKeys);
            attackText = attackText != null ? attackText : FindTmpTextTarget(AttackKeys);
            defenseText = defenseText != null ? defenseText : FindTmpTextTarget(DefenseKeys);
            speedText = speedText != null ? speedText : FindTmpTextTarget(SpeedKeys);

            healthFill = healthFill != null ? healthFill : FindHealthFillTarget();
        }

        private TMP_Text FindTmpTextTarget(IEnumerable<string> keys)
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>(true))
            {
                if (child == transform || !ContainsAnyKey(child.name, keys))
                {
                    continue;
                }

                var tmpText = child.GetComponent<TMP_Text>();
                if (tmpText != null)
                {
                    return tmpText;
                }
            }

            return null;
        }

        private Image FindHealthFillTarget()
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>(true))
            {
                if (child == transform || !ContainsAnyKey(child.name, HealthFillKeys))
                {
                    continue;
                }

                var image = child.GetComponent<Image>();
                if (image != null)
                {
                    return image;
                }
            }

            return null;
        }

        private static string FormatHealth(int currentHealth, int maxHealth)
        {
            return currentHealth + "/" + maxHealth;
        }

        private static void SetText(TMP_Text tmpText, string value)
        {
            if (tmpText != null)
            {
                tmpText.text = value;
            }
        }

        private static bool ContainsAnyKey(string source, IEnumerable<string> keys)
        {
            return keys.Any(key => source.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
