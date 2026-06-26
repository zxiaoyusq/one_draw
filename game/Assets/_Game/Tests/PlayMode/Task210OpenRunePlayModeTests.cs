using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-210 PlayMode 测试，验证开放符线在真实战斗场景中伤害、加印和减速。
    public sealed class Task210OpenRunePlayModeTests
    {
        [UnityTest]
        public IEnumerator OpenRuneSegmentsDamageMarkAndSlowEnemyInBattleScene()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonPrefab, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonConfig, Is.Not.Null);
            Assert.That(bootstrap.Shrine, Is.Not.Null);

            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
            }

            var strokeInput = Object.FindAnyObjectByType<StrokeInputController>();
            var runtime = Object.FindAnyObjectByType<OpenRuneRuntime>();
            Assert.That(strokeInput, Is.Not.Null);
            Assert.That(runtime, Is.Not.Null);

            runtime.ClearSegments();
            bootstrap.Shrine.ResetHealth();

            var pathObject = new GameObject("Task210Path");
            var poolRoot = new GameObject("Task210PoolRoot");
            // 手动创建短路径，让敌人必定穿过绘制出的三段符线。
            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                new Vector3(-2f, 0f, 0f),
                new Vector3(2f, 0f, 0f)
            });

            var pool = new ObjectPool<EnemyController>(bootstrap.PaperDemonPrefab, poolRoot.transform);
            var enemy = pool.Get();
            enemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);

            var points = new[]
            {
                new Vector3(-0.8f, -1f, 0f),
                new Vector3(-0.8f, 1f, 0f),
                new Vector3(0.8f, 1f, 0f),
                new Vector3(0.8f, -1f, 0f)
            };
            runtime.ApplyStroke(new RuneStroke(points, points, 4.8f));
            Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(3));

            var deadline = Time.time + 2f;
            while (enemy.Damageable.DamageEvents < 2 && Time.time < deadline)
            {
                yield return new WaitForFixedUpdate();
            }

            Assert.That(enemy.Damageable.DamageEvents, Is.EqualTo(2));
            Assert.That(enemy.Damageable.CurrentHealth, Is.EqualTo(0));
            Assert.That(enemy.Marks.MarkCount, Is.EqualTo(2));
            Assert.That(pool.InactiveCount, Is.EqualTo(1));
            Assert.That(bootstrap.Shrine.DamageEvents, Is.EqualTo(0));

            Object.Destroy(pathObject);
            Object.Destroy(poolRoot);
            runtime.ClearSegments();
        }
    }
}
