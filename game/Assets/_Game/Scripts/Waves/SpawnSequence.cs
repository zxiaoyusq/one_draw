using System;
using UnityEngine;

namespace OneStrokeDemon
{
    [Serializable]
    // 单段刷怪序列，定义敌人类型、数量、间隔和使用的路径。
    public sealed class SpawnSequence
    {
        [SerializeField] private EnemyConfig enemyConfig;
        [SerializeField] private int count = 1;
        [SerializeField] private float intervalSeconds = 0.25f;
        [SerializeField] private int pathIndex;

        public EnemyConfig EnemyConfig => enemyConfig;
        public int Count => Mathf.Max(0, count);
        public float IntervalSeconds => Mathf.Max(0f, intervalSeconds);
        public int PathIndex => Mathf.Max(0, pathIndex);
    }
}
