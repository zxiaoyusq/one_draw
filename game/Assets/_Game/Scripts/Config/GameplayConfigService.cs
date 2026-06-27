using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // 统一配置入口：所有系统只向这里要配置，避免各模块各自读 JSON。
    public static class GameplayConfigService
    {
        private const string ResourcePath = "Config/one_draw_config";
        private static GameplayConfigDatabase cachedDatabase;
        private static bool attemptedLoad;

        public static GameplayConfigDatabase Database
        {
            get
            {
                EnsureLoaded();
                return cachedDatabase;
            }
        }

        public static bool IsLoaded
        {
            get
            {
                EnsureLoaded();
                return cachedDatabase != null;
            }
        }

        public static void ResetForTests()
        {
            cachedDatabase = null;
            attemptedLoad = false;
        }

        public static void SetForTests(GameplayConfigDatabase database)
        {
            cachedDatabase = database;
            attemptedLoad = true;
        }

        private static void EnsureLoaded()
        {
            if (attemptedLoad)
            {
                return;
            }

            attemptedLoad = true;
            var textAsset = Resources.Load<TextAsset>(ResourcePath);
            if (textAsset == null)
            {
                Debug.LogWarning($"玩法配置缺失：Resources/{ResourcePath}.json，当前使用场景内兜底配置。");
                return;
            }

            cachedDatabase = JsonUtility.FromJson<GameplayConfigDatabase>(textAsset.text);
            var errors = GameplayConfigValidator.Validate(cachedDatabase);
            if (errors.Count > 0)
            {
                cachedDatabase = null;
                Debug.LogError("玩法配置校验失败：\n- " + string.Join("\n- ", errors));
            }
        }
    }

    // 配置校验集中在启动前完成，保证战斗系统只处理合法数据。
    public static class GameplayConfigValidator
    {
        public static List<string> Validate(GameplayConfigDatabase database)
        {
            var errors = new List<string>();
            if (database == null)
            {
                errors.Add("配置数据库为空。");
                return errors;
            }

            ValidateEnemies(database, errors);
            ValidateWaves(database, errors);
            ValidateBlessings(database, errors);
            ValidateBalance(database.battleBalance, errors);
            ValidateBoss(database, errors);
            return errors;
        }

        private static void ValidateEnemies(GameplayConfigDatabase database, List<string> errors)
        {
            var ids = new HashSet<int>();
            if (database.enemies == null || database.enemies.Length == 0)
            {
                errors.Add("EnemyConfig 不能为空。");
                return;
            }

            for (var i = 0; i < database.enemies.Length; i++)
            {
                var row = database.enemies[i];
                if (row == null)
                {
                    errors.Add($"EnemyConfig 第 {i + 1} 行为空。");
                    continue;
                }

                if (!ids.Add(row.id))
                {
                    errors.Add($"EnemyConfig id 重复：{row.id}。");
                }

                if (!row.TryGetArchetype(out _))
                {
                    errors.Add($"EnemyConfig {row.id} archetype 非法：{row.archetype}。");
                }

                if (row.maxHealth <= 0)
                {
                    errors.Add($"EnemyConfig {row.id} maxHealth 必须大于 0。");
                }

                if (row.moveSpeed <= 0f)
                {
                    errors.Add($"EnemyConfig {row.id} moveSpeed 必须大于 0。");
                }

                if (row.shrineDamage < 0)
                {
                    errors.Add($"EnemyConfig {row.id} shrineDamage 不能为负数。");
                }
            }
        }

        private static void ValidateWaves(GameplayConfigDatabase database, List<string> errors)
        {
            var enemyIds = new HashSet<int>();
            if (database.enemies != null)
            {
                for (var i = 0; i < database.enemies.Length; i++)
                {
                    if (database.enemies[i] != null)
                    {
                        enemyIds.Add(database.enemies[i].id);
                    }
                }
            }

            var waveIndexes = new HashSet<int>();
            var spawnGroups = new HashSet<int>();
            if (database.spawns != null)
            {
                for (var i = 0; i < database.spawns.Length; i++)
                {
                    var spawn = database.spawns[i];
                    if (spawn == null)
                    {
                        errors.Add($"SpawnConfig 第 {i + 1} 行为空。");
                        continue;
                    }

                    spawnGroups.Add(spawn.spawnGroup);
                    if (!enemyIds.Contains(spawn.enemyId))
                    {
                        errors.Add($"SpawnConfig {spawn.spawnGroup} 引用了不存在的 enemyId：{spawn.enemyId}。");
                    }

                    if (spawn.count <= 0)
                    {
                        errors.Add($"SpawnConfig {spawn.spawnGroup} count 必须大于 0。");
                    }

                    if (spawn.interval < 0f)
                    {
                        errors.Add($"SpawnConfig {spawn.spawnGroup} interval 不能为负数。");
                    }
                }
            }

            if (database.waves == null || database.waves.Length == 0)
            {
                errors.Add("WaveConfig 不能为空。");
                return;
            }

            for (var i = 0; i < database.waves.Length; i++)
            {
                var wave = database.waves[i];
                if (wave == null)
                {
                    errors.Add($"WaveConfig 第 {i + 1} 行为空。");
                    continue;
                }

                if (!waveIndexes.Add(wave.waveIndex))
                {
                    errors.Add($"WaveConfig waveIndex 重复：{wave.waveIndex}。");
                }

                if (!spawnGroups.Contains(wave.spawnGroup))
                {
                    errors.Add($"WaveConfig {wave.id} 引用了不存在的 spawnGroup：{wave.spawnGroup}。");
                }
            }
        }

        private static void ValidateBlessings(GameplayConfigDatabase database, List<string> errors)
        {
            var found = new HashSet<BlessingType>();
            if (database.blessings != null)
            {
                for (var i = 0; i < database.blessings.Length; i++)
                {
                    var row = database.blessings[i];
                    if (row == null)
                    {
                        errors.Add($"BlessingConfig 第 {i + 1} 行为空。");
                        continue;
                    }

                    if (!row.TryGetType(out var type) || type == BlessingType.None)
                    {
                        errors.Add($"BlessingConfig type 非法：{row.type}。");
                        continue;
                    }

                    if (!found.Add(type))
                    {
                        errors.Add($"BlessingConfig type 重复：{type}。");
                    }
                }
            }

            if (!found.Contains(BlessingType.CinnabarFierce)
                || !found.Contains(BlessingType.ReturningEdict)
                || !found.Contains(BlessingType.SmallSealArt))
            {
                errors.Add("BlessingConfig 必须包含三种 MVP 法诀。");
            }
        }

        private static void ValidateBalance(BattleBalanceConfig balance, List<string> errors)
        {
            if (balance == null)
            {
                errors.Add("BattleBalance 不能为空。");
                return;
            }

            if (balance.cinnabarLength <= 0f || balance.strokeMaxLength <= 0f)
            {
                errors.Add("朱砂长度和绘制长度上限必须大于 0。");
            }

            if (balance.shrineMaxHealth <= 0 || balance.maxRuneForce <= 0)
            {
                errors.Add("神龛生命和符势上限必须大于 0。");
            }

            if (balance.sealMinimumPointCount < 3 || balance.sealMinimumArea <= 0f)
            {
                errors.Add("封阵最小点数和面积必须合法。");
            }
        }

        private static void ValidateBoss(GameplayConfigDatabase database, List<string> errors)
        {
            if (database.boss == null)
            {
                errors.Add("BossConfig 不能为空。");
                return;
            }

            if (database.FindEnemy(database.boss.bossId) == null)
            {
                errors.Add($"BossConfig 引用了不存在的 bossId：{database.boss.bossId}。");
            }

            if (database.boss.phaseTwoHealthRatio <= database.boss.phaseThreeHealthRatio)
            {
                errors.Add("Boss P2 血量阈值必须高于 P3 阈值。");
            }
        }
    }
}
