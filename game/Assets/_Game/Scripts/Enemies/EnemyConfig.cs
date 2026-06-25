using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "One Stroke Demon/Enemy Config")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [SerializeField] private string displayName = "Paper Demon";
        [SerializeField] private int maxHealth = 20;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private int shrineDamage = 5;

        public string DisplayName => displayName;
        public int MaxHealth => Mathf.Max(1, maxHealth);
        public float MoveSpeed => Mathf.Max(0.01f, moveSpeed);
        public int ShrineDamage => Mathf.Max(0, shrineDamage);
    }
}
