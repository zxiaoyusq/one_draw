using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // 表格配置管线测试：确保策划导出的 JSON 能被运行时统一加载、校验和应用。
    public sealed class GameplayConfigTests
    {
        [TearDown]
        public void TearDown()
        {
            GameplayConfigService.ResetForTests();
        }

        [Test]
        public void RuntimeJsonLoadsAndValidates()
        {
            GameplayConfigService.ResetForTests();

            Assert.That(GameplayConfigService.IsLoaded, Is.True);
            var database = GameplayConfigService.Database;
            Assert.That(database, Is.Not.Null);
            Assert.That(database.configVersion, Is.EqualTo("2026.06.27.001"));
            Assert.That(database.stage.name, Is.EqualTo("旧镇妖司"));
            Assert.That(database.FindEnemy(1001).name, Is.EqualTo("纸傀妖"));
            Assert.That(GameplayConfigValidator.Validate(database), Is.Empty);

            var buffer = new List<SpawnConfigRecord>();
            Assert.That(database.CopySpawns(7006, buffer), Is.EqualTo(3));
            Assert.That(SumEnemyCount(buffer), Is.EqualTo(26));
        }

        [Test]
        public void ConfigRowsOverrideRuntimeObjects()
        {
            var database = GameplayConfigService.Database;
            var enemy = ScriptableObject.CreateInstance<EnemyConfig>();
            var wave = ScriptableObject.CreateInstance<WaveConfig>();
            try
            {
                enemy.ApplyConfig(database.FindEnemy(1001));
                Assert.That(enemy.DisplayName, Is.EqualTo("纸傀妖"));
                Assert.That(enemy.MaxHealth, Is.EqualTo(20));
                Assert.That(enemy.MoveSpeed, Is.EqualTo(4.5f).Within(0.001f));

                var sequence = new SpawnSequence();
                sequence.ApplyConfig(enemy, database.spawns[0]);
                wave.ApplyConfig(database.FindWaveByIndex(1), new[] { sequence });
                Assert.That(wave.DisplayName, Is.EqualTo("左路纸傀"));
                Assert.That(wave.TotalEnemyCount, Is.EqualTo(8));
                Assert.That(wave.SpawnSequences[0].PathIndex, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(wave);
                Object.DestroyImmediate(enemy);
            }
        }

        [Test]
        public void ValidatorCatchesBrokenReferences()
        {
            var database = CreateMinimalDatabase();
            database.spawns[0].enemyId = 999999;

            var errors = GameplayConfigValidator.Validate(database);
            Assert.That(ContainsError(errors, "enemyId"), Is.True);
        }

        private static int SumEnemyCount(List<SpawnConfigRecord> rows)
        {
            var total = 0;
            for (var i = 0; i < rows.Count; i++)
            {
                total += rows[i].count;
            }

            return total;
        }

        private static bool ContainsError(List<string> errors, string fragment)
        {
            for (var i = 0; i < errors.Count; i++)
            {
                if (errors[i].Contains(fragment))
                {
                    return true;
                }
            }

            return false;
        }

        private static GameplayConfigDatabase CreateMinimalDatabase()
        {
            // 最小合法配置只覆盖校验器依赖字段，便于精准制造坏引用。
            return new GameplayConfigDatabase
            {
                stage = new StageConfigRecord { id = 1001, name = "旧镇妖司" },
                battleBalance = new BattleBalanceConfig(),
                boss = new BossConfigRecord { bossId = 9001, phaseTwoHealthRatio = 0.65f, phaseThreeHealthRatio = 0.3f },
                enemies = new[]
                {
                    Enemy(1001, "PaperDemon"),
                    Enemy(1002, "SwiftWisp"),
                    Enemy(1003, "IroncladDemon"),
                    Enemy(9001, "InkNianBoss")
                },
                waves = new[]
                {
                    new WaveConfigRecord { id = 100101, stageId = 1001, waveIndex = 1, name = "左路纸傀", spawnGroup = 7001 }
                },
                spawns = new[]
                {
                    new SpawnConfigRecord { spawnGroup = 7001, enemyId = 1001, count = 1, interval = 0.1f, pathIndex = 0 }
                },
                blessings = new[]
                {
                    Blessing("CinnabarFierce"),
                    Blessing("ReturningEdict"),
                    Blessing("SmallSealArt")
                }
            };
        }

        private static EnemyConfigRecord Enemy(int id, string archetype)
        {
            return new EnemyConfigRecord
            {
                id = id,
                archetype = archetype,
                name = archetype,
                maxHealth = 10,
                moveSpeed = 1f,
                shrineDamage = 1,
                openRuneDamageMultiplier = 1f,
                canBeImmobilizedBySeal = true,
                despawnOnReachShrine = true
            };
        }

        private static BlessingConfigRecord Blessing(string type)
        {
            return new BlessingConfigRecord
            {
                type = type,
                name = type,
                description = type,
                openDamageMultiplier = 1.25f,
                returnDamageMultiplier = 0.5f,
                smallSealAreaThreshold = 2.5f,
                smallSealMarkTickMultiplier = 0.6f,
                smallSealEdictDamageMultiplier = 1.4f
            };
        }
    }
}
