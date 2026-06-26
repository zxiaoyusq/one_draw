using TMPro;
using UnityEngine;

namespace OneStrokeDemon
{
    // 战斗 HUD，集中展示神龛血量、波次、敌人数量、朱砂和符势。
    public sealed class BattleHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text shrineHealthLabel;
        [SerializeField] private TMP_Text waveLabel;
        [SerializeField] private TMP_Text enemyCountLabel;
        [SerializeField] private TMP_Text cinnabarLabel;
        [SerializeField] private TMP_Text forceLabel;

        private ShrineController shrine;

        public void Bind(ShrineController shrineController)
        {
            // 绑定前先解绑旧神龛，避免重复订阅血量事件。
            Unbind();
            shrine = shrineController;
            if (shrine != null)
            {
                shrine.HealthChanged += HandleShrineHealthChanged;
                SetShrineHealth(shrine.CurrentHealth, shrine.MaxHealth);
            }
        }

        public void Unbind()
        {
            if (shrine != null)
            {
                shrine.HealthChanged -= HandleShrineHealthChanged;
                shrine = null;
            }
        }

        public void SetWave(int currentWave, int totalWaves, string waveName)
        {
            // 波次未开始时使用占位显示，避免 UI 暴露无效索引。
            if (waveLabel == null)
            {
                return;
            }

            if (currentWave <= 0)
            {
                waveLabel.text = "Wave --";
                return;
            }

            waveLabel.text = string.IsNullOrEmpty(waveName)
                ? $"Wave {currentWave}/{totalWaves}"
                : $"Wave {currentWave}/{totalWaves} {waveName}";
        }

        public void SetEnemyCount(int activeEnemies, int spawnedEnemies, int totalEnemies)
        {
            if (enemyCountLabel != null)
            {
                enemyCountLabel.text = $"Enemies {activeEnemies} ({spawnedEnemies}/{totalEnemies})";
            }
        }

        public void SetPlaceholders(float cinnabarLength, int force)
        {
            // MVP 阶段朱砂只显示长度占位，实际消耗规则由后续任务扩展。
            if (cinnabarLabel != null)
            {
                cinnabarLabel.text = $"Cinnabar {cinnabarLength:0.#}";
            }

            SetForce(force, 100);
        }

        public void SetForce(int current, int maximum)
        {
            if (forceLabel != null)
            {
                forceLabel.text = $"Force {Mathf.Max(0, current)}/{Mathf.Max(1, maximum)}";
            }
        }

        private void HandleShrineHealthChanged(int current, int maximum)
        {
            SetShrineHealth(current, maximum);
        }

        private void SetShrineHealth(int current, int maximum)
        {
            if (shrineHealthLabel != null)
            {
                shrineHealthLabel.text = $"Shrine {current}/{maximum}";
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
