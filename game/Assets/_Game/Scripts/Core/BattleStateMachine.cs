using System;

namespace OneStrokeDemon
{
    public sealed class BattleStateMachine
    {
        public BattleState Current { get; private set; } = BattleState.Boot;

        public event Action<BattleState, BattleState> StateChanged;

        public bool TryEnter(BattleState next)
        {
            if (next == Current)
            {
                return false;
            }

            var previous = Current;
            Current = next;
            StateChanged?.Invoke(previous, Current);
            return true;
        }
    }
}
