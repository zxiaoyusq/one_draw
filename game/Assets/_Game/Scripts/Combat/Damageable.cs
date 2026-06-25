using System;
using UnityEngine;

namespace OneStrokeDemon
{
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
