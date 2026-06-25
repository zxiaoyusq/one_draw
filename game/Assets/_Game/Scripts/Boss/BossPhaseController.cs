using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class BossPhaseController : MonoBehaviour
    {
        private readonly List<EnemyController> summons = new List<EnemyController>();

        [SerializeField] private BattleBootstrap bootstrap;
        [SerializeField] private WaveController waveController;
        [SerializeField] private InkNianBoss boss;
        [SerializeField] private StrokeInputController strokeInput;
        [SerializeField] private OpenRuneRuntime runeRuntime;
        [SerializeField] private BossHealthBar bossHealthBar;
        [SerializeField] private GameObject sealPrompt;
        [SerializeField] private EnemyController paperDemonPrefab;
        [SerializeField] private EnemyConfig paperDemonConfig;
        [SerializeField] private WaypointPath[] summonPaths = System.Array.Empty<WaypointPath>();
        [SerializeField] private ShrineController shrine;
        [SerializeField] private float phasePreviewSeconds = 0.6f;
        [SerializeField] private float phaseTwoDisableIntervalSeconds = 2.5f;
        [SerializeField] private float phaseTwoDisableSeconds = 4f;
        [SerializeField] private float phaseTwoSummonIntervalSeconds = 4f;

        private ObjectPool<EnemyController> summonPool;
        private Transform summonPoolRoot;
        private Coroutine phasePreviewCoroutine;
        private float nextDisableTime;
        private float nextSummonTime;
        private int nextSummonPathIndex;

        public bool EncounterStarted { get; private set; }
        public bool IsInPhasePreview { get; private set; }
        public int DisabledSegmentCount { get; private set; }
        public int SummonedCount { get; private set; }
        public int ActiveSummonCount => summons.Count;
        public bool IsSealPromptVisible => sealPrompt != null && sealPrompt.activeSelf;
        public InkNianBoss Boss => boss;

        public void BeginEncounter()
        {
            ResolveReferences();
            if (EncounterStarted || boss == null)
            {
                return;
            }

            EncounterStarted = true;
            boss.PhaseChanged += HandleBossPhaseChanged;
            SetSealPromptVisible(false);
            boss.BeginEncounter();
            bossHealthBar?.Bind(boss);
        }

        public void CopyActiveBossEnemies(List<EnemyController> buffer)
        {
            if (buffer == null)
            {
                return;
            }

            if (boss != null && boss.IsEncounterActive && boss.Enemy != null && boss.Enemy.isActiveAndEnabled)
            {
                buffer.Add(boss.Enemy);
            }

            for (var i = summons.Count - 1; i >= 0; i--)
            {
                var summon = summons[i];
                if (summon == null || !summon.isActiveAndEnabled)
                {
                    summons.RemoveAt(i);
                    continue;
                }

                buffer.Add(summon);
            }
        }

        public void ResetEncounter()
        {
            if (phasePreviewCoroutine != null)
            {
                StopCoroutine(phasePreviewCoroutine);
                phasePreviewCoroutine = null;
            }

            if (boss != null)
            {
                boss.PhaseChanged -= HandleBossPhaseChanged;
                boss.ResetEncounter();
            }

            for (var i = summons.Count - 1; i >= 0; i--)
            {
                var summon = summons[i];
                if (summon == null)
                {
                    continue;
                }

                summon.ReachedShrine -= HandleSummonRemoved;
                summon.Died -= HandleSummonRemoved;
                summon.Despawn();
            }

            summons.Clear();
            EncounterStarted = false;
            IsInPhasePreview = false;
            DisabledSegmentCount = 0;
            SummonedCount = 0;
            nextDisableTime = 0f;
            nextSummonTime = 0f;
            nextSummonPathIndex = 0;
            strokeInput?.SetExternalDrawingAllowed(false);
            bossHealthBar?.Hide();
            SetSealPromptVisible(false);
        }

        public EnemyController SummonPaperDemon()
        {
            ResolveReferences();
            if (paperDemonPrefab == null || paperDemonConfig == null || shrine == null || summonPaths == null || summonPaths.Length == 0)
            {
                return null;
            }

            EnsureSummonPool();
            var enemy = summonPool.Get();
            var path = summonPaths[nextSummonPathIndex % summonPaths.Length];
            nextSummonPathIndex++;
            enemy.ReachedShrine += HandleSummonRemoved;
            enemy.Died += HandleSummonRemoved;
            enemy.Spawn(paperDemonConfig, path, shrine, summonPool);
            summons.Add(enemy);
            SummonedCount++;
            return enemy;
        }

        private void Awake()
        {
            ResolveReferences();
            bossHealthBar?.Hide();
            SetSealPromptVisible(false);
        }

        private void Update()
        {
            ResolveReferences();
            if (!EncounterStarted && waveController != null && waveController.IsRunComplete)
            {
                BeginEncounter();
            }

            if (!EncounterStarted || boss == null || boss.CurrentPhase != BossPhase.PhaseTwoDevour || IsInPhasePreview)
            {
                return;
            }

            TickPhaseTwoRules();
        }

        private void OnDestroy()
        {
            if (boss != null)
            {
                boss.PhaseChanged -= HandleBossPhaseChanged;
            }
        }

        private void TickPhaseTwoRules()
        {
            if (runeRuntime != null && Time.time >= nextDisableTime)
            {
                if (runeRuntime.TryDisableMostTriggeredSegment(phaseTwoDisableSeconds, Time.time))
                {
                    DisabledSegmentCount++;
                }

                nextDisableTime = Time.time + Mathf.Max(0.1f, phaseTwoDisableIntervalSeconds);
            }

            if (Time.time >= nextSummonTime)
            {
                SummonPaperDemon();
                nextSummonTime = Time.time + Mathf.Max(0.1f, phaseTwoSummonIntervalSeconds);
            }
        }

        private void HandleBossPhaseChanged(BossPhase previous, BossPhase current)
        {
            if (current == BossPhase.Defeated)
            {
                IsInPhasePreview = false;
                strokeInput?.SetExternalDrawingAllowed(false);
                bossHealthBar?.Hide();
                SetSealPromptVisible(false);
                bootstrap?.StateMachine.TryEnter(BattleState.Victory);
                return;
            }

            SetSealPromptVisible(current == BossPhase.PhaseThreeRing);
            nextDisableTime = Time.time + Mathf.Max(0.1f, phaseTwoDisableIntervalSeconds);
            nextSummonTime = Time.time + Mathf.Max(0.1f, phaseTwoSummonIntervalSeconds);
            if (phasePreviewCoroutine != null)
            {
                StopCoroutine(phasePreviewCoroutine);
            }

            phasePreviewCoroutine = StartCoroutine(RunPhasePreview());
        }

        private IEnumerator RunPhasePreview()
        {
            IsInPhasePreview = true;
            boss?.SetMovementPaused(true);
            bootstrap?.StateMachine.TryEnter(BattleState.BossPhasePreview);
            strokeInput?.SetExternalDrawingAllowed(true);
            strokeInput?.Redraw();
            bossHealthBar?.Show();

            var elapsed = 0f;
            while (elapsed < phasePreviewSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            strokeInput?.SetExternalDrawingAllowed(false);
            boss?.SetMovementPaused(false);
            bootstrap?.StateMachine.TryEnter(BattleState.BossCombat);
            IsInPhasePreview = false;
        }

        private void HandleSummonRemoved(EnemyController enemy)
        {
            if (enemy != null)
            {
                enemy.ReachedShrine -= HandleSummonRemoved;
                enemy.Died -= HandleSummonRemoved;
                summons.Remove(enemy);
            }
        }

        private void EnsureSummonPool()
        {
            if (summonPool != null)
            {
                return;
            }

            if (summonPoolRoot == null)
            {
                var root = new GameObject("BossSummonPool");
                root.transform.SetParent(transform, false);
                summonPoolRoot = root.transform;
            }

            summonPool = new ObjectPool<EnemyController>(paperDemonPrefab, summonPoolRoot);
        }

        private void ResolveReferences()
        {
            if (bootstrap == null)
            {
                bootstrap = GetComponent<BattleBootstrap>();
            }

            if (waveController == null)
            {
                waveController = GetComponent<WaveController>();
            }

            if (runeRuntime == null)
            {
                runeRuntime = FindAnyObjectByType<OpenRuneRuntime>();
            }

            if (strokeInput == null)
            {
                strokeInput = FindAnyObjectByType<StrokeInputController>();
            }

            if (bossHealthBar == null)
            {
                bossHealthBar = FindAnyObjectByType<BossHealthBar>(FindObjectsInactive.Include);
            }

            if (sealPrompt == null)
            {
                var promptTransform = transform.Find("BossSealPrompt");
                if (promptTransform == null)
                {
                    promptTransform = GameObject.Find("BossSealPrompt")?.transform;
                }

                sealPrompt = promptTransform == null ? null : promptTransform.gameObject;
            }

            if (shrine == null && bootstrap != null)
            {
                shrine = bootstrap.Shrine;
            }

            if (paperDemonPrefab == null && bootstrap != null)
            {
                paperDemonPrefab = bootstrap.PaperDemonPrefab;
            }

            if (paperDemonConfig == null && bootstrap != null)
            {
                paperDemonConfig = bootstrap.PaperDemonConfig;
            }
        }

        private void SetSealPromptVisible(bool visible)
        {
            if (sealPrompt != null)
            {
                sealPrompt.SetActive(visible);
            }
        }
    }
}
