using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 通用生命组件，为普通敌人、Boss 和测试对象提供统一受伤/死亡事件。
    public sealed class Damageable : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 20;

        public event Action<Damageable, int> Damaged;
        public event Action<Damageable> Died;

        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        public int DamageEvents { get; private set; }
        public bool IsAlive => CurrentHealth > 0;

        public void ResetHealth(int health)
        {
            MaxHealth = Mathf.Max(1, health);
            CurrentHealth = MaxHealth;
            DamageEvents = 0;
        }

        public bool TakeDamage(int amount)
        {
            // 伤害事件只在实际扣血时派发，死亡事件只在生命首次归零时派发。
            if (amount <= 0 || CurrentHealth <= 0)
            {
                return false;
            }

            var applied = Mathf.Min(CurrentHealth, amount);
            CurrentHealth -= applied;
            DamageEvents++;
            Damaged?.Invoke(this, applied);

            if (CurrentHealth == 0)
            {
                Died?.Invoke(this);
            }

            return true;
        }

        private void Awake()
        {
            if (CurrentHealth <= 0)
            {
                ResetHealth(maxHealth);
            }
        }
    }
}
