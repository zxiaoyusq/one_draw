using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class ShrineAutoAttack : MonoBehaviour
    {
        private readonly List<EnemyController> enemyBuffer = new List<EnemyController>(64);

        [SerializeField] private WaveController waveController;
        [SerializeField] private BossPhaseController bossPhaseController;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private float intervalSeconds = 0.7f;
        [SerializeField] private int damage = 5;

        private float elapsedSeconds;

        public int AttackCount { get; private set; }
        public EnemyController LastTarget { get; private set; }
        public int LastDamage { get; private set; }

        public void Configure(WaveController waves, Transform origin)
        {
            waveController = waves;
            attackOrigin = origin;
        }

        public bool TryAttackOnce()
        {
            ResolveReferences();
            if (waveController == null)
            {
                return false;
            }

            enemyBuffer.Clear();
            waveController.CopyActiveEnemies(enemyBuffer);
            bossPhaseController?.CopyActiveBossEnemies(enemyBuffer);
            return TryAttackOnce(enemyBuffer);
        }

        public bool TryAttackOnce(IReadOnlyList<EnemyController> enemies)
        {
            var target = FindNearestMarkedEnemy(enemies);
            if (target == null || target.Damageable == null)
            {
                return false;
            }

            LastTarget = target;
            LastDamage = Mathf.Max(0, damage);
            AttackCount++;
            target.PlayHitFeedback();
            target.Damageable.TakeDamage(LastDamage);
            return true;
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            elapsedSeconds += Time.deltaTime;
            var interval = Mathf.Max(0.05f, intervalSeconds);
            if (elapsedSeconds < interval)
            {
                return;
            }

            elapsedSeconds -= interval;
            TryAttackOnce();
        }

        private void ResolveReferences()
        {
            if (waveController == null)
            {
                waveController = GetComponent<WaveController>();
            }

            if (waveController == null)
            {
                waveController = FindAnyObjectByType<WaveController>();
            }

            if (bossPhaseController == null)
            {
                bossPhaseController = FindAnyObjectByType<BossPhaseController>();
            }
        }

        private EnemyController FindNearestMarkedEnemy(IReadOnlyList<EnemyController> enemies)
        {
            if (enemies == null)
            {
                return null;
            }

            var origin = attackOrigin != null ? attackOrigin.position : transform.position;
            EnemyController nearest = null;
            var nearestDistance = float.PositiveInfinity;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null
                    || !enemy.isActiveAndEnabled
                    || enemy.Damageable == null
                    || !enemy.Damageable.IsAlive
                    || enemy.Marks == null
                    || !enemy.Marks.HasMarks)
                {
                    continue;
                }

                var distance = (enemy.transform.position - origin).sqrMagnitude;
                if (distance >= nearestDistance)
                {
                    continue;
                }

                nearest = enemy;
                nearestDistance = distance;
            }

            return nearest;
        }
    }
}
