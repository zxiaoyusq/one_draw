using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "One Stroke Demon/Enemy Config")]
    // 敌人配置数据，集中管理血量、速度、伤害和符线交互参数。
    public sealed class EnemyConfig : ScriptableObject
    {
        [SerializeField] private EnemyArchetype archetype = EnemyArchetype.PaperDemon;
        [SerializeField] private string displayName = "纸傀妖";
        [SerializeField] private int maxHealth = 20;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private int shrineDamage = 5;
        [SerializeField] private float openRuneDamageMultiplier = 1f;
        [SerializeField] private bool canBeImmobilizedBySeal = true;
        [SerializeField] private bool despawnOnReachShrine = true;
        [SerializeField] private Color bodyColor = Color.white;

        public EnemyArchetype Archetype => archetype;
        public string DisplayName => displayName;
        public int MaxHealth => Mathf.Max(1, maxHealth);
        public float MoveSpeed => Mathf.Max(0.01f, moveSpeed);
        public int ShrineDamage => Mathf.Max(0, shrineDamage);
        public float OpenRuneDamageMultiplier => Mathf.Max(0f, openRuneDamageMultiplier);
        public bool CanBeImmobilizedBySeal => canBeImmobilizedBySeal;
        public bool DespawnOnReachShrine => despawnOnReachShrine;
        public Color BodyColor => bodyColor;

        public void ApplyConfig(EnemyConfigRecord row)
        {
            // ScriptableObject 保留 Unity 引用身份，数值内容由 JSON 配置覆盖。
            if (row == null || !row.TryGetArchetype(out var parsed) || parsed != archetype)
            {
                return;
            }

            displayName = string.IsNullOrWhiteSpace(row.name) ? displayName : row.name;
            maxHealth = Mathf.Max(1, row.maxHealth);
            moveSpeed = Mathf.Max(0.01f, row.moveSpeed);
            shrineDamage = Mathf.Max(0, row.shrineDamage);
            openRuneDamageMultiplier = Mathf.Max(0f, row.openRuneDamageMultiplier);
            canBeImmobilizedBySeal = row.canBeImmobilizedBySeal;
            despawnOnReachShrine = row.despawnOnReachShrine;
            bodyColor = row.GetBodyColor(bodyColor);
        }
    }
}
