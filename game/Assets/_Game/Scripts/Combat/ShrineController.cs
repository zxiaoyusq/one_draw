using System;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class ShrineController : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;

        public event Action<int, int> HealthChanged;

        public int MaxHealth => Mathf.Max(1, maxHealth);
        public int CurrentHealth { get; private set; }
        public int DamageEvents { get; private set; }

        public void ResetHealth()
        {
            CurrentHealth = MaxHealth;
            DamageEvents = 0;
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public bool TakeDamage(int amount)
        {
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
