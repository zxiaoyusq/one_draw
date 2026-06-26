using NUnit.Framework;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-210 开放符线测试，覆盖生命、印记、减速、符线冷却和线段池。
    public sealed class Task210OpenRuneTests
    {
        [Test]
        public void DamageableClampsDamageAndRaisesDeathOnce()
        {
            var enemyObject = new GameObject("DamageableEnemy");
            try
            {
                var damageable = enemyObject.AddComponent<Damageable>();
                damageable.ResetHealth(15);

                var deathCount = 0;
                damageable.Died += _ => deathCount++;

                Assert.That(damageable.TakeDamage(10), Is.True);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(5));
                Assert.That(damageable.TakeDamage(10), Is.True);
                Assert.That(damageable.CurrentHealth, Is.EqualTo(0));
                Assert.That(damageable.TakeDamage(1), Is.False);
                Assert.That(damageable.DamageEvents, Is.EqualTo(2));
                Assert.That(deathCount, Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
            }
        }

        [Test]
        public void DemonMarksCapAtFiveAndCanClear()
        {
            var enemyObject = new GameObject("MarkedEnemy");
            try
            {
                var marks = enemyObject.AddComponent<DemonMarkController>();
                for (var i = 0; i < 8; i++)
                {
                    marks.AddMark();
                }

                Assert.That(marks.MarkCount, Is.EqualTo(5));
                Assert.That(marks.HasMarks, Is.True);

                Assert.That(marks.ClearMarks(), Is.True);
                Assert.That(marks.MarkCount, Is.EqualTo(0));
                Assert.That(marks.HasMarks, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
            }
        }

        [Test]
        public void EnemyMoverAppliesTemporarySlow()
        {
            var pathObject = new GameObject("Path");
            var enemyObject = new GameObject("Enemy");
            try
            {
                var path = pathObject.AddComponent<WaypointPath>();
                path.SetLocalPoints(new[]
                {
                    Vector3.zero,
                    new Vector3(20f, 0f, 0f)
                });

                var mover = enemyObject.AddComponent<EnemyMover>();
                mover.Begin(path, 10f);

                Assert.That(mover.ApplySlow(0.8f, 0.8f), Is.True);
                mover.Tick(0.5f);
                Assert.That(mover.DistanceTravelled, Is.EqualTo(4f).Within(0.001f));
                Assert.That(mover.CurrentSpeedMultiplier, Is.EqualTo(0.8f).Within(0.001f));

                mover.Tick(0.3f);
                Assert.That(mover.DistanceTravelled, Is.EqualTo(6.4f).Within(0.001f));
                Assert.That(mover.CurrentSpeedMultiplier, Is.EqualTo(1f).Within(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
                Object.DestroyImmediate(pathObject);
            }
        }

        [Test]
        public void RuneSegmentCooldownBlocksSameSegmentButNotDifferentSegments()
        {
            // 同一线段命中受冷却限制，不同线段应能独立生效。
            var context = CreateEnemyContext();
            try
            {
                var firstSegment = CreateSegment(7);
                var secondSegment = CreateSegment(8);

                Assert.That(firstSegment.TryApply(context.Enemy, 1f), Is.True);
                Assert.That(context.Damageable.CurrentHealth, Is.EqualTo(10));
                Assert.That(context.Marks.MarkCount, Is.EqualTo(1));
                Assert.That(context.Mover.CurrentSpeedMultiplier, Is.EqualTo(0.8f).Within(0.001f));

                Assert.That(firstSegment.TryApply(context.Enemy, 1.1f), Is.False);
                Assert.That(context.Damageable.CurrentHealth, Is.EqualTo(10));
                Assert.That(context.Marks.MarkCount, Is.EqualTo(1));

                Assert.That(secondSegment.TryApply(context.Enemy, 1.1f), Is.True);
                Assert.That(context.Damageable.CurrentHealth, Is.EqualTo(0));
                Assert.That(context.Marks.MarkCount, Is.EqualTo(2));
                Assert.That(context.Enemy.gameObject.activeSelf, Is.False);

                Object.DestroyImmediate(firstSegment.gameObject);
                Object.DestroyImmediate(secondSegment.gameObject);
            }
            finally
            {
                context.Dispose();
            }
        }

        [Test]
        public void OpenRuneSkipsDuplicateSegmentsAndReusesPool()
        {
            // 往返重复笔迹只生成一条有效线段，清理后复用池内触发器。
            var runtimeObject = new GameObject("OpenRuneRuntime");
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                var points = new[]
                {
                    new Vector3(-1f, 0f, 0f),
                    new Vector3(1f, 0f, 0f),
                    new Vector3(-1f, 0f, 0f),
                    new Vector3(1f, 0f, 0f)
                };

                runtime.ApplyStroke(new RuneStroke(points, points, 6f));
                Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(1));

                runtime.ClearSegments();
                Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(0));
                Assert.That(runtime.PooledSegmentCount, Is.EqualTo(1));

                runtime.ApplyStroke(new RuneStroke(points, points, 6f));
                Assert.That(runtime.ActiveSegmentCount, Is.EqualTo(1));
                Assert.That(runtime.PooledSegmentCount, Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(runtimeObject);
            }
        }

        private static EnemyTestContext CreateEnemyContext()
        {
            // 创建最小敌人上下文，供符线触发测试复用。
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
            var damageable = enemyObject.AddComponent<Damageable>();
            var marks = enemyObject.AddComponent<DemonMarkController>();
            var enemy = enemyObject.AddComponent<EnemyController>();
            var config = ScriptableObject.CreateInstance<EnemyConfig>();
            var shrine = shrineObject.AddComponent<ShrineController>();

            enemy.Spawn(config, path, shrine, null);
            return new EnemyTestContext(pathObject, shrineObject, enemyObject, config, enemy, damageable, marks, enemy.Mover);
        }

        private static RuneSegmentTrigger CreateSegment(int segmentId)
        {
            // 测试线段使用固定伤害、减速和无元素配置，方便断言基础效果。
            var segmentObject = new GameObject("Segment");
            var segment = segmentObject.AddComponent<RuneSegmentTrigger>();
            segment.Configure(
                segmentId,
                new Vector3(0f, -1f, 0f),
                new Vector3(0f, 1f, 0f),
                0.24f,
                10,
                0.35f,
                0.8f,
                0.8f,
                RuneElementFlags.None,
                3f,
                2f,
                0.5f,
                1f,
                null);
            return segment;
        }

        private sealed class EnemyTestContext
        {
            // 测试夹具集中销毁临时 GameObject 和 ScriptableObject。
            private readonly GameObject pathObject;
            private readonly GameObject shrineObject;
            private readonly GameObject enemyObject;
            private readonly EnemyConfig config;

            public EnemyTestContext(
                GameObject pathObject,
                GameObject shrineObject,
                GameObject enemyObject,
                EnemyConfig config,
                EnemyController enemy,
                Damageable damageable,
                DemonMarkController marks,
                EnemyMover mover)
            {
                this.pathObject = pathObject;
                this.shrineObject = shrineObject;
                this.enemyObject = enemyObject;
                this.config = config;
                Enemy = enemy;
                Damageable = damageable;
                Marks = marks;
                Mover = mover;
            }

            public EnemyController Enemy { get; }
            public Damageable Damageable { get; }
            public DemonMarkController Marks { get; }
            public EnemyMover Mover { get; }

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
