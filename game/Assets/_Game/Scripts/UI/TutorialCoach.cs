using TMPro;
using UnityEngine;

namespace OneStrokeDemon
{
    // 新手提示控制器，根据战斗状态、符势和 Boss 阶段显示当前提示。
    public sealed class TutorialCoach : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text tipLabel;
        [SerializeField] private BattleBootstrap bootstrap;
        [SerializeField] private RuneForceController runeForce;
        [SerializeField] private BossPhaseController bossPhaseController;

        private bool sawForceReady;

        public bool IsVisible => panelRoot != null ? panelRoot.activeSelf : gameObject.activeSelf;
        public string CurrentTip => tipLabel == null ? string.Empty : tipLabel.text;

        public void Bind(BattleBootstrap targetBootstrap)
        {
            // 绑定战斗入口后立即按当前状态刷新提示，避免开局空白。
            bootstrap = targetBootstrap;
            ResolveReferences();
            ShowForState(bootstrap == null ? BattleState.Boot : bootstrap.StateMachine.Current);
        }

        public void ResetCoach()
        {
            sawForceReady = false;
            ShowForState(bootstrap == null ? BattleState.WavePreview : bootstrap.StateMachine.Current);
        }

        public void ShowTip(string tip)
        {
            if (tipLabel != null)
            {
                tipLabel.text = tip;
            }

            SetVisible(!string.IsNullOrEmpty(tip));
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            ResolveReferences();
        }

        private void OnEnable()
        {
            ResolveReferences();
            if (bootstrap != null)
            {
                bootstrap.StateMachine.StateChanged += HandleStateChanged;
            }

            if (runeForce != null)
            {
                runeForce.ForceChanged += HandleForceChanged;
            }
        }

        private void Start()
        {
            ShowForState(bootstrap == null ? BattleState.Boot : bootstrap.StateMachine.Current);
        }

        private void OnDisable()
        {
            if (bootstrap != null)
            {
                bootstrap.StateMachine.StateChanged -= HandleStateChanged;
            }

            if (runeForce != null)
            {
                runeForce.ForceChanged -= HandleForceChanged;
            }
        }

        private void Update()
        {
            if (bootstrap != null
                && bootstrap.StateMachine.Current == BattleState.BossCombat
                && bossPhaseController != null
                && bossPhaseController.Boss != null
                && bossPhaseController.Boss.CurrentPhase == BossPhase.PhaseThreeRing)
            {
                ShowTip("Close a seal around the Boss");
            }
        }

        private void HandleStateChanged(BattleState previous, BattleState current)
        {
            ShowForState(current);
        }

        private void HandleForceChanged(int current, int maximum)
        {
            // 符势首次满值时只提示一次，避免战斗中反复覆盖其它提示。
            if (sawForceReady || maximum <= 0 || current < maximum)
            {
                return;
            }

            sawForceReady = true;
            ShowTip("Edict is ready");
        }

        private void ShowForState(BattleState state)
        {
            // 教程文案直接跟随战斗状态切换，避免在主流程里散落提示逻辑。
            switch (state)
            {
                case BattleState.WavePreview:
                    ShowTip("Watch the gates");
                    break;
                case BattleState.Drawing:
                    ShowTip("Draw one stroke across the road");
                    break;
                case BattleState.WaveCombat:
                    ShowTip("Use Edict when Force is full");
                    break;
                case BattleState.BlessingChoice:
                    ShowTip("Choose one blessing");
                    break;
                case BattleState.BossPhasePreview:
                    ShowTip("Redraw for the Boss phase");
                    break;
                case BattleState.BossCombat:
                    ShowTip("Mark the Boss, then cast Edict");
                    break;
                case BattleState.Result:
                case BattleState.Victory:
                case BattleState.Defeat:
                    Hide();
                    break;
            }
        }

        private void ResolveReferences()
        {
            if (bootstrap == null)
            {
                bootstrap = FindAnyObjectByType<BattleBootstrap>();
            }

            if (runeForce == null)
            {
                runeForce = FindAnyObjectByType<RuneForceController>();
            }

            if (bossPhaseController == null)
            {
                bossPhaseController = FindAnyObjectByType<BossPhaseController>();
            }
        }

        private void SetVisible(bool visible)
        {
            var root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(visible);
        }
    }
}
