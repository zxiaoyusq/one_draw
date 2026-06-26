using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-240 敕令测试，覆盖符势充能、封阵充能、敕令范围和神龛自动攻击。
    public sealed class Task240EdictTests
    {
        [Test]
        public void RuneForceCapsSpendsAndCanRefill()
        {
            var forceObject = new GameObject("RuneForce");
            try
            {
                var force = forceObject.AddComponent<RuneForceController>();

                Assert.That(force.CurrentForce, Is.EqualTo(0));
                Assert.That(force.IsReady, Is.False);

                Assert.That(force.Gain(40), Is.True);
                Assert.That(force.CurrentForce, Is.EqualTo(40));

                Assert.That(force.Gain(80), Is.True);
                Assert.That(force.CurrentForce, Is.EqualTo(100));
                Assert.That(force.IsReady, Is.True);

                Assert.That(force.TrySpendFull(), Is.True);
                Assert.That(force.CurrentForce, Is.EqualTo(0));
                Assert.That(force.IsReady, Is.False);

                Assert.That(force.Gain(100), Is.True);
                Assert.That(force.IsReady, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(forceObject);
            }
        }

        [Test]
        public void OpenRuneValidHitsGainForceOncePerSegmentCooldown()
        {
            // 开放符线每次有效命中都会充能，但同一线段冷却内不会重复充能。
            var forceObject = new GameObject("RuneForce");
            var runtimeObject = new GameObject("OpenRuneRuntime");
            var context = CreateEnemyContext(Vector3.zero);
            try
            {
                var force = forceObject.AddComponent<RuneForceController>();
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                runtime.SetRuneForceController(force);

                var points = new[]
                {
                    new Vector3(-1f, 0f, 0f),
                    new Vector3(1f, 0f, 0f)
                };
                runtime.ApplyStroke(new RuneStroke(points, points, 2f));

                var segment = runtime.GetActiveSegment(0);
                Assert.That(segment.TryApply(context.Enemy, 1f), Is.True);
                Assert.That(force.CurrentForce, Is.EqualTo(8));

                Assert.That(segment.TryApply(context.Enemy, 1.1f), Is.False);
                Assert.That(force.CurrentForce, Is.EqualTo(8));

                Assert.That(segment.TryApply(context.Enemy, 1.5f), Is.True);
                Assert.That(force.CurrentForce, Is.EqualTo(16));
            }
            finally
            {
                context.Dispose();
                Object.DestroyImmediate(runtimeObject);
                Object.DestroyImmediate(forceObject);
            }
        }

        [Test]
        public void SealMarksGainForceOnEachNewMark()
        {
            var forceObject = new GameObject("RuneForce");
            var runtimeObject = new GameObject("OpenRuneRuntime");
            var context = CreateEnemyContext(Vector3.zero);
            try
            {
                var force = forceObject.AddComponent<RuneForceController>();
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                runtime.SetRuneForceController(force);

                var points = new[]
                {
                    new Vector3(-1f, -1f, 0f),
                    new Vector3(1f, -1f, 0f),
                    new Vector3(1f, 1f, 0f),
                    new Vector3(-1f, 1f, 0f),
                    new Vector3(-1f, -1f, 0f)
                };
                runtime.ApplyStroke(new RuneStroke(points, points, 8f));
                var field = runtime.ActiveSealField;

                Assert.That(field, Is.Not.Null);
                Assert.That(field.TryTrackEnemy(context.Enemy, 1f), Is.True);
                field.TickTrackedEnemies(2.1f);

                Assert.That(context.Marks.MarkCount, Is.EqualTo(1));
                Assert.That(force.CurrentForce, Is.EqualTo(4));
            }
            finally
            {
                context.Dispose();
                Object.DestroyImmediate(runtimeObject);
                Object.DestroyImmediate(forceObject);
            }
        }

        [Test]
        public void OpenRuneEdictDetonatesOnlyEnemiesNearActiveSegments()
        {
            // 开放符线敕令只引爆线段脉冲半径内的敌人印记。
            var runtimeObject = new GameObject("OpenRuneRuntime");
            var edictObject = new GameObject("Edict");
            var near = CreateEnemyContext(new Vector3(0f, 0.2f, 0f));
            var far = CreateEnemyContext(new Vector3(0f, 2f, 0f));
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                runtime.ApplyStroke(new RuneStroke(
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    2f));

                near.Marks.AddMark(2);
                far.Marks.AddMark(2);

                var edict = edictObject.AddComponent<EdictController>();
                edict.Configure(null, runtime, null);
                var affected = edict.ApplyCurrentRune(new[] { near.Enemy, far.Enemy });

                Assert.That(affected, Is.EqualTo(1));
                Assert.That(near.Damageable.CurrentHealth, Is.EqualTo(69));
                Assert.That(near.Marks.MarkCount, Is.EqualTo(0));
                Assert.That(far.Damageable.CurrentHealth, Is.EqualTo(100));
                Assert.That(far.Marks.MarkCount, Is.EqualTo(2));
            }
            finally
            {
                far.Dispose();
                near.Dispose();
                Object.DestroyImmediate(edictObject);
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void SealEdictDetonatesOnlyEnemiesInsideSeal()
        {
            // 封阵敕令只影响位于封阵多边形内的敌人。
            var runtimeObject = new GameObject("OpenRuneRuntime");
            var edictObject = new GameObject("Edict");
            var inside = CreateEnemyContext(Vector3.zero);
            var outside = CreateEnemyContext(new Vector3(3f, 3f, 0f));
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                var points = new[]
                {
                    new Vector3(-1f, -1f, 0f),
                    new Vector3(1f, -1f, 0f),
                    new Vector3(1f, 1f, 0f),
                    new Vector3(-1f, 1f, 0f),
                    new Vector3(-1f, -1f, 0f)
                };
                runtime.ApplyStroke(new RuneStroke(points, points, 8f));

                inside.Marks.AddMark(3);
                outside.Marks.AddMark(3);

                var edict = edictObject.AddComponent<EdictController>();
                edict.Configure(null, runtime, null);
                var affected = edict.ApplyCurrentRune(new[] { inside.Enemy, outside.Enemy });

                Assert.That(affected, Is.EqualTo(1));
                Assert.That(inside.Damageable.CurrentHealth, Is.EqualTo(61));
                Assert.That(inside.Marks.MarkCount, Is.EqualTo(0));
                Assert.That(outside.Damageable.CurrentHealth, Is.EqualTo(100));
                Assert.That(outside.Marks.MarkCount, Is.EqualTo(3));
            }
            finally
            {
                outside.Dispose();
                inside.Dispose();
                Object.DestroyImmediate(edictObject);
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void ShrineAutoAttackTargetsNearestMarkedEnemy()
        {
            var attackObject = new GameObject("ShrineAutoAttack");
            var originObject = new GameObject("ShrineOrigin");
            var unmarked = CreateEnemyContext(new Vector3(0.25f, 0f, 0f));
            var nearMarked = CreateEnemyContext(new Vector3(1f, 0f, 0f));
            var farMarked = CreateEnemyContext(new Vector3(3f, 0f, 0f));
            try
            {
                var autoAttack = attackObject.AddComponent<ShrineAutoAttack>();
                autoAttack.Configure(null, originObject.transform);
                nearMarked.Marks.AddMark();
                farMarked.Marks.AddMark();

                Assert.That(autoAttack.TryAttackOnce(new List<EnemyController>
                {
                    unmarked.Enemy,
                    farMarked.Enemy,
                    nearMarked.Enemy
                }), Is.True);

                Assert.That(autoAttack.LastTarget, Is.EqualTo(nearMarked.Enemy));
                Assert.That(nearMarked.Damageable.CurrentHealth, Is.EqualTo(95));
                Assert.That(farMarked.Damageable.CurrentHealth, Is.EqualTo(100));
                Assert.That(unmarked.Damageable.CurrentHealth, Is.EqualTo(100));
            }
            finally
            {
                farMarked.Dispose();
                nearMarked.Dispose();
                unmarked.Dispose();
                Object.DestroyImmediate(originObject);
                Object.DestroyImmediate(attackObject);
            }
        }

        private static EnemyTestContext CreateEnemyContext(Vector3 position)
        {
            // 创建静止敌人上下文，方便精确断言敕令范围。
            var pathObject = new GameObject("Task240Path");
            var shrineObject = new GameObject("Task240Shrine");
            var enemyObject = new GameObject("Task240Enemy");

            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                new Vector3(-5f, 0f, 0f),
                new Vector3(5f, 0f, 0f)
            });

            enemyObject.AddComponent<CircleCollider2D>();
            enemyObject.AddComponent<EnemyMover>();
            var damageable = enemyObject.AddComponent<Damageable>();
            var marks = enemyObject.AddComponent<DemonMarkController>();
            var enemy = enemyObject.AddComponent<EnemyController>();
            var config = ScriptableObject.CreateInstance<EnemyConfig>();
            var shrine = shrineObject.AddComponent<ShrineController>();

            enemy.Spawn(config, path, shrine, null);
            enemy.Mover.Stop();
            enemy.transform.position = position;
            damageable.ResetHealth(100);
            return new EnemyTestContext(pathObject, shrineObject, enemyObject, config, enemy, damageable, marks);
        }

        private sealed class EnemyTestContext
        {
            // 统一持有敌人、生命和印记引用，并负责销毁测试对象。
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
                DemonMarkController marks)
            {
                this.pathObject = pathObject;
                this.shrineObject = shrineObject;
                this.enemyObject = enemyObject;
                this.config = config;
                Enemy = enemy;
                Damageable = damageable;
                Marks = marks;
            }

            public EnemyController Enemy { get; }
            public Damageable Damageable { get; }
            public DemonMarkController Marks { get; }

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
