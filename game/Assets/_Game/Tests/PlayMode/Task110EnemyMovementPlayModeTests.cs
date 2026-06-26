using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-110 PlayMode 测试，验证真实战斗场景中敌人抵达神龛并回收到对象池。
    public sealed class Task110EnemyMovementPlayModeTests
    {
        [UnityTest]
        public IEnumerator TwentyPaperDemonsReachShrineAndReturnToPool()
        {
            // 暂停系统波次后手动生成敌人，隔离验证路径移动和神龛扣血。
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.Shrine, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonPrefab, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonConfig, Is.Not.Null);
            Assert.That(bootstrap.EnemyPaths, Is.Not.Null);
            Assert.That(bootstrap.EnemyPaths.Length, Is.GreaterThanOrEqualTo(2));

            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
                Assert.That(bootstrap.WaveController.ActiveEnemyCount, Is.EqualTo(0));
            }

            bootstrap.Shrine.ResetHealth();
            var poolRoot = new GameObject("Task110PoolRoot");
            var pool = new ObjectPool<EnemyController>(bootstrap.PaperDemonPrefab, poolRoot.transform);

            const int spawnCount = 20;
            for (var i = 0; i < spawnCount; i++)
            {
                // 轮流使用场景路径，确保双路入口都经过真实路径组件。
                var path = bootstrap.EnemyPaths[i % bootstrap.EnemyPaths.Length];
                var enemy = pool.Get();
                enemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);
            }

            var deadline = Time.time + 8f;
            while (pool.InactiveCount < spawnCount && Time.time < deadline)
            {
                yield return null;
            }

            Assert.That(pool.InactiveCount, Is.EqualTo(spawnCount));
            Assert.That(pool.ActiveCount, Is.EqualTo(0));
            Assert.That(bootstrap.Shrine.DamageEvents, Is.EqualTo(spawnCount));

            var expectedHealth = bootstrap.Shrine.MaxHealth - spawnCount * bootstrap.PaperDemonConfig.ShrineDamage;
            Assert.That(bootstrap.Shrine.CurrentHealth, Is.EqualTo(Mathf.Max(0, expectedHealth)));

            Object.Destroy(poolRoot);
        }
    }
}
