using TMPro;
using UnityEngine;

namespace OneStrokeDemon
{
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
            if (stateLabel != null)
            {
                stateLabel.text = current.ToString();
            }

            Debug.Log($"Battle state changed: {previous} -> {current}");
        }
    }
}
