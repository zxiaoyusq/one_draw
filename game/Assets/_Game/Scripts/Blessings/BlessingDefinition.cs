using UnityEngine;

namespace OneStrokeDemon
{
    // 法诀的静态展示数据，供第 3 波后的三选一面板读取名称和描述。
    [CreateAssetMenu(fileName = "BlessingDefinition", menuName = "One Stroke Demon/Blessing Definition")]
    public sealed class BlessingDefinition : ScriptableObject
    {
        [SerializeField] private BlessingType blessingType = BlessingType.CinnabarFierce;
        [SerializeField] private string displayName = "法诀";
        [SerializeField] private string description = "法诀效果";

        public BlessingType BlessingType => blessingType;
        public string DisplayName => displayName;
        public string Description => description;

        public void ApplyConfig(BlessingConfigRecord row)
        {
            // 法诀资产用于绑定按钮顺序，展示文案由配置表覆盖。
            if (row == null || !row.TryGetType(out var parsed) || parsed != blessingType)
            {
                return;
            }

            displayName = string.IsNullOrWhiteSpace(row.name) ? displayName : row.name;
            description = string.IsNullOrWhiteSpace(row.description) ? description : row.description;
        }
    }
}
