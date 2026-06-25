using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class BlessingRuntime : MonoBehaviour
    {
        [SerializeField] private BlessingDefinition[] definitions = Array.Empty<BlessingDefinition>();
        [SerializeField] private float cinnabarFierceDamageMultiplier = 1.25f;
        [SerializeField] private float returningEdictDamageMultiplier = 0.5f;
        [SerializeField] private float smallSealAreaThreshold = 2.5f;
        [SerializeField] private float smallSealMarkTickMultiplier = 0.6f;
        [SerializeField] private float smallSealEdictDamageMultiplier = 1.4f;

        public event Action<BlessingType> BlessingSelected;

        public IReadOnlyList<BlessingDefinition> Definitions => definitions;
        public BlessingType SelectedType { get; private set; }
        public bool HasSelected => SelectedType != BlessingType.None;
        public float SmallSealAreaThreshold => Mathf.Max(0.1f, smallSealAreaThreshold);

        public void SetDefinitions(BlessingDefinition[] blessingDefinitions)
        {
            definitions = blessingDefinitions ?? Array.Empty<BlessingDefinition>();
        }

        public bool SelectBlessing(BlessingType blessingType)
        {
            if (blessingType == BlessingType.None || HasSelected)
            {
                return false;
            }

            SelectedType = blessingType;
            BlessingSelected?.Invoke(SelectedType);
            return true;
        }

        public void ResetSelection()
        {
            SelectedType = BlessingType.None;
        }

        public int ModifyOpenRuneDamage(int baseDamage)
        {
            var damage = Mathf.Max(0, baseDamage);
            if (SelectedType != BlessingType.CinnabarFierce)
            {
                return damage;
            }

            return Mathf.Max(0, Mathf.RoundToInt(damage * Mathf.Max(0f, cinnabarFierceDamageMultiplier)));
        }

        public float ModifySealMarkTickSeconds(float baseTickSeconds, float sealArea)
        {
            var tick = Mathf.Max(0.05f, baseTickSeconds);
            if (SelectedType != BlessingType.SmallSealArt || !IsSmallSeal(sealArea))
            {
                return tick;
            }

            return Mathf.Max(0.05f, tick * Mathf.Clamp(smallSealMarkTickMultiplier, 0.05f, 1f));
        }

        public float GetSealEdictDamageMultiplier(float sealArea)
        {
            if (SelectedType == BlessingType.SmallSealArt && IsSmallSeal(sealArea))
            {
                return Mathf.Max(0f, smallSealEdictDamageMultiplier);
            }

            return 1f;
        }

        public bool ShouldReturnOpenEdict()
        {
            return SelectedType == BlessingType.ReturningEdict;
        }

        public int CalculateReturningEdictDamage(int firstPassDamage)
        {
            if (!ShouldReturnOpenEdict())
            {
                return 0;
            }

            return Mathf.Max(0, Mathf.RoundToInt(Mathf.Max(0, firstPassDamage) * Mathf.Max(0f, returningEdictDamageMultiplier)));
        }

        public BlessingDefinition GetDefinition(int index)
        {
            if (definitions == null || index < 0 || index >= definitions.Length)
            {
                return null;
            }

            return definitions[index];
        }

        private bool IsSmallSeal(float sealArea)
        {
            return sealArea > 0f && sealArea < SmallSealAreaThreshold;
        }
    }
}
