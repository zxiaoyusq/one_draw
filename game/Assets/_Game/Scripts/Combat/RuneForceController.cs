using System;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class RuneForceController : MonoBehaviour
    {
        [SerializeField] private BattleHud hud;
        [SerializeField] private int maxForce = 100;

        public event Action<int, int> ForceChanged;

        public int CurrentForce { get; private set; }
        public int MaxForce => Mathf.Max(1, maxForce);
        public bool IsReady => CurrentForce >= MaxForce;

        public void BindHud(BattleHud battleHud)
        {
            hud = battleHud;
            PublishForceChanged();
        }

        public bool Gain(int amount)
        {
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
            hud?.SetForce(CurrentForce, MaxForce);
            ForceChanged?.Invoke(CurrentForce, MaxForce);
        }
    }
}
