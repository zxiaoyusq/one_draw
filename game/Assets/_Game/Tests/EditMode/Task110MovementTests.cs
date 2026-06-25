using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace OneStrokeDemon.Tests
{
    public sealed class Task110MovementTests
    {
        [Test]
        public void WaypointPathEvaluatesClampedPositions()
        {
            var pathObject = new GameObject("Path");
            try
            {
                var path = pathObject.AddComponent<WaypointPath>();
                path.SetLocalPoints(new[]
                {
                    Vector3.zero,
                    new Vector3(3f, 0f, 0f),
                    new Vector3(3f, 4f, 0f)
                });

                Assert.That(path.TotalLength, Is.EqualTo(7f).Within(0.001f));
                Assert.That(path.EvaluatePosition(-1f), Is.EqualTo(Vector3.zero));
                Assert.That(path.EvaluatePosition(5f), Is.EqualTo(new Vector3(3f, 2f, 0f)).Using(Vector3ComparerWithEqualsOperator.Instance));
                Assert.That(path.EvaluatePosition(9f), Is.EqualTo(new Vector3(3f, 4f, 0f)).Using(Vector3ComparerWithEqualsOperator.Instance));
            }
            finally
            {
                Object.DestroyImmediate(pathObject);
            }
        }

        [Test]
        public void EnemyMoverReachesPathEndOnce()
        {
            var pathObject = new GameObject("Path");
            var enemyObject = new GameObject("Enemy");
            try
            {
                var path = pathObject.AddComponent<WaypointPath>();
                path.SetLocalPoints(new[]
                {
                    Vector3.zero,
                    new Vector3(2f, 0f, 0f)
                });

                var mover = enemyObject.AddComponent<EnemyMover>();
                var reachCount = 0;
                mover.ReachedEnd += _ => reachCount++;

                mover.Begin(path, 1f);
                mover.Tick(3f);
                mover.Tick(3f);

                Assert.That(reachCount, Is.EqualTo(1));
                Assert.That(mover.IsMoving, Is.False);
                Assert.That(enemyObject.transform.position, Is.EqualTo(new Vector3(2f, 0f, 0f)).Using(Vector3ComparerWithEqualsOperator.Instance));
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
                Object.DestroyImmediate(pathObject);
            }
        }

        [Test]
        public void ShrineDamageClampsAndCountsEvents()
        {
            var shrineObject = new GameObject("Shrine");
            try
            {
                var shrine = shrineObject.AddComponent<ShrineController>();
                shrine.ResetHealth();

                Assert.That(shrine.TakeDamage(30), Is.True);
                Assert.That(shrine.CurrentHealth, Is.EqualTo(70));

                Assert.That(shrine.TakeDamage(1000), Is.True);
                Assert.That(shrine.CurrentHealth, Is.EqualTo(0));
                Assert.That(shrine.TakeDamage(1), Is.False);
                Assert.That(shrine.DamageEvents, Is.EqualTo(2));
            }
            finally
            {
                Object.DestroyImmediate(shrineObject);
            }
        }

        [Test]
        public void ObjectPoolReusesReleasedEnemy()
        {
            var prefabObject = new GameObject("PaperDemonPrefab");
            var poolRoot = new GameObject("PoolRoot");
            try
            {
                prefabObject.AddComponent<EnemyMover>();
                var prefab = prefabObject.AddComponent<EnemyController>();
                var pool = new ObjectPool<EnemyController>(prefab, poolRoot.transform);

                var first = pool.Get();
                pool.Release(first);
                pool.Release(first);
                var second = pool.Get();

                Assert.That(second, Is.SameAs(first));
                Assert.That(pool.CreatedCount, Is.EqualTo(1));
                Assert.That(pool.InactiveCount, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(poolRoot);
                Object.DestroyImmediate(prefabObject);
            }
        }
    }
}
