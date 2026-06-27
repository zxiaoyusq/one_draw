using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "One Stroke Demon/Wave Config")]
    // 波次配置资源，按多个刷怪序列组合出一波敌人。
    public sealed class WaveConfig : ScriptableObject
    {
        [SerializeField] private string displayName = "波次";
        [SerializeField] private SpawnSequence[] spawnSequences = new SpawnSequence[0];

        public string DisplayName => displayName;
        public SpawnSequence[] SpawnSequences => spawnSequences;

        public int TotalEnemyCount
        {
            get
            {
                var total = 0;
                for (var i = 0; i < spawnSequences.Length; i++)
                {
                    // 空序列允许存在，便于编辑器中临时占位而不影响统计。
                    if (spawnSequences[i] != null)
                    {
                        total += spawnSequences[i].Count;
                    }
                }

                return total;
            }
        }

        public void ApplyConfig(WaveConfigRecord row, SpawnSequence[] sequences)
        {
            // WaveConfig 只保留 Unity 资产身份，波次名和刷怪内容来自 JSON。
            if (row == null)
            {
                return;
            }

            displayName = string.IsNullOrWhiteSpace(row.name) ? displayName : row.name;
            spawnSequences = sequences ?? new SpawnSequence[0];
        }
    }
}
