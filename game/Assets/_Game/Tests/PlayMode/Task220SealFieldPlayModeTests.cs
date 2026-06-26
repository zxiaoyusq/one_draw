using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-220 PlayMode 测试，验证真实场景封阵只影响阵内敌人。
    public sealed class Task220SealFieldPlayModeTests
    {
        [UnityTest]
        public IEnumerator SealFieldMarksSlowsAndImmobilizesOnlyInsideEnemies()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonPrefab, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonConfig, Is.Not.Null);

            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
            }

            var runtime = Object.FindAnyObjectByType<OpenRuneRuntime>();
            Assert.That(runtime, Is.Not.Null);
            runtime.ClearSegments();

            var points = new[]
            {
                // 闭合多边形点用于生成封阵，而不是开放符线段。
                new Vector3(-1.2f, -1f, 0f),
                new Vector3(1.2f, -1f, 0f),
                new Vector3(1.4f, 0.2f, 0f),
                new Vector3(0f, 1.2f, 0f),
                new Vector3(-1.4f, 0.2f, 0f),
                new Vector3(-1.1f, -0.9f, 0f)
            };
            runtime.ApplyStroke(new RuneStroke(points, points, 5.8f));

            Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(0));
            Assert.That(runtime.ActiveSealField, Is.Not.Null);
            Assert.That(runtime.LastSealValidation.IsValid, Is.True);

            var pathObject = new GameObject("Task220Path");
            var poolRoot = new GameObject("Task220PoolRoot");
            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                new Vector3(-3f, 0f, 0f),
                new Vector3(3f, 0f, 0f)
            });

            var pool = new ObjectPool<EnemyController>(bootstrap.PaperDemonPrefab, poolRoot.transform);
            var insideEnemy = pool.Get();
            insideEnemy.name = "Task220InsideEnemy";
            insideEnemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);
            // 停止移动后手动摆位，精确验证封阵内外判定。
            insideEnemy.transform.position = Vector3.zero;
            insideEnemy.Mover.Stop();

            var outsideEnemy = pool.Get();
            outsideEnemy.name = "Task220OutsideEnemy";
            outsideEnemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);
            outsideEnemy.transform.position = new Vector3(3f, 3f, 0f);
            outsideEnemy.Mover.Stop();

            var field = runtime.ActiveSealField;
            Assert.That(field.TryTrackEnemy(insideEnemy, Time.time), Is.True);
            Assert.That(field.TryTrackEnemy(outsideEnemy, Time.time), Is.False);

            var deadline = Time.time + 4f;
            while (insideEnemy.Marks.MarkCount < 3 && Time.time < deadline)
            {
                yield return null;
            }

            Assert.That(insideEnemy.Marks.MarkCount, Is.GreaterThanOrEqualTo(3));
            Assert.That(insideEnemy.Mover.IsImmobilized, Is.True);
            Assert.That(insideEnemy.Mover.CurrentSpeedMultiplier, Is.EqualTo(0f));
            Assert.That(outsideEnemy.Marks.MarkCount, Is.EqualTo(0));
            Assert.That(field.TrackedEnemyCount, Is.EqualTo(1));

            Object.Destroy(pathObject);
            Object.Destroy(poolRoot);
            runtime.ClearSegments();
        }
    }
}
