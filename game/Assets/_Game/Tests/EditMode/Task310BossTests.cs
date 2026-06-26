using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-310 Boss EditMode 测试，覆盖 Boss 配置、阶段规则和封阵交互。
    public sealed class Task310BossTests
    {
        [Test]
        public void BossConfigUsesBossRules()
        {
            var config = LoadBossConfig();

            Assert.That(config.Archetype, Is.EqualTo(EnemyArchetype.InkNianBoss));
            Assert.That(config.MaxHealth, Is.GreaterThanOrEqualTo(250));
            Assert.That(config.CanBeImmobilizedBySeal, Is.False);
            Assert.That(config.DespawnOnReachShrine, Is.False);
        }

        [Test]
        public void MostTriggeredOpenRuneSegmentCanBeDisabledAndRecovers()
        {
            // Boss 二阶段可临时吞掉触发最多的开放符线段，时间结束后恢复。
            var runtimeObject = new GameObject("Task310OpenRuneRuntime");
            var context = CreateEnemyContext(LoadBossConfig(), new Vector3(0f, 0.1f, 0f));
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                runtime.ApplyStroke(new RuneStroke(
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    2f));

                var segment = runtime.GetActiveSegment(0);
                Assert.That(segment.TryApply(context.Enemy, 1f), Is.True);
                Assert.That(segment.TriggerCount, Is.EqualTo(1));

                Assert.That(runtime.TryDisableMostTriggeredSegment(4f, 1.1f), Is.True);
                Assert.That(segment.IsTemporarilyDisabled(2f), Is.True);
                Assert.That(segment.TryApply(context.Enemy, 2f), Is.False);

                Assert.That(segment.IsTemporarilyDisabled(5.2f), Is.False);
                Assert.That(segment.TryApply(context.Enemy, 5.2f), Is.True);
                Assert.That(segment.TriggerCount, Is.EqualTo(2));
            }
            finally
            {
                context.Dispose();
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void SealMarksBossButDoesNotImmobilize()
        {
            var runtimeObject = new GameObject("Task310SealRuntime");
            var context = CreateEnemyContext(LoadBossConfig(), Vector3.zero);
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

                var field = runtime.ActiveSealField;
                Assert.That(field, Is.Not.Null);
                Assert.That(field.TryTrackEnemy(context.Enemy, 1f), Is.True);

                field.TickTrackedEnemies(2.1f);
                field.TickTrackedEnemies(3.2f);
                field.TickTrackedEnemies(4.3f);

                Assert.That(context.Marks.MarkCount, Is.EqualTo(3));
                Assert.That(context.Enemy.Mover.IsImmobilized, Is.False);
            }
            finally
            {
                context.Dispose();
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void BossPhaseThresholdsRouteThroughThreePhases()
        {
            // Boss 血量阈值应依次进入三阶段，死亡后进入 Defeated。
            var context = CreateBossContext();
            try
            {
                context.Boss.BeginEncounter();

                Assert.That(context.Boss.CurrentPhase, Is.EqualTo(BossPhase.PhaseOneCharge));
                Assert.That(context.Boss.IsEncounterActive, Is.True);

                context.Enemy.Damageable.TakeDamage(110);
                Assert.That(context.Boss.CurrentPhase, Is.EqualTo(BossPhase.PhaseTwoDevour));

                context.Enemy.Damageable.TakeDamage(110);
                Assert.That(context.Boss.CurrentPhase, Is.EqualTo(BossPhase.PhaseThreeRing));
                Assert.That(context.Enemy.Mover.IsMoving, Is.True);

                context.Boss.ForcePhase(BossPhase.PhaseOneCharge);
                Assert.That(context.Boss.SwitchPhaseOnePath(), Is.True);
                Assert.That(context.Boss.PhaseOnePathSwitchCount, Is.EqualTo(1));

                context.Enemy.Damageable.TakeDamage(1000);
                Assert.That(context.Boss.CurrentPhase, Is.EqualTo(BossPhase.Defeated));
                Assert.That(context.Boss.IsEncounterActive, Is.False);
            }
            finally
            {
                context.Dispose();
            }
        }

        private static EnemyConfig LoadBossConfig()
        {
            // Boss 配置资源是多项阶段测试的共同前置。
            var config = AssetDatabase.LoadAssetAtPath<EnemyConfig>("Assets/_Game/Data/Enemies/InkNianBossConfig.asset");
            Assert.That(config, Is.Not.Null);
            return config;
        }

        private static EnemyTestContext CreateEnemyContext(EnemyConfig config, Vector3 position)
        {
            var pathObject = new GameObject("Task310EnemyPath");
            var shrineObject = new GameObject("Task310Shrine");
            var enemyObject = new GameObject("Task310Enemy");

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
            var shrine = shrineObject.AddComponent<ShrineController>();

            enemy.Spawn(config, path, shrine, null);
            enemy.Mover.Stop();
            enemy.transform.position = position;
            damageable.ResetHealth(100);
            return new EnemyTestContext(pathObject, shrineObject, enemyObject, enemy, marks);
        }

        private static BossTestContext CreateBossContext()
        {
            // 构造包含左右入口和环绕路径的最小 Boss 遭遇环境。
            var leftPathObject = new GameObject("Task310LeftBossPath");
            var rightPathObject = new GameObject("Task310RightBossPath");
            var ringPathObject = new GameObject("Task310RingBossPath");
            var shrineObject = new GameObject("Task310BossShrine");
            var bossObject = new GameObject("Task310Boss");

            var leftPath = leftPathObject.AddComponent<WaypointPath>();
            leftPath.SetLocalPoints(new[] { new Vector3(-4f, 0f, 0f), Vector3.zero });
            var rightPath = rightPathObject.AddComponent<WaypointPath>();
            rightPath.SetLocalPoints(new[] { new Vector3(4f, 0f, 0f), Vector3.zero });
            var ringPath = ringPathObject.AddComponent<WaypointPath>();
            ringPath.SetLocalPoints(new[]
            {
                new Vector3(-1f, 0f, 0f),
                new Vector3(0f, 1f, 0f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, -1f, 0f),
                new Vector3(-1f, 0f, 0f)
            });

            var shrine = shrineObject.AddComponent<ShrineController>();
            bossObject.AddComponent<CircleCollider2D>();
            bossObject.AddComponent<EnemyMover>();
            bossObject.AddComponent<Damageable>();
            bossObject.AddComponent<DemonMarkController>();
            bossObject.AddComponent<BurningStatus>();
            var enemy = bossObject.AddComponent<EnemyController>();
            var boss = bossObject.AddComponent<InkNianBoss>();
            boss.Configure(LoadBossConfig(), shrine, new[] { leftPath, rightPath }, rightPath, ringPath);

            return new BossTestContext(leftPathObject, rightPathObject, ringPathObject, shrineObject, bossObject, boss, enemy);
        }

        private sealed class EnemyTestContext
        {
            // 普通 Boss 敌人交互测试夹具。
            private readonly GameObject pathObject;
            private readonly GameObject shrineObject;
            private readonly GameObject enemyObject;

            public EnemyTestContext(GameObject pathObject, GameObject shrineObject, GameObject enemyObject, EnemyController enemy, DemonMarkController marks)
            {
                this.pathObject = pathObject;
                this.shrineObject = shrineObject;
                this.enemyObject = enemyObject;
                Enemy = enemy;
                Marks = marks;
            }

            public EnemyController Enemy { get; }
            public DemonMarkController Marks { get; }

            public void Dispose()
            {
                Object.DestroyImmediate(enemyObject);
                Object.DestroyImmediate(shrineObject);
                Object.DestroyImmediate(pathObject);
            }
        }

        private sealed class BossTestContext
        {
            // Boss 阶段测试夹具，统一清理路径、神龛和 Boss 对象。
            private readonly GameObject leftPathObject;
            private readonly GameObject rightPathObject;
            private readonly GameObject ringPathObject;
            private readonly GameObject shrineObject;
            private readonly GameObject bossObject;

            public BossTestContext(
                GameObject leftPathObject,
                GameObject rightPathObject,
                GameObject ringPathObject,
                GameObject shrineObject,
                GameObject bossObject,
                InkNianBoss boss,
                EnemyController enemy)
            {
                this.leftPathObject = leftPathObject;
                this.rightPathObject = rightPathObject;
                this.ringPathObject = ringPathObject;
                this.shrineObject = shrineObject;
                this.bossObject = bossObject;
                Boss = boss;
                Enemy = enemy;
            }

            public InkNianBoss Boss { get; }
            public EnemyController Enemy { get; }

            public void Dispose()
            {
                Object.DestroyImmediate(bossObject);
                Object.DestroyImmediate(shrineObject);
                Object.DestroyImmediate(ringPathObject);
                Object.DestroyImmediate(rightPathObject);
                Object.DestroyImmediate(leftPathObject);
            }
        }
    }
}
