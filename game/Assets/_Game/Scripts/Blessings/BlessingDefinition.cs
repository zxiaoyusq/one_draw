using UnityEngine;

namespace OneStrokeDemon
{
    [CreateAssetMenu(fileName = "BlessingDefinition", menuName = "One Stroke Demon/Blessing Definition")]
    public sealed class BlessingDefinition : ScriptableObject
    {
        [SerializeField] private BlessingType blessingType = BlessingType.CinnabarFierce;
        [SerializeField] private string displayName = "Blessing";
        [SerializeField] private string description = "Effect";

        public BlessingType BlessingType => blessingType;
        public string DisplayName => displayName;
        public string Description => description;
    }
}
