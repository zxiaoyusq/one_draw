using UnityEngine;

namespace OneStrokeDemon
{
    // 火阵眼燃烧状态：刷新持续时间，不叠加每秒伤害，符合 MVP 阵眼规则。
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
            // 重复燃烧取更高 DPS 并刷新时长，避免同一敌人被火线无限堆叠伤害。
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
            // 用累积小数伤害转整数扣血，保证低 DPS 在不同帧率下总伤害稳定。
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
