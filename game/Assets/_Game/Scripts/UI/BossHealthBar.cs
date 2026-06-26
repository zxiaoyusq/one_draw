using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    // Boss 血条面板，显示墨年血量和当前阶段提示。
    public sealed class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text phaseLabel;

        private InkNianBoss boss;

        public bool IsVisible => panelRoot != null ? panelRoot.activeSelf : gameObject.activeSelf;
        public string CurrentLabelText => phaseLabel == null ? string.Empty : phaseLabel.text;

        public void Bind(InkNianBoss targetBoss)
        {
            // 绑定 Boss 后立即刷新一次，避免等到下一帧才显示血量。
            boss = targetBoss;
            Show();
            Refresh();
        }

        public void Configure(GameObject root, Slider slider, TMP_Text label)
        {
            panelRoot = root;
            healthSlider = slider;
            phaseLabel = label;
            Refresh();
        }

        public void Show()
        {
            SetVisible(true);
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            // Boss 或生命组件尚未就绪时保持当前 UI，不强行清空。
            if (boss == null || boss.Enemy == null || boss.Enemy.Damageable == null)
            {
                return;
            }

            var damageable = boss.Enemy.Damageable;
            if (healthSlider != null)
            {
                healthSlider.minValue = 0f;
                healthSlider.maxValue = Mathf.Max(1, damageable.MaxHealth);
                healthSlider.value = damageable.CurrentHealth;
            }

            if (phaseLabel != null)
            {
                phaseLabel.text = $"Ink Nian {GetPhaseName(boss.CurrentPhase)} {damageable.CurrentHealth}/{damageable.MaxHealth}";
                phaseLabel.textWrappingMode = TextWrappingModes.NoWrap;
                phaseLabel.fontSize = boss.CurrentPhase == BossPhase.PhaseThreeRing ? 36f : 28f;
                phaseLabel.color = new Color(1f, 0.92f, 0.62f, 1f);
            }
        }

        private void SetVisible(bool visible)
        {
            var root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(visible);
        }

        private static string GetPhaseName(BossPhase phase)
        {
            switch (phase)
            {
                case BossPhase.PhaseOneCharge:
                    return "P1";
                case BossPhase.PhaseTwoDevour:
                    return "P2";
                case BossPhase.PhaseThreeRing:
                    return "P3 Close Seal";
                case BossPhase.Defeated:
                    return "Defeated";
                default:
                    return "--";
            }
        }
    }
}
