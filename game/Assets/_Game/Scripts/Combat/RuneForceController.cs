using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 符势控制器，集中维护敕令能量的获得、消耗和 HUD 同步。
    public sealed class RuneForceController : MonoBehaviour
    {
        [SerializeField] private BattleHud hud;
        [SerializeField] private int maxForce = 100;

        public event Action<int, int> ForceChanged;

        public int CurrentForce { get; private set; }
        public int MaxForce => Mathf.Max(1, maxForce);
        public bool IsReady => CurrentForce >= MaxForce;

        public void ApplyConfig(BattleBalanceConfig config)
        {
            // 符势上限由配置表控制，当前符势作为运行时状态重置到合法区间。
            if (config == null)
            {
                return;
            }

            maxForce = Mathf.Max(1, config.maxRuneForce);
            CurrentForce = Mathf.Clamp(CurrentForce, 0, MaxForce);
            PublishForceChanged();
        }

        public void BindHud(BattleHud battleHud)
        {
            hud = battleHud;
            PublishForceChanged();
        }

        public bool Gain(int amount)
        {
            // 非正数输入不产生符势，避免外部误调用造成状态抖动。
            if (amount <= 0)
            {
                return false;
            }

            var next = Mathf.Clamp(CurrentForce + amount, 0, MaxForce);
            if (next == CurrentForce)
            {
                return false;
            }

            CurrentForce = next;
            PublishForceChanged();
            return true;
        }

        public bool TrySpendFull()
        {
            // 敕令必须满符势才能释放，释放后一次性清空。
            if (!IsReady)
            {
                return false;
            }

            CurrentForce = 0;
            PublishForceChanged();
            return true;
        }

        public void ResetForce()
        {
            if (CurrentForce == 0)
            {
                PublishForceChanged();
                return;
            }

            CurrentForce = 0;
            PublishForceChanged();
        }

        private void Awake()
        {
            PublishForceChanged();
        }

        private void PublishForceChanged()
        {
            // HUD 和监听者共用同一个发布点，保证显示与逻辑状态一致。
            hud?.SetForce(CurrentForce, MaxForce);
            ForceChanged?.Invoke(CurrentForce, MaxForce);
        }
    }
}
