using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace OneStrokeDemon.Tests
{
    // TASK-230 元素阵眼测试，覆盖阵眼激活、火风组合、燃烧和风击退。
    public sealed class Task230ElementNodeTests
    {
        [Test]
        public void ElementNodeOnlyActivatesWhenStrokeActuallyPassesThroughRadius()
        {
            var nodeObject = new GameObject("FireNode");
            try
            {
                var node = nodeObject.AddComponent<ElementNode>();
                node.Configure(RuneElementFlags.Fire, 0.5f);

                Assert.That(node.IntersectsStroke(new[]
                {
                    new Vector3(-1f, 0f, 0f),
                    new Vector3(1f, 0f, 0f)
                }), Is.True);

                Assert.That(node.IntersectsStroke(new[]
                {
                    new Vector3(-1f, 0.8f, 0f),
                    new Vector3(1f, 0.8f, 0f)
                }), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(nodeObject);
            }
        }

        [Test]
        public void OpenRuneActivatesAtMostTwoElementNodesAndMarksFireWindCombo()
        {
            // 同一笔最多激活两个阵眼，并通过元素标记识别火+风组合。
            var runtimeObject = new GameObject("Runtime");
            var fireObject = new GameObject("Fire");
            var windObject = new GameObject("Wind");
            var extraObject = new GameObject("Extra");
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                var fire = fireObject.AddComponent<ElementNode>();
                var wind = windObject.AddComponent<ElementNode>();
                var extra = extraObject.AddComponent<ElementNode>();

                fireObject.transform.position = new Vector3(-1f, 0f, 0f);
                windObject.transform.position = new Vector3(0f, 0f, 0f);
                extraObject.transform.position = new Vector3(1f, 0f, 0f);
                fire.Configure(RuneElementFlags.Fire, 0.25f);
                wind.Configure(RuneElementFlags.Wind, 0.25f);
                extra.Configure(RuneElementFlags.Fire, 0.25f);

                runtime.SetElementNodes(new[] { fire, wind, extra });
                var points = new[]
                {
                    new Vector3(-2f, 0f, 0f),
                    new Vector3(2f, 0f, 0f)
                };
                runtime.ApplyStroke(new RuneStroke(points, points, 4f));

                Assert.That(runtime.ActiveElementNodeCount, Is.EqualTo(2));
                Assert.That(runtime.ActiveElements.HasFlag(RuneElementFlags.Fire), Is.True);
                Assert.That(runtime.ActiveElements.HasFlag(RuneElementFlags.Wind), Is.True);
                Assert.That(runtime.HasFireWindCombo, Is.True);
                Assert.That(fire.IsActive, Is.True);
                Assert.That(wind.IsActive, Is.True);
                Assert.That(extra.IsActive, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(extraObject);
                Object.DestroyImmediate(windObject);
                Object.DestroyImmediate(fireObject);
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void BurningRefreshesDurationWithoutStackingDamagePerSecond()
        {
            var enemyObject = new GameObject("BurningEnemy");
            try
            {
                var damageable = enemyObject.AddComponent<Damageable>();
                damageable.ResetHealth(20);
                var burning = enemyObject.AddComponent<BurningStatus>();

                burning.ApplyBurn(3f, 2f);
                burning.Tick(1f);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(17));

                burning.ApplyBurn(3f, 2f);
                burning.Tick(1f);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(14));

                burning.Tick(1f);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(11));
                burning.Tick(1f);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(11));
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
            }
        }

        [Test]
        public void WindKnockbackMovesEnemyBackwardAlongWaypointPathWithCooldown()
        {
            // 风击退沿路径回退，并受敌人侧冷却限制。
            var context = CreateEnemyContext();
            try
            {
                context.Enemy.Mover.Tick(1f);
                Assert.That(context.Enemy.Mover.DistanceTravelled, Is.EqualTo(4f).Within(0.001f));

                Assert.That(context.Enemy.TryApplyWindKnockback(0.5f, 1f, 1f), Is.True);
                Assert.That(context.Enemy.Mover.DistanceTravelled, Is.EqualTo(3.5f).Within(0.001f));
                Assert.That(context.Enemy.transform.position, Is.EqualTo(context.Path.EvaluatePosition(3.5f)).Using(Vector3ComparerWithEqualsOperator.Instance));

                Assert.That(context.Enemy.TryApplyWindKnockback(0.5f, 1.2f, 1f), Is.False);
                Assert.That(context.Enemy.Mover.DistanceTravelled, Is.EqualTo(3.5f).Within(0.001f));

                Assert.That(context.Enemy.TryApplyWindKnockback(0.5f, 2.1f, 1f), Is.True);
                Assert.That(context.Enemy.Mover.DistanceTravelled, Is.EqualTo(3f).Within(0.001f));
            }
            finally
            {
                context.Dispose();
            }
        }

        private static EnemyTestContext CreateEnemyContext()
        {
            // 创建带路径、神龛和敌人组件的最小击退测试环境。
            var pathObject = new GameObject("Path");
            var shrineObject = new GameObject("Shrine");
            var enemyObject = new GameObject("Enemy");

            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                Vector3.zero,
                new Vector3(10f, 0f, 0f)
            });

            enemyObject.AddComponent<CircleCollider2D>();
            enemyObject.AddComponent<EnemyMover>();
            enemyObject.AddComponent<Damageable>();
            enemyObject.AddComponent<DemonMarkController>();
            var enemy = enemyObject.AddComponent<EnemyController>();
            var config = ScriptableObject.CreateInstance<EnemyConfig>();
            var shrine = shrineObject.AddComponent<ShrineController>();

            enemy.Spawn(config, path, shrine, null);
            return new EnemyTestContext(pathObject, shrineObject, enemyObject, config, path, enemy);
        }

        private sealed class EnemyTestContext
        {
            // 封装临时对象清理，确保每个测试结束后场景干净。
            private readonly GameObject pathObject;
            private readonly GameObject shrineObject;
            private readonly GameObject enemyObject;
            private readonly EnemyConfig config;

            public EnemyTestContext(GameObject pathObject, GameObject shrineObject, GameObject enemyObject, EnemyConfig config, WaypointPath path, EnemyController enemy)
            {
                this.pathObject = pathObject;
                this.shrineObject = shrineObject;
                this.enemyObject = enemyObject;
                this.config = config;
                Path = path;
                Enemy = enemy;
            }

            public WaypointPath Path { get; }
            public EnemyController Enemy { get; }

            public void Dispose()
            {
                Object.DestroyImmediate(enemyObject);
                Object.DestroyImmediate(shrineObject);
                Object.DestroyImmediate(pathObject);
                Object.DestroyImmediate(config);
            }
        }
    }
}
