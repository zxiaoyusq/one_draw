using System;
using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(EnemyMover))]
    public sealed class EnemyController : MonoBehaviour
    {
        private EnemyMover mover;
        private EnemyConfig config;
        private ShrineController targetShrine;
        private ObjectPool<EnemyController> ownerPool;
        private bool reachedShrine;

        public event Action<EnemyController> ReachedShrine;

        public EnemyConfig Config => config;
        public bool HasReachedShrine => reachedShrine;

        public void Spawn(EnemyConfig enemyConfig, WaypointPath path, ShrineController shrine, ObjectPool<EnemyController> pool)
        {
            config = enemyConfig != null ? enemyConfig : throw new ArgumentNullException(nameof(enemyConfig));
            targetShrine = shrine != null ? shrine : throw new ArgumentNullException(nameof(shrine));
            ownerPool = pool;
            reachedShrine = false;

            if (mover == null)
            {
                mover = GetComponent<EnemyMover>();
            }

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

            if (pool != null)
            {
                pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void Awake()
        {
            mover = GetComponent<EnemyMover>();
            mover.ReachedEnd += HandleReachedEnd;
        }

        private void OnDestroy()
        {
            if (mover != null)
            {
                mover.ReachedEnd -= HandleReachedEnd;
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
    }
}
