using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(EnemyMover))]
    [RequireComponent(typeof(Damageable))]
    [RequireComponent(typeof(DemonMarkController))]
    // 敌人总控，串联移动、生命、印记、燃烧反馈和对象池生命周期。
    public sealed class EnemyController : MonoBehaviour
    {
        private readonly Dictionary<int, float> segmentHitTimes = new Dictionary<int, float>();

        private EnemyMover mover;
        private Damageable damageable;
        private DemonMarkController marks;
        private DemonHitFeedback feedback;
        private BurningStatus burning;
        private EnemyConfig config;
        private ShrineController targetShrine;
        private ObjectPool<EnemyController> ownerPool;
        private bool reachedShrine;
        private bool subscribedToDamageable;
        private float lastWindKnockbackTime = float.NegativeInfinity;

        public event Action<EnemyController> ReachedShrine;
        public event Action<EnemyController> Died;

        public EnemyConfig Config => config;
        public bool HasReachedShrine => reachedShrine;
        public Damageable Damageable => damageable;
        public DemonMarkController Marks => marks;
        public EnemyMover Mover => mover;
        public BurningStatus Burning => burning;
        public bool CanBeImmobilizedBySeal => config == null || config.CanBeImmobilizedBySeal;

        public void Spawn(EnemyConfig enemyConfig, WaypointPath path, ShrineController shrine, ObjectPool<EnemyController> pool)
        {
            // 从对象池取出时完整重置运行时状态，避免上一轮敌人的效果残留。
            EnsureComponents();
            config = enemyConfig != null ? enemyConfig : throw new ArgumentNullException(nameof(enemyConfig));
            targetShrine = shrine != null ? shrine : throw new ArgumentNullException(nameof(shrine));
            ownerPool = pool;
            reachedShrine = false;
            lastWindKnockbackTime = float.NegativeInfinity;
            segmentHitTimes.Clear();
            damageable.ResetHealth(config.MaxHealth);
            marks.ClearMarks();
            burning.Clear();

            mover.Begin(path, config.MoveSpeed);
            ApplyConfigVisuals();
        }

        public void Despawn()
        {
            // 回收前断开目标、事件和命中记录，保证池内对象不再引用旧战斗上下文。
            if (mover != null)
            {
                mover.Stop();
            }

            var pool = ownerPool;
            config = null;
            targetShrine = null;
            ownerPool = null;
            ReachedShrine = null;
            Died = null;
            segmentHitTimes.Clear();

            if (pool != null)
            {
                pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public bool TryRecordRuneSegmentHit(int segmentId, float now, float cooldownSeconds)
        {
            // 每个符线段独立记录命中时间，限制同一敌人短时间重复触发。
            EnsureComponents();
            if (reachedShrine || damageable == null || !damageable.IsAlive)
            {
                return false;
            }

            if (segmentHitTimes.TryGetValue(segmentId, out var lastHitTime) && now - lastHitTime < cooldownSeconds)
            {
                return false;
            }

            segmentHitTimes[segmentId] = now;
            return true;
        }

        public int CalculateOpenRuneDamage(int baseDamage)
        {
            var multiplier = config == null ? 1f : config.OpenRuneDamageMultiplier;
            return Mathf.Max(0, Mathf.RoundToInt(Mathf.Max(0, baseDamage) * multiplier));
        }

        public bool TakeOpenRuneDamage(int baseDamage)
        {
            EnsureComponents();
            return damageable != null && damageable.TakeDamage(CalculateOpenRuneDamage(baseDamage));
        }

        public bool ApplySlow(float speedMultiplier, float seconds)
        {
            EnsureComponents();
            return mover != null && mover.ApplySlow(speedMultiplier, seconds);
        }

        public bool ApplyImmobilize(float seconds)
        {
            EnsureComponents();
            return mover != null && mover.ApplyImmobilize(seconds);
        }

        public void ApplyBurn(float damagePerSecond, float seconds)
        {
            EnsureComponents();
            burning.ApplyBurn(damagePerSecond, seconds);
        }

        public bool TryApplyWindKnockback(float distance, float now, float cooldownSeconds)
        {
            // 风击退使用敌人级冷却，防止多个线段连续击退导致路径抖动。
            EnsureComponents();
            if (now - lastWindKnockbackTime < cooldownSeconds)
            {
                return false;
            }

            if (!mover.KnockbackAlongPath(distance))
            {
                return false;
            }

            lastWindKnockbackTime = now;
            return true;
        }

        public void PlayHitFeedback()
        {
            EnsureComponents();
            if (feedback != null)
            {
                feedback.Play();
            }
        }

        private void Awake()
        {
            EnsureComponents();
            mover.ReachedEnd += HandleReachedEnd;
        }

        private void OnDestroy()
        {
            if (mover != null)
            {
                mover.ReachedEnd -= HandleReachedEnd;
            }

            if (damageable != null && subscribedToDamageable)
            {
                damageable.Died -= HandleDied;
                subscribedToDamageable = false;
            }
        }

        private void HandleReachedEnd(EnemyMover reachedMover)
        {
            // 抵达神龛只结算一次，避免移动事件重复触发扣血。
            if (reachedShrine)
            {
                return;
            }

            reachedShrine = true;
            targetShrine.TakeDamage(config.ShrineDamage);
            ReachedShrine?.Invoke(this);
            if (config.DespawnOnReachShrine)
            {
                Despawn();
                return;
            }

            reachedShrine = false;
            mover.Stop();
        }

        private void HandleDied(Damageable deadDamageable)
        {
            if (reachedShrine)
            {
                return;
            }

            Died?.Invoke(this);
            Despawn();
        }

        private void EnsureComponents()
        {
            // 测试场景中可能只挂核心组件，这里按需补齐运行时依赖。
            if (mover == null)
            {
                mover = GetComponent<EnemyMover>();
            }

            if (damageable == null)
            {
                damageable = GetComponent<Damageable>();
                if (damageable == null)
                {
                    damageable = gameObject.AddComponent<Damageable>();
                }
            }

            if (!subscribedToDamageable)
            {
                damageable.Died += HandleDied;
                subscribedToDamageable = true;
            }

            if (marks == null)
            {
                marks = GetComponent<DemonMarkController>();
                if (marks == null)
                {
                    marks = gameObject.AddComponent<DemonMarkController>();
                }
            }

            if (feedback == null)
            {
                feedback = GetComponent<DemonHitFeedback>();
                if (feedback == null)
                {
                    feedback = gameObject.AddComponent<DemonHitFeedback>();
                }
            }

            if (burning == null)
            {
                burning = GetComponent<BurningStatus>();
                if (burning == null)
                {
                    burning = gameObject.AddComponent<BurningStatus>();
                }
            }
        }

        private void ApplyConfigVisuals()
        {
            // 仅刷新敌人本体颜色，保留印记图标的独立显示颜色。
            if (config == null)
            {
                return;
            }

            var renderers = GetComponentsInChildren<SpriteRenderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].name != "MarkIcon")
                {
                    renderers[i].color = config.BodyColor;
                }
            }
        }
    }
}
