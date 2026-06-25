using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    public sealed class BattleFlowController : MonoBehaviour
    {
        [SerializeField] private BattleBootstrap bootstrap;
        [SerializeField] private WaveController waveController;
        [SerializeField] private BossPhaseController bossPhaseController;
        [SerializeField] private ShrineController shrine;
        [SerializeField] private RuneForceController runeForce;
        [SerializeField] private OpenRuneRuntime runeRuntime;
        [SerializeField] private StrokeInputController strokeInput;
        [SerializeField] private EdictController edictController;
        [SerializeField] private BlessingRuntime blessingRuntime;
        [SerializeField] private ResultPanel resultPanel;
        [SerializeField] private TutorialCoach tutorialCoach;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button muteButton;
        [SerializeField] private Button restartButton;

        private bool listenersRegistered;
        private bool resolved;
        private float previousTimeScale = 1f;
        private float runStartTime;
        private float cinnabarRatioTotal;
        private int cinnabarSamples;
        private int observedCastCount;
        private int maxEdictTargets;

        public bool IsPaused { get; private set; }
        public bool IsMuted { get; private set; }
        public bool IsResolved => resolved;
        public bool LastResultWasVictory { get; private set; }
        public string LastFailureReason { get; private set; } = string.Empty;
        public int RestartCount { get; private set; }
        public int MaxEdictTargets => maxEdictTargets;
        public float AverageCinnabarRatio => cinnabarSamples <= 0 ? 0f : cinnabarRatioTotal / cinnabarSamples;

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            AudioListener.volume = IsMuted ? 0f : 1f;
        }

        public void RestartRun()
        {
            RestoreTimeScale();
            resolved = false;
            IsPaused = false;
            LastFailureReason = string.Empty;
            RestartCount++;

            resultPanel?.Hide();
            bossPhaseController?.ResetEncounter();
            runeRuntime?.ClearSegments();
            runeForce?.ResetForce();
            strokeInput?.Redraw();
            blessingRuntime?.ResetSelection();
            BeginMetrics();
            waveController?.RestartRun();
            tutorialCoach?.ResetCoach();
        }

        private void Awake()
        {
            ResolveReferences();
            RegisterListeners();
            BeginMetrics();
            resultPanel?.Hide();
        }

        private void Start()
        {
            ResolveReferences();
            tutorialCoach?.Bind(bootstrap);
        }

        private void Update()
        {
            ObserveEdictMetrics();
            if (!resolved && shrine != null && shrine.CurrentHealth <= 0)
            {
                ResolveDefeat(GetFailureReason());
            }
        }

        private void OnDestroy()
        {
            UnregisterListeners();
            RestoreTimeScale();
        }

        private void RegisterListeners()
        {
            if (listenersRegistered)
            {
                return;
            }

            if (bootstrap != null)
            {
                bootstrap.StateMachine.StateChanged += HandleStateChanged;
            }

            if (shrine != null)
            {
                shrine.HealthChanged += HandleShrineHealthChanged;
            }

            if (strokeInput != null)
            {
                strokeInput.StrokeConfirmed += HandleStrokeConfirmed;
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(TogglePause);
            }

            if (muteButton != null)
            {
                muteButton.onClick.AddListener(ToggleMute);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartRun);
            }

            if (resultPanel != null)
            {
                resultPanel.RestartRequested += RestartRun;
                resultPanel.MenuRequested += LoadMainMenu;
            }

            listenersRegistered = true;
        }

        private void UnregisterListeners()
        {
            if (!listenersRegistered)
            {
                return;
            }

            if (bootstrap != null)
            {
                bootstrap.StateMachine.StateChanged -= HandleStateChanged;
            }

            if (shrine != null)
            {
                shrine.HealthChanged -= HandleShrineHealthChanged;
            }

            if (strokeInput != null)
            {
                strokeInput.StrokeConfirmed -= HandleStrokeConfirmed;
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveListener(TogglePause);
            }

            if (muteButton != null)
            {
                muteButton.onClick.RemoveListener(ToggleMute);
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(RestartRun);
            }

            if (resultPanel != null)
            {
                resultPanel.RestartRequested -= RestartRun;
                resultPanel.MenuRequested -= LoadMainMenu;
            }

            listenersRegistered = false;
        }

        private void HandleStateChanged(BattleState previous, BattleState current)
        {
            if (!resolved && current == BattleState.Victory)
            {
                ResolveVictory();
            }
        }

        private void HandleShrineHealthChanged(int current, int maximum)
        {
            if (!resolved && current <= 0)
            {
                ResolveDefeat(GetFailureReason());
            }
        }

        private void HandleStrokeConfirmed(RuneStroke stroke)
        {
            if (stroke == null || strokeInput == null || strokeInput.MaxLength <= 0f)
            {
                return;
            }

            var remaining = Mathf.Clamp01((strokeInput.MaxLength - stroke.Length) / strokeInput.MaxLength);
            cinnabarRatioTotal += remaining;
            cinnabarSamples++;
        }

        private void ObserveEdictMetrics()
        {
            if (edictController == null || edictController.CastCount == observedCastCount)
            {
                return;
            }

            observedCastCount = edictController.CastCount;
            maxEdictTargets = Mathf.Max(maxEdictTargets, edictController.LastAffectedEnemyCount);
        }

        private void ResolveVictory()
        {
            ResolveGame(true, "Boss sealed.");
        }

        private void ResolveDefeat(string reason)
        {
            ResolveGame(false, reason);
        }

        private void ResolveGame(bool victory, string reason)
        {
            if (resolved)
            {
                return;
            }

            resolved = true;
            LastResultWasVictory = victory;
            LastFailureReason = victory ? string.Empty : reason;
            FreezeGameplay();

            if (bootstrap != null)
            {
                bootstrap.StateMachine.TryEnter(victory ? BattleState.Victory : BattleState.Defeat);
            }

            resultPanel?.Show(
                victory,
                shrine == null ? 0 : shrine.CurrentHealth,
                shrine == null ? 1 : shrine.MaxHealth,
                AverageCinnabarRatio,
                maxEdictTargets,
                Time.time - runStartTime,
                reason);

            bootstrap?.StateMachine.TryEnter(BattleState.Result);
        }

        private void SetPaused(bool paused)
        {
            if (resolved || IsPaused == paused)
            {
                return;
            }

            IsPaused = paused;
            if (paused)
            {
                previousTimeScale = Time.timeScale <= 0f ? 1f : Time.timeScale;
                Time.timeScale = 0f;
                waveController?.SetPaused(true);
                bossPhaseController?.Boss?.SetMovementPaused(true);
                return;
            }

            RestoreTimeScale();
            waveController?.SetPaused(false);
            bossPhaseController?.Boss?.SetMovementPaused(false);
        }

        private void FreezeGameplay()
        {
            IsPaused = true;
            previousTimeScale = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            waveController?.SetPaused(true);
            bossPhaseController?.Boss?.SetMovementPaused(true);
        }

        private void RestoreTimeScale()
        {
            Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
        }

        private void BeginMetrics()
        {
            runStartTime = Time.time;
            cinnabarRatioTotal = 0f;
            cinnabarSamples = 0;
            observedCastCount = edictController == null ? 0 : edictController.CastCount;
            maxEdictTargets = 0;
        }

        private string GetFailureReason()
        {
            if (waveController != null && waveController.CurrentWaveNumber >= 4)
            {
                return "Ironclad demons need marks before Edict.";
            }

            return "Draw across roads earlier to protect the shrine.";
        }

        private void LoadMainMenu()
        {
            RestoreTimeScale();
            SceneManager.LoadScene(MvpSceneNames.MainMenu);
        }

        private void ResolveReferences()
        {
            if (bootstrap == null)
            {
                bootstrap = GetComponent<BattleBootstrap>();
            }

            if (bootstrap == null)
            {
                bootstrap = FindAnyObjectByType<BattleBootstrap>();
            }

            if (waveController == null)
            {
                waveController = bootstrap == null ? null : bootstrap.WaveController;
            }

            if (bossPhaseController == null)
            {
                bossPhaseController = GetComponent<BossPhaseController>();
            }

            if (bossPhaseController == null)
            {
                bossPhaseController = FindAnyObjectByType<BossPhaseController>();
            }

            if (shrine == null)
            {
                shrine = bootstrap == null ? null : bootstrap.Shrine;
            }

            if (runeForce == null)
            {
                runeForce = GetComponent<RuneForceController>();
            }

            if (runeRuntime == null)
            {
                runeRuntime = FindAnyObjectByType<OpenRuneRuntime>();
            }

            if (strokeInput == null)
            {
                strokeInput = FindAnyObjectByType<StrokeInputController>();
            }

            if (edictController == null)
            {
                edictController = GetComponent<EdictController>();
            }

            if (blessingRuntime == null)
            {
                blessingRuntime = GetComponent<BlessingRuntime>();
            }

            if (resultPanel == null)
            {
                resultPanel = FindAnyObjectByType<ResultPanel>(FindObjectsInactive.Include);
            }

            if (tutorialCoach == null)
            {
                tutorialCoach = FindAnyObjectByType<TutorialCoach>(FindObjectsInactive.Include);
            }
        }
    }
}
