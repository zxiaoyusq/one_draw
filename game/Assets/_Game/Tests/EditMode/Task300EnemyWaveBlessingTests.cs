using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-300 敌人、波次和祝福测试，覆盖资源配置与祝福规则。
    public sealed class Task300EnemyWaveBlessingTests
    {
        [Test]
        public void ThreeEnemyConfigsHaveDistinctRules()
        {
            var paper = LoadEnemy("Assets/_Game/Data/Enemies/PaperDemonConfig.asset");
            var swift = LoadEnemy("Assets/_Game/Data/Enemies/SwiftWispConfig.asset");
            var iron = LoadEnemy("Assets/_Game/Data/Enemies/IroncladDemonConfig.asset");

            Assert.That(paper.Archetype, Is.EqualTo(EnemyArchetype.PaperDemon));
            Assert.That(swift.Archetype, Is.EqualTo(EnemyArchetype.SwiftWisp));
            Assert.That(iron.Archetype, Is.EqualTo(EnemyArchetype.IroncladDemon));
            Assert.That(swift.MoveSpeed, Is.GreaterThan(paper.MoveSpeed));
            Assert.That(swift.MaxHealth, Is.LessThan(paper.MaxHealth));
            Assert.That(iron.MaxHealth, Is.GreaterThan(paper.MaxHealth));
            Assert.That(iron.MoveSpeed, Is.LessThan(paper.MoveSpeed));
            Assert.That(iron.OpenRuneDamageMultiplier, Is.LessThan(1f));
        }

        [Test]
        public void IroncladReducesOpenRuneDamageButNotEdictMarkDetonation()
        {
            // 铁甲只降低开放符线伤害，不影响敕令按印记引爆的伤害。
            var iron = LoadEnemy("Assets/_Game/Data/Enemies/IroncladDemonConfig.asset");
            var runtimeObject = new GameObject("OpenRuneRuntime");
            var edictObject = new GameObject("Edict");
            var context = CreateEnemyContext(iron, new Vector3(0f, 0.1f, 0f));
            try
            {
                var runtime = runtimeObject.AddComponent<OpenRuneRuntime>();
                runtime.ApplyStroke(new RuneStroke(
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    2f));

                var segment = runtime.GetActiveSegment(0);
                Assert.That(segment.TryApply(context.Enemy, 1f), Is.True);
                var expectedOpenDamage = Mathf.RoundToInt(10 * iron.OpenRuneDamageMultiplier);
                Assert.That(context.Damageable.CurrentHealth, Is.EqualTo(100 - expectedOpenDamage));

                context.Damageable.ResetHealth(100);
                context.Marks.ClearMarks();
                context.Marks.AddMark(2);

                var edict = edictObject.AddComponent<EdictController>();
                edict.Configure(null, runtime, null);
                Assert.That(edict.ApplyCurrentRune(new[] { context.Enemy }), Is.EqualTo(1));
                Assert.That(context.Damageable.CurrentHealth, Is.EqualTo(69));
                Assert.That(context.Marks.MarkCount, Is.EqualTo(0));
            }
            finally
            {
                context.Dispose();
                Object.DestroyImmediate(edictObject);
                Object.DestroyImmediate(runtimeObject);
            }
        }

        [Test]
        public void MvpWaveAssetsContainSixConfiguredWavesAndFastTestWave()
        {
            // MVP 正式波次和快速测试波次都需要保持资源可加载且敌人构成正确。
            var expectedTotals = new[] { 8, 14, 16, 12, 20, 26 };
            for (var i = 0; i < expectedTotals.Length; i++)
            {
                var wave = AssetDatabase.LoadAssetAtPath<WaveConfig>($"Assets/_Game/Data/Waves/MVP_Wave0{i + 1}.asset");
                Assert.That(wave, Is.Not.Null);
                Assert.That(wave.TotalEnemyCount, Is.EqualTo(expectedTotals[i]));
            }

            Assert.That(ContainsArchetype(LoadWave("Assets/_Game/Data/Waves/MVP_Wave03.asset"), EnemyArchetype.SwiftWisp), Is.True);
            Assert.That(ContainsArchetype(LoadWave("Assets/_Game/Data/Waves/MVP_Wave04.asset"), EnemyArchetype.IroncladDemon), Is.True);

            var fast = LoadWave("Assets/_Game/Data/Waves/Tests/TASK300_FastAllTypes.asset");
            Assert.That(fast.TotalEnemyCount, Is.EqualTo(3));
            Assert.That(ContainsArchetype(fast, EnemyArchetype.PaperDemon), Is.True);
            Assert.That(ContainsArchetype(fast, EnemyArchetype.SwiftWisp), Is.True);
            Assert.That(ContainsArchetype(fast, EnemyArchetype.IroncladDemon), Is.True);
        }

        [Test]
        public void BlessingRuntimeAppliesAllThreeBlessingRules()
        {
            var fierceObject = new GameObject("CinnabarFierce");
            var returnObject = new GameObject("ReturningEdict");
            var sealObject = new GameObject("SmallSeal");
            try
            {
                var fierce = fierceObject.AddComponent<BlessingRuntime>();
                Assert.That(fierce.SelectBlessing(BlessingType.CinnabarFierce), Is.True);
                Assert.That(fierce.ModifyOpenRuneDamage(10), Is.GreaterThan(10));

                var returning = returnObject.AddComponent<BlessingRuntime>();
                Assert.That(returning.SelectBlessing(BlessingType.ReturningEdict), Is.True);
                Assert.That(returning.CalculateReturningEdictDamage(30), Is.EqualTo(15));

                var smallSeal = sealObject.AddComponent<BlessingRuntime>();
                Assert.That(smallSeal.SelectBlessing(BlessingType.SmallSealArt), Is.True);
                Assert.That(smallSeal.ModifySealMarkTickSeconds(1f, 1.5f), Is.LessThan(1f));
                Assert.That(smallSeal.GetSealEdictDamageMultiplier(1.5f), Is.GreaterThan(1f));
                Assert.That(smallSeal.GetSealEdictDamageMultiplier(4f), Is.EqualTo(1f));
            }
            finally
            {
                Object.DestroyImmediate(sealObject);
                Object.DestroyImmediate(returnObject);
                Object.DestroyImmediate(fierceObject);
            }
        }

        private static EnemyConfig LoadEnemy(string path)
        {
            var config = AssetDatabase.LoadAssetAtPath<EnemyConfig>(path);
            Assert.That(config, Is.Not.Null, path);
            return config;
        }

        private static WaveConfig LoadWave(string path)
        {
            var wave = AssetDatabase.LoadAssetAtPath<WaveConfig>(path);
            Assert.That(wave, Is.Not.Null, path);
            return wave;
        }

        private static bool ContainsArchetype(WaveConfig wave, EnemyArchetype archetype)
        {
            // 逐个刷怪序列查找指定敌人类型，避免测试依赖序列顺序。
            for (var i = 0; i < wave.SpawnSequences.Length; i++)
            {
                var config = wave.SpawnSequences[i].EnemyConfig;
                if (config != null && config.Archetype == archetype)
                {
                    return true;
                }
            }

            return false;
        }

        private static EnemyTestContext CreateEnemyContext(EnemyConfig config, Vector3 position)
        {
            // 按传入配置生成静止敌人，隔离测试不同敌人规则。
            var pathObject = new GameObject("Task300Path");
            var shrineObject = new GameObject("Task300Shrine");
            var enemyObject = new GameObject("Task300Enemy");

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
            return new EnemyTestContext(pathObject, shrineObject, enemyObject, enemy, damageable, marks);
        }

        private sealed class EnemyTestContext
        {
            // TASK-300 专用测试夹具，负责回收临时敌人与场景对象。
            private readonly GameObject pathObject;
            private readonly GameObject shrineObject;
            private readonly GameObject enemyObject;

            public EnemyTestContext(GameObject pathObject, GameObject shrineObject, GameObject enemyObject, EnemyController enemy, Damageable damageable, DemonMarkController marks)
            {
                this.pathObject = pathObject;
                this.shrineObject = shrineObject;
                this.enemyObject = enemyObject;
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
            }
        }
    }
}
