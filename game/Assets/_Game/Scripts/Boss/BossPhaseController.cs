using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // Boss 遭遇战编排器，负责阶段预览、P2 禁线召唤、P3 封阵提示和胜利状态转发。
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

        public void ApplyConfig(GameplayConfigDatabase database)
        {
            // Boss 编排参数来自 BossConfig，召唤用纸傀配置继续复用敌人表。
            if (database == null)
            {
                return;
            }

            ResolveReferences();
            var bossRow = database.boss;
            if (bossRow != null)
            {
                phasePreviewSeconds = Mathf.Max(0f, bossRow.phasePreviewSeconds);
                phaseTwoDisableIntervalSeconds = Mathf.Max(0.1f, bossRow.phaseTwoDisableIntervalSeconds);
                phaseTwoDisableSeconds = Mathf.Max(0.1f, bossRow.phaseTwoDisableSeconds);
                phaseTwoSummonIntervalSeconds = Mathf.Max(0.1f, bossRow.phaseTwoSummonIntervalSeconds);
            }

            if (paperDemonConfig != null)
            {
                paperDemonConfig.ApplyConfig(database.FindEnemy(paperDemonConfig.Archetype));
            }
        }

        public void BeginEncounter()
        {
            // 普通 6 波结束后只允许启动一次 Boss 遭遇，避免重复订阅阶段事件。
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
            // 敕令和神龛补攻需要把 Boss 本体与召唤物合并进同一敌人列表。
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
            // 重开时必须撤销协程、事件和召唤物，保证下一局 Boss 从初始状态开始。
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
            // P2 召唤使用对象池和现有路径，避免 Boss 压力阶段频繁 Instantiate。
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
            // 普通波全部完成后自动进入 Boss；P2 的禁线和召唤只在非预览期推进。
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
            // P2 同时考察符线冗余和清杂能力：定期禁用高触发线段并补充纸傀妖。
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
            // 每次阶段切换都进入短预览，允许玩家按设计规则重画一笔。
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
            // 预览期暂停 Boss 移动并开放外部绘制权限，结束后回到 BossCombat。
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
            // 召唤物池按需创建，根节点挂在控制器下便于场景层级管理。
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
            // Boss 控制器跨多个任务逐步接入，保留运行时兜底查找以兼容测试场景。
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
