using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "One Stroke Demon/Wave Config")]
    public sealed class WaveConfig : ScriptableObject
    {
        [SerializeField] private string displayName = "Wave";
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
                    if (spawnSequences[i] != null)
                    {
                        total += spawnSequences[i].Count;
                    }
                }

                return total;
            }
        }
    }
}
