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
                waveController.BeginRun();
                return;
            }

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
                stateLabel.text = current.ToString();
            }

            Debug.Log($"Battle state changed: {previous} -> {current}");
        }
    }
}
