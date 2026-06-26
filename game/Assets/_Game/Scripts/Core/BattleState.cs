namespace OneStrokeDemon
{
    // MVP 战斗状态机的全部可见状态，按流程顺序分配枚举值便于调试日志阅读。
    public enum BattleState
    {
        Boot = 0,
        Menu = 10,
        WavePreview = 20,
        Drawing = 30,
        WaveCombat = 40,
        WaveResolved = 50,
        BlessingChoice = 60,
        BossPhasePreview = 70,
        BossCombat = 80,
        Victory = 90,
        Defeat = 100,
        Result = 110
    }
}
