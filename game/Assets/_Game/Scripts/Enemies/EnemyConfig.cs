using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "One Stroke Demon/Enemy Config")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [SerializeField] private EnemyArchetype archetype = EnemyArchetype.PaperDemon;
        [SerializeField] private string displayName = "Paper Demon";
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
    }
}
