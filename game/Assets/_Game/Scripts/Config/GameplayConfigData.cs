using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    [Serializable]
    // JSON 配置数据库的根对象；字段名必须与导出的 JSON 保持一致。
    public sealed class GameplayConfigDatabase
    {
        public string configVersion = "dev";
        public string minClientVersion = "0.1.0";
        public StageConfigRecord stage = new StageConfigRecord();
        public BattleBalanceConfig battleBalance = new BattleBalanceConfig();
        public BossConfigRecord boss = new BossConfigRecord();
        public EnemyConfigRecord[] enemies = Array.Empty<EnemyConfigRecord>();
        public WaveConfigRecord[] waves = Array.Empty<WaveConfigRecord>();
        public SpawnConfigRecord[] spawns = Array.Empty<SpawnConfigRecord>();
        public BlessingConfigRecord[] blessings = Array.Empty<BlessingConfigRecord>();

        public EnemyConfigRecord FindEnemy(int enemyId)
        {
            if (enemies == null)
            {
                return null;
            }

            for (var i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] != null && enemies[i].id == enemyId)
                {
                    return enemies[i];
                }
            }

            return null;
        }

        public EnemyConfigRecord FindEnemy(EnemyArchetype archetype)
        {
            if (enemies == null)
            {
                return null;
            }

            for (var i = 0; i < enemies.Length; i++)
            {
                var row = enemies[i];
                if (row != null && row.TryGetArchetype(out var parsed) && parsed == archetype)
                {
                    return row;
                }
            }

            return null;
        }

        public WaveConfigRecord FindWaveByIndex(int waveIndex)
        {
            if (waves == null)
            {
                return null;
            }

            for (var i = 0; i < waves.Length; i++)
            {
                if (waves[i] != null && waves[i].waveIndex == waveIndex)
                {
                    return waves[i];
                }
            }

            return null;
        }

        public BlessingConfigRecord FindBlessing(BlessingType blessingType)
        {
            if (blessings == null)
            {
                return null;
            }

            for (var i = 0; i < blessings.Length; i++)
            {
                var row = blessings[i];
                if (row != null && row.TryGetType(out var parsed) && parsed == blessingType)
                {
                    return row;
                }
            }

            return null;
        }

        public int CopySpawns(int spawnGroup, List<SpawnConfigRecord> buffer)
        {
            if (buffer == null)
            {
                return 0;
            }

            buffer.Clear();
            if (spawns == null)
            {
                return 0;
            }

            for (var i = 0; i < spawns.Length; i++)
            {
                if (spawns[i] != null && spawns[i].spawnGroup == spawnGroup)
                {
                    buffer.Add(spawns[i]);
                }
            }

            return buffer.Count;
        }
    }

    [Serializable]
    public sealed class StageConfigRecord
    {
        public int id = 1001;
        public string name = "旧镇妖司";
    }

    [Serializable]
    public sealed class EnemyConfigRecord
    {
        public int id;
        public string key;
        public string archetype;
        public string name;
        public int maxHealth;
        public float moveSpeed;
        public int shrineDamage;
        public float openRuneDamageMultiplier = 1f;
        public bool canBeImmobilizedBySeal = true;
        public bool despawnOnReachShrine = true;
        public string bodyColor = "#FFFFFFFF";

        public bool TryGetArchetype(out EnemyArchetype value)
        {
            return Enum.TryParse(archetype, out value);
        }

        public Color GetBodyColor(Color fallback)
        {
            if (!string.IsNullOrWhiteSpace(bodyColor) && ColorUtility.TryParseHtmlString(bodyColor, out var parsed))
            {
                return parsed;
            }

            return fallback;
        }
    }

    [Serializable]
    public sealed class WaveConfigRecord
    {
        public int id;
        public int stageId;
        public int waveIndex;
        public string name;
        public int spawnGroup;
        public bool clearRequired = true;
    }

    [Serializable]
    public sealed class SpawnConfigRecord
    {
        public int spawnGroup;
        public int enemyId;
        public int count;
        public float interval;
        public int pathIndex;
    }

    [Serializable]
    public sealed class BlessingConfigRecord
    {
        public string type;
        public string name;
        public string description;
        public float openDamageMultiplier;
        public float returnDamageMultiplier;
        public float smallSealAreaThreshold;
        public float smallSealMarkTickMultiplier;
        public float smallSealEdictDamageMultiplier;

        public bool TryGetType(out BlessingType value)
        {
            return Enum.TryParse(type, out value);
        }
    }

    [Serializable]
    public sealed class BattleBalanceConfig
    {
        public int blessingAfterWaveNumber = 3;
        public float wavePreviewSeconds = 0.25f;
        public float drawingSeconds = 0.15f;
        public float resolvedSeconds = 0.2f;
        public float cinnabarLength = 14f;
        public int shrineMaxHealth = 100;
        public int maxRuneForce = 100;
        public float strokeMaxLength = 14f;
        public float strokeMinSampleDistance = 0.1f;
        public float strokeSimplifyTolerance = 0.04f;
        public int strokeMaxSimplifiedPoints = 64;
        public int maxActivatedElementNodes = 2;
        public int openRuneBaseDamage = 10;
        public int openHitForceGain = 8;
        public float segmentCooldownSeconds = 0.35f;
        public float openSlowMultiplier = 0.8f;
        public float openSlowSeconds = 0.8f;
        public float duplicateTolerance = 0.12f;
        public float sealCloseDistance = 0.5f;
        public float sealMinimumArea = 1f;
        public int sealMinimumPointCount = 5;
        public float sealMarkTickSeconds = 1f;
        public float sealSlowMultiplier = 0.75f;
        public int sealImmobilizeMarks = 3;
        public float sealImmobilizeSeconds = 0.5f;
        public float fireDamagePerSecond = 3f;
        public float fireBurnSeconds = 2f;
        public float windKnockbackDistance = 0.5f;
        public float windCooldownSeconds = 1f;
        public int edictBaseDamage = 15;
        public int edictDamagePerMark = 8;
        public float edictPulseRadius = 0.55f;
        public float shrineAttackInterval = 0.7f;
        public int shrineAttackDamage = 5;
    }

    [Serializable]
    public sealed class BossConfigRecord
    {
        public int bossId = 9001;
        public float phasePreviewSeconds = 0.6f;
        public float phaseOneSwitchSeconds = 2.5f;
        public float phaseTwoDisableIntervalSeconds = 2.5f;
        public float phaseTwoDisableSeconds = 4f;
        public float phaseTwoSummonIntervalSeconds = 4f;
        public float phaseTwoHealthRatio = 0.65f;
        public float phaseThreeHealthRatio = 0.3f;
    }
}
