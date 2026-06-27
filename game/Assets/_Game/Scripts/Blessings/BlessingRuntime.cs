using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // 记录本局已选择的法诀，并集中提供各玩法模块查询法诀改动后的数值。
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

        public void ApplyConfig(GameplayConfigDatabase database)
        {
            // 法诀运行数值来自配置表；缺字段时保留 Inspector 兜底值。
            if (database == null)
            {
                return;
            }

            for (var i = 0; i < definitions.Length; i++)
            {
                if (definitions[i] == null)
                {
                    continue;
                }

                definitions[i].ApplyConfig(database.FindBlessing(definitions[i].BlessingType));
            }

            var fierce = database.FindBlessing(BlessingType.CinnabarFierce);
            if (fierce != null && fierce.openDamageMultiplier > 0f)
            {
                cinnabarFierceDamageMultiplier = fierce.openDamageMultiplier;
            }

            var returning = database.FindBlessing(BlessingType.ReturningEdict);
            if (returning != null && returning.returnDamageMultiplier > 0f)
            {
                returningEdictDamageMultiplier = returning.returnDamageMultiplier;
            }

            var smallSeal = database.FindBlessing(BlessingType.SmallSealArt);
            if (smallSeal == null)
            {
                return;
            }

            if (smallSeal.smallSealAreaThreshold > 0f)
            {
                smallSealAreaThreshold = smallSeal.smallSealAreaThreshold;
            }

            if (smallSeal.smallSealMarkTickMultiplier > 0f)
            {
                smallSealMarkTickMultiplier = smallSeal.smallSealMarkTickMultiplier;
            }

            if (smallSeal.smallSealEdictDamageMultiplier > 0f)
            {
                smallSealEdictDamageMultiplier = smallSeal.smallSealEdictDamageMultiplier;
            }
        }

        public bool SelectBlessing(BlessingType blessingType)
        {
            // MVP 只允许第 3 波后选择一次法诀，后续重复点击不会覆盖已有选择。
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
            // “朱砂烈”只影响开放符线基础伤害，不影响印记引爆或封阵规则。
            var damage = Mathf.Max(0, baseDamage);
            if (SelectedType != BlessingType.CinnabarFierce)
            {
                return damage;
            }

            return Mathf.Max(0, Mathf.RoundToInt(damage * Mathf.Max(0f, cinnabarFierceDamageMultiplier)));
        }

        public float ModifySealMarkTickSeconds(float baseTickSeconds, float sealArea)
        {
            // “小阵真诀”用更快 tick 表达小封阵的高风险高收益。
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
            // “回锋敕”的返回伤害由第一次命中伤害折算，避免重新计算目标状态导致双重引爆。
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
