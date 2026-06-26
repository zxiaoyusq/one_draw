using System;

namespace OneStrokeDemon
{
    // 极简状态机，只负责状态切换和通知；具体副作用留给各控制器监听处理。
    public sealed class BattleStateMachine
    {
        public BattleState Current { get; private set; } = BattleState.Boot;

        public event Action<BattleState, BattleState> StateChanged;

        public bool TryEnter(BattleState next)
        {
            // 重复进入同一状态视为无效切换，避免监听方重复执行进入逻辑。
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
