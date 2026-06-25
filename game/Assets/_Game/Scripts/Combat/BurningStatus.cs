using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(Damageable))]
    public sealed class BurningStatus : MonoBehaviour
    {
        private Damageable damageable;
        private float damagePerSecond;
        private float remainingSeconds;
        private float damageAccumulator;

        public bool IsBurning => remainingSeconds > 0f;
        public float RemainingSeconds => remainingSeconds;
        public float DamagePerSecond => damagePerSecond;

        public void ApplyBurn(float dps, float seconds)
        {
            if (dps <= 0f || seconds <= 0f)
            {
                return;
            }

            EnsureDamageable();
            if (damageable == null)
            {
                return;
            }

            damagePerSecond = Mathf.Max(damagePerSecond, dps);
            remainingSeconds = seconds;
        }

        public void Clear()
        {
            damagePerSecond = 0f;
            remainingSeconds = 0f;
            damageAccumulator = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (remainingSeconds <= 0f || damagePerSecond <= 0f)
            {
                return;
            }

            EnsureDamageable();
            if (damageable == null)
            {
                Clear();
                return;
            }

            deltaTime = Mathf.Min(Mathf.Max(0f, deltaTime), remainingSeconds);
            remainingSeconds -= deltaTime;
            damageAccumulator += damagePerSecond * deltaTime;

            var wholeDamage = Mathf.FloorToInt(damageAccumulator);
            if (wholeDamage > 0)
            {
                damageAccumulator -= wholeDamage;
                damageable.TakeDamage(wholeDamage);
            }

            if (remainingSeconds <= 0f)
            {
                damagePerSecond = 0f;
                damageAccumulator = 0f;
            }
        }

        private void Awake()
        {
            EnsureDamageable();
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        private void EnsureDamageable()
        {
            if (damageable == null)
            {
                if (!TryGetComponent(out damageable))
                {
                    damageable = gameObject.AddComponent<Damageable>();
                }
            }
        }
    }
}
