namespace OneStrokeDemon
{
    // 集中维护场景名和路径，避免按钮、测试、构建设置中出现散落字符串。
    public static class MvpSceneNames
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string Battle = "Battle_MVP";

        public const string BootPath = "Assets/_Game/Scenes/Boot.unity";
        public const string MainMenuPath = "Assets/_Game/Scenes/MainMenu.unity";
        public const string BattlePath = "Assets/_Game/Scenes/Battle_MVP.unity";
    }
}
