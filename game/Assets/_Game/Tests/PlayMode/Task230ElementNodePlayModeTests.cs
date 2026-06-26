using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-230 PlayMode 测试，验证火/风阵眼在战斗场景中的组合效果。
    public sealed class Task230ElementNodePlayModeTests
    {
        [UnityTest]
        public IEnumerator FireAndWindNodesModifyOpenRuneHitInBattleScene()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
            }

            var runtime = Object.FindAnyObjectByType<OpenRuneRuntime>();
            var fire = GameObject.Find("FireElementNode")?.GetComponent<ElementNode>();
            var wind = GameObject.Find("WindElementNode")?.GetComponent<ElementNode>();
            Assert.That(runtime, Is.Not.Null);
            Assert.That(fire, Is.Not.Null);
            Assert.That(wind, Is.Not.Null);

            runtime.ClearSegments();
            var points = new[]
            {
                // 该水平线穿过火与风阵眼，应该同时激活两个元素。
                new Vector3(-3f, 0.2f, 0f),
                new Vector3(3f, 0.2f, 0f)
            };
            runtime.ApplyStroke(new RuneStroke(points, points, 6f));

            Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(1));
            Assert.That(runtime.ActiveElementNodeCount, Is.EqualTo(2));
            Assert.That(runtime.ActiveElements.HasFlag(RuneElementFlags.Fire), Is.True);
            Assert.That(runtime.ActiveElements.HasFlag(RuneElementFlags.Wind), Is.True);
            Assert.That(runtime.HasFireWindCombo, Is.True);
            Assert.That(fire.IsActive, Is.True);
            Assert.That(wind.IsActive, Is.True);

            var pathObject = new GameObject("Task230Path");
            var poolRoot = new GameObject("Task230PoolRoot");
            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                new Vector3(-5f, 0.2f, 0f),
                new Vector3(5f, 0.2f, 0f)
            });

            var pool = new ObjectPool<EnemyController>(bootstrap.PaperDemonPrefab, poolRoot.transform);
            var enemy = pool.Get();
            enemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);
            enemy.Mover.Tick(0.5f);
            var beforeDistance = enemy.Mover.DistanceTravelled;

            var segment = runtime.GetActiveSegment(0);
            Assert.That(segment.TryApply(enemy, Time.time), Is.True);

            // 命中后同时断言燃烧状态和风击退沿路径回退。
            Assert.That(enemy.Burning.IsBurning, Is.True);
            Assert.That(enemy.Mover.DistanceTravelled, Is.EqualTo(beforeDistance - 0.5f).Within(0.001f));
            Assert.That(enemy.transform.position, Is.EqualTo(path.EvaluatePosition(enemy.Mover.DistanceTravelled)));

            var healthAfterHit = enemy.Damageable.CurrentHealth;
            var deadline = Time.time + 1.2f;
            while (enemy.Damageable.CurrentHealth > healthAfterHit - 2 && Time.time < deadline)
            {
                yield return null;
            }

            Assert.That(enemy.Damageable.CurrentHealth, Is.LessThanOrEqualTo(healthAfterHit - 2));

            Object.Destroy(pathObject);
            Object.Destroy(poolRoot);
            runtime.ClearSegments();
        }
    }
}
