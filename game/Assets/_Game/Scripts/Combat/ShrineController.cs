using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 神龛生命控制器，记录基地血量并向 HUD 或战斗流程广播变化。
    public sealed class ShrineController : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;

        public event Action<int, int> HealthChanged;

        public int MaxHealth => Mathf.Max(1, maxHealth);
        public int CurrentHealth { get; private set; }
        public int DamageEvents { get; private set; }

        public void ApplyConfig(BattleBalanceConfig config)
        {
            // 神龛基础生命属于静态数值，运行时当前血量仍由 CurrentHealth 单独记录。
            if (config == null)
            {
                return;
            }

            maxHealth = Mathf.Max(1, config.shrineMaxHealth);
            ResetHealth();
        }

        public void ResetHealth()
        {
            // 每局开始重置生命和受击计数，确保战斗流程读取到干净状态。
            CurrentHealth = MaxHealth;
            DamageEvents = 0;
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public bool TakeDamage(int amount)
        {
            // 已经失败或非正伤害不会重复触发血量事件。
            if (amount <= 0 || CurrentHealth <= 0)
            {
                return false;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            DamageEvents++;
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
            return true;
        }

        private void Awake()
        {
            ResetHealth();
        }
    }
}
