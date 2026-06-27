using TMPro;
using UnityEngine;

namespace OneStrokeDemon
{
    // Battle 场景的根启动器，负责把场景引用接入状态机和波次系统。
    public sealed class BattleBootstrap : MonoBehaviour
    {
        [SerializeField] private TMP_Text stateLabel;
        [SerializeField] private ShrineController shrine;
        [SerializeField] private WaypointPath[] enemyPaths;
        [SerializeField] private EnemyController paperDemonPrefab;
        [SerializeField] private EnemyConfig paperDemonConfig;
        [SerializeField] private WaveController waveController;
        [SerializeField] private BattleHud battleHud;
        [SerializeField] private BlessingRuntime blessingRuntime;
        [SerializeField] private BlessingPanel blessingPanel;

        public BattleStateMachine StateMachine { get; } = new BattleStateMachine();
        public ShrineController Shrine => shrine;
        public WaypointPath[] EnemyPaths => enemyPaths;
        public EnemyController PaperDemonPrefab => paperDemonPrefab;
        public EnemyConfig PaperDemonConfig => paperDemonConfig;
        public WaveController WaveController => waveController;
        public BattleHud BattleHud => battleHud;
        public BlessingRuntime BlessingRuntime => blessingRuntime;
        public BlessingPanel BlessingPanel => blessingPanel;

        private void Awake()
        {
            StateMachine.StateChanged += OnStateChanged;
        }

        private void Start()
        {
            // 有 WaveController 时由波次系统驱动首个状态；测试夹具缺失时退回基础预告状态。
            if (waveController != null)
            {
                waveController.Initialize(this);
                ApplyGameplayConfig();
                waveController.BeginRun();
                return;
            }

            ApplyGameplayConfig();
            StateMachine.TryEnter(BattleState.WavePreview);
        }

        private void OnDestroy()
        {
            StateMachine.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(BattleState previous, BattleState current)
        {
            // 灰盒阶段用文本和日志直接暴露状态流，方便 MCP 与 PlayMode 测试定位问题。
            if (stateLabel != null)
            {
                stateLabel.text = GetStateText(current);
            }

            Debug.Log($"Battle state changed: {previous} -> {current}");
        }

        private void ApplyGameplayConfig()
        {
            // 启动时统一注入导出的表格配置；缺失或校验失败时保留场景内兜底配置。
            var database = GameplayConfigService.Database;
            if (database == null)
            {
                return;
            }

            var balance = database.battleBalance;
            waveController?.ApplyConfig(database);
            shrine?.ApplyConfig(balance);
            blessingRuntime?.ApplyConfig(database);
            FindAnyObjectByType<StrokeInputController>()?.ApplyConfig(balance);
            FindAnyObjectByType<OpenRuneRuntime>()?.ApplyConfig(balance);
            FindAnyObjectByType<RuneForceController>()?.ApplyConfig(balance);
            FindAnyObjectByType<EdictController>()?.ApplyConfig(balance);
            FindAnyObjectByType<ShrineAutoAttack>()?.ApplyConfig(balance);
            FindAnyObjectByType<BossPhaseController>(FindObjectsInactive.Include)?.ApplyConfig(database);
            FindAnyObjectByType<InkNianBoss>(FindObjectsInactive.Include)?.ApplyConfig(database);
        }

        private static string GetStateText(BattleState state)
        {
            // 状态枚举保留英文用于日志和测试，屏幕显示转为中文。
            switch (state)
            {
                case BattleState.Boot:
                    return "启动";
                case BattleState.Menu:
                    return "菜单";
                case BattleState.WavePreview:
                    return "波次预告";
                case BattleState.Drawing:
                    return "画符";
                case BattleState.WaveCombat:
                    return "迎敌";
                case BattleState.WaveResolved:
                    return "清场";
                case BattleState.BlessingChoice:
                    return "选择法诀";
                case BattleState.BossPhasePreview:
                    return "Boss 换阶段";
                case BattleState.BossCombat:
                    return "Boss 战";
                case BattleState.Victory:
                    return "胜利";
                case BattleState.Defeat:
                    return "失败";
                case BattleState.Result:
                    return "结算";
                default:
                    return state.ToString();
            }
        }
    }
}
