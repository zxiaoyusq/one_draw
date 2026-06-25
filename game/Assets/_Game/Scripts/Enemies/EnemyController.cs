using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(EnemyMover))]
    [RequireComponent(typeof(Damageable))]
    [RequireComponent(typeof(DemonMarkController))]
    public sealed class EnemyController : MonoBehaviour
    {
        private readonly Dictionary<int, float> segmentHitTimes = new Dictionary<int, float>();

        private EnemyMover mover;
        private Damageable damageable;
        private DemonMarkController marks;
        private DemonHitFeedback feedback;
        private EnemyConfig config;
        private ShrineController targetShrine;
        private ObjectPool<EnemyController> ownerPool;
        private bool reachedShrine;
        private bool subscribedToDamageable;

        public event Action<EnemyController> ReachedShrine;
        public event Action<EnemyController> Died;

        public EnemyConfig Config => config;
        public bool HasReachedShrine => reachedShrine;
        public Damageable Damageable => damageable;
        public DemonMarkController Marks => marks;
        public EnemyMover Mover => mover;

        public void Spawn(EnemyConfig enemyConfig, WaypointPath path, ShrineController shrine, ObjectPool<EnemyController> pool)
        {
            EnsureComponents();
            config = enemyConfig != null ? enemyConfig : throw new ArgumentNullException(nameof(enemyConfig));
            targetShrine = shrine != null ? shrine : throw new ArgumentNullException(nameof(shrine));
            ownerPool = pool;
            reachedShrine = false;
            segmentHitTimes.Clear();
            damageable.ResetHealth(config.MaxHealth);
            marks.ClearMarks();

            mover.Begin(path, config.MoveSpeed);
        }

        public void Despawn()
        {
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
            if (reachedShrine)
            {
                return;
            }

            reachedShrine = true;
            targetShrine.TakeDamage(config.ShrineDamage);
            ReachedShrine?.Invoke(this);
            Despawn();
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
        }
    }
}
