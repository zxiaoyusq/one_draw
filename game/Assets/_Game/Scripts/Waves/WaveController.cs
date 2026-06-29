using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // 波次控制器，驱动预览、绘制、刷怪、结算和祝福选择流程。
    public sealed class WaveController : MonoBehaviour
    {
        [SerializeField] private WaveConfig[] waves = new WaveConfig[0];
        [SerializeField] private EnemyController enemyPrefab;
        [SerializeField] private EnemyConfig defaultEnemyConfig;
        [SerializeField] private WaypointPath[] enemyPaths = new WaypointPath[0];
        [SerializeField] private ShrineController shrine;
        [SerializeField] private BattleHud hud;
        [SerializeField] private StrokeInputController strokeInput;
        [SerializeField] private BlessingRuntime blessingRuntime;
        [SerializeField] private BlessingPanel blessingPanel;
        [SerializeField] private int blessingAfterWaveNumber = 3;
        [SerializeField] private float previewSeconds = 0.25f;
        [SerializeField] private float drawingSeconds = 0.15f;
        [SerializeField] private float resolvedSeconds = 0.2f;
        [SerializeField] private float cinnabarLength = 14f;

        private readonly List<EnemyController> activeEnemies = new List<EnemyController>();
        private readonly List<SpawnConfigRecord> spawnConfigBuffer = new List<SpawnConfigRecord>();
        private readonly List<EnemyConfig> enemyConfigBuffer = new List<EnemyConfig>();
        private ObjectPool<EnemyController> enemyPool;
        private BattleStateMachine stateMachine;
        private Coroutine runCoroutine;
        private Transform poolRoot;
        private WaveConfig currentWave;
        private int currentWaveTotalEnemies;
        private int spawnedInCurrentWave;
        private bool blessingOffered;
        private bool strokeConfirmedForCurrentWave;
        private bool strokeInputListenerRegistered;

        public int RunId { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsRunComplete { get; private set; }
        public bool DrawingEnabled { get; private set; }
        public bool SpawningEnabled { get; private set; }
        public int CurrentWaveIndex { get; private set; } = -1;
        public int CurrentWaveNumber => CurrentWaveIndex < 0 ? 0 : CurrentWaveIndex + 1;
        public int TotalWaves => waves == null ? 0 : waves.Length;
        public int ActiveEnemyCount => activeEnemies.Count;
        public IReadOnlyList<EnemyController> ActiveEnemies => activeEnemies;
        public int SpawnedEnemyCount { get; private set; }
        public int ReturnedEnemyCount { get; private set; }
        public int WaveStartedCount { get; private set; }
        public int WaveResolvedCount { get; private set; }
        public bool BlessingChoicePending => stateMachine != null
            && stateMachine.Current == BattleState.BlessingChoice
            && blessingRuntime != null
            && !blessingRuntime.HasSelected;
        public int ConfiguredEnemyCount
        {
            get
            {
                var total = 0;
                if (waves == null)
                {
                    return total;
                }

                for (var i = 0; i < waves.Length; i++)
                {
                    if (waves[i] != null)
                    {
                        total += waves[i].TotalEnemyCount;
                    }
                }

                return total;
            }
        }

        public void Initialize(BattleBootstrap bootstrap)
        {
            // BattleBootstrap 负责场景装配，这里只补齐缺失引用。
            stateMachine = bootstrap.StateMachine;

            if (shrine == null)
            {
                shrine = bootstrap.Shrine;
            }

            if ((enemyPaths == null || enemyPaths.Length == 0) && bootstrap.EnemyPaths != null)
            {
                enemyPaths = bootstrap.EnemyPaths;
            }

            if (enemyPrefab == null)
            {
                enemyPrefab = bootstrap.PaperDemonPrefab;
            }

            if (defaultEnemyConfig == null)
            {
                defaultEnemyConfig = bootstrap.PaperDemonConfig;
            }

            if (hud == null)
            {
                hud = bootstrap.BattleHud;
            }

            ResolveStrokeInputReference();

            if (blessingRuntime == null)
            {
                blessingRuntime = bootstrap.BlessingRuntime != null ? bootstrap.BlessingRuntime : FindAnyObjectByType<BlessingRuntime>();
            }

            if (blessingPanel == null)
            {
                blessingPanel = bootstrap.BlessingPanel != null ? bootstrap.BlessingPanel : FindAnyObjectByType<BlessingPanel>(FindObjectsInactive.Include);
            }
        }

        public void ApplyConfig(GameplayConfigDatabase database)
        {
            // 波次控制器只保留场景引用和运行状态，具体敌人、刷怪和节奏数值由 JSON 配置覆盖。
            if (database == null)
            {
                return;
            }

            var balance = database.battleBalance;
            if (balance != null)
            {
                blessingAfterWaveNumber = Mathf.Max(1, balance.blessingAfterWaveNumber);
                previewSeconds = Mathf.Max(0f, balance.wavePreviewSeconds);
                drawingSeconds = Mathf.Max(0f, balance.drawingSeconds);
                resolvedSeconds = Mathf.Max(0f, balance.resolvedSeconds);
                cinnabarLength = Mathf.Max(0.01f, balance.cinnabarLength);
            }

            ApplyEnemyConfigRows(database);
            ApplyWaveConfigRows(database);
        }

        public void BeginRun()
        {
            // 新一局开始前停止旧协程并重置所有运行统计。
            StopRunningWave();
            RunId++;
            IsPaused = false;
            IsRunComplete = false;
            DrawingEnabled = false;
            SpawningEnabled = false;
            CurrentWaveIndex = -1;
            SpawnedEnemyCount = 0;
            ReturnedEnemyCount = 0;
            WaveStartedCount = 0;
            WaveResolvedCount = 0;
            currentWaveTotalEnemies = 0;
            spawnedInCurrentWave = 0;
            blessingOffered = false;
            strokeConfirmedForCurrentWave = false;
            if (blessingRuntime != null)
            {
                blessingRuntime.ResetSelection();
            }

            if (blessingPanel != null)
            {
                blessingPanel.Hide();
            }

            DespawnActiveEnemies();

            if (shrine != null)
            {
                shrine.ResetHealth();
            }

            BindHud();
            runCoroutine = StartCoroutine(RunWaves());
        }

        public void RestartRun()
        {
            BeginRun();
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
        }

        public int CopyActiveEnemies(List<EnemyController> buffer)
        {
            // 对外复制活动敌人列表，避免调用方直接修改内部集合。
            if (buffer == null)
            {
                return 0;
            }

            buffer.Clear();
            for (var i = 0; i < activeEnemies.Count; i++)
            {
                var enemy = activeEnemies[i];
                if (enemy != null && enemy.isActiveAndEnabled)
                {
                    buffer.Add(enemy);
                }
            }

            return buffer.Count;
        }

        public bool SelectBlessing(BlessingType blessingType)
        {
            return blessingRuntime != null && blessingRuntime.SelectBlessing(blessingType);
        }

        private IEnumerator RunWaves()
        {
            // 主波次协程按预览、绘制、战斗、结算顺序推进状态机。
            if (waves == null || waves.Length == 0)
            {
                IsRunComplete = true;
                UpdateHud();
                yield break;
            }

            for (var i = 0; i < waves.Length; i++)
            {
                currentWave = waves[i];
                CurrentWaveIndex = i;
                currentWaveTotalEnemies = currentWave != null ? currentWave.TotalEnemyCount : 0;
                spawnedInCurrentWave = 0;
                WaveStartedCount++;

                EnterState(BattleState.WavePreview, false, false);
                yield return WaitForSecondsOrPaused(previewSeconds);

                BeginDrawingPhase();
                yield return WaitForSecondsOrPaused(drawingSeconds);
                yield return WaitForStrokeConfirmation();

                EnterState(BattleState.WaveCombat, false, true);
                yield return SpawnCurrentWave();

                SpawningEnabled = false;
                UpdateHud();
                while (activeEnemies.Count > 0)
                {
                    yield return null;
                }

                ResolveCurrentWave();
                if (ShouldOfferBlessingChoice())
                {
                    yield return OfferBlessingChoice();
                }

                yield return WaitForSecondsOrPaused(resolvedSeconds);
            }

            IsRunComplete = true;
            DrawingEnabled = false;
            SpawningEnabled = false;
            UpdateHud();
        }

        private void ApplyEnemyConfigRows(GameplayConfigDatabase database)
        {
            // 收集场景当前持有的 EnemyConfig 资产，再用 archetype 匹配表格行覆盖数值。
            enemyConfigBuffer.Clear();
            CollectEnemyConfig(defaultEnemyConfig);
            if (waves != null)
            {
                for (var waveIndex = 0; waveIndex < waves.Length; waveIndex++)
                {
                    var wave = waves[waveIndex];
                    if (wave == null || wave.SpawnSequences == null)
                    {
                        continue;
                    }

                    for (var sequenceIndex = 0; sequenceIndex < wave.SpawnSequences.Length; sequenceIndex++)
                    {
                        var sequence = wave.SpawnSequences[sequenceIndex];
                        if (sequence != null)
                        {
                            CollectEnemyConfig(sequence.EnemyConfig);
                        }
                    }
                }
            }

            for (var i = 0; i < enemyConfigBuffer.Count; i++)
            {
                var config = enemyConfigBuffer[i];
                if (config != null)
                {
                    config.ApplyConfig(database.FindEnemy(config.Archetype));
                }
            }
        }

        private void ApplyWaveConfigRows(GameplayConfigDatabase database)
        {
            if (waves == null)
            {
                return;
            }

            for (var i = 0; i < waves.Length; i++)
            {
                var wave = waves[i];
                var row = database.FindWaveByIndex(i + 1);
                if (wave == null || row == null)
                {
                    continue;
                }

                var spawnCount = database.CopySpawns(row.spawnGroup, spawnConfigBuffer);
                var sequences = new SpawnSequence[spawnCount];
                for (var sequenceIndex = 0; sequenceIndex < spawnCount; sequenceIndex++)
                {
                    var spawnRow = spawnConfigBuffer[sequenceIndex];
                    var sequence = new SpawnSequence();
                    sequence.ApplyConfig(FindEnemyConfigForSpawn(database, spawnRow.enemyId), spawnRow);
                    sequences[sequenceIndex] = sequence;
                }

                wave.ApplyConfig(row, sequences);
            }
        }

        private EnemyConfig FindEnemyConfigForSpawn(GameplayConfigDatabase database, int enemyId)
        {
            var row = database.FindEnemy(enemyId);
            if (row != null && row.TryGetArchetype(out var archetype))
            {
                for (var i = 0; i < enemyConfigBuffer.Count; i++)
                {
                    var config = enemyConfigBuffer[i];
                    if (config != null && config.Archetype == archetype)
                    {
                        return config;
                    }
                }
            }

            return defaultEnemyConfig;
        }

        private void CollectEnemyConfig(EnemyConfig config)
        {
            if (config == null || enemyConfigBuffer.Contains(config))
            {
                return;
            }

            enemyConfigBuffer.Add(config);
        }

        private IEnumerator SpawnCurrentWave()
        {
            // 逐个执行当前波次的刷怪序列，并在间隔中响应暂停。
            if (currentWave == null || currentWave.SpawnSequences == null)
            {
                yield break;
            }

            for (var sequenceIndex = 0; sequenceIndex < currentWave.SpawnSequences.Length; sequenceIndex++)
            {
                var sequence = currentWave.SpawnSequences[sequenceIndex];
                if (sequence == null)
                {
                    continue;
                }

                for (var i = 0; i < sequence.Count; i++)
                {
                    SpawnEnemy(sequence);
                    yield return WaitForSecondsOrPaused(sequence.IntervalSeconds);
                }
            }
        }

        private void SpawnEnemy(SpawnSequence sequence)
        {
            // 刷怪前校验必要引用，避免生成半初始化敌人。
            if (enemyPrefab == null || enemyPaths == null || enemyPaths.Length == 0 || shrine == null)
            {
                Debug.LogError("WaveController is missing enemy, path, or shrine references.");
                return;
            }

            EnsurePool();
            var path = enemyPaths[Mathf.Clamp(sequence.PathIndex, 0, enemyPaths.Length - 1)];
            var config = sequence.EnemyConfig != null ? sequence.EnemyConfig : defaultEnemyConfig;
            if (config == null)
            {
                Debug.LogError("WaveController is missing an enemy config.");
                return;
            }

            var enemy = enemyPool.Get();
            // 订阅敌人事件后再 Spawn，确保极端情况下抵达或死亡不会漏统计。
            activeEnemies.Add(enemy);
            enemy.ReachedShrine += HandleEnemyReachedShrine;
            enemy.Died += HandleEnemyDied;
            enemy.Spawn(config, path, shrine, enemyPool);
            spawnedInCurrentWave++;
            SpawnedEnemyCount++;
            UpdateHud();
        }

        private void ResolveCurrentWave()
        {
            if (stateMachine != null && stateMachine.Current == BattleState.WaveResolved)
            {
                return;
            }

            WaveResolvedCount++;
            EnterState(BattleState.WaveResolved, false, false);
        }

        private void HandleEnemyReachedShrine(EnemyController enemy)
        {
            activeEnemies.Remove(enemy);
            ReturnedEnemyCount++;
            UpdateHud();
        }

        private void HandleEnemyDied(EnemyController enemy)
        {
            activeEnemies.Remove(enemy);
            UpdateHud();
        }

        private void EnterState(BattleState state, bool drawingEnabled, bool spawningEnabled)
        {
            DrawingEnabled = drawingEnabled;
            SpawningEnabled = spawningEnabled;
            stateMachine?.TryEnter(state);
            UpdateHud();
        }

        private void BeginDrawingPhase()
        {
            // 每波必须从空白符线开始，等待玩家本波确认后才允许进入刷怪。
            strokeConfirmedForCurrentWave = false;
            ResolveStrokeInputReference();
            EnterState(BattleState.Drawing, true, false);
            strokeInput?.Redraw();
        }

        private IEnumerator WaitForStrokeConfirmation()
        {
            // 画符阶段没有倒计时自动出怪；确认事件才是进入战斗的唯一条件。
            var loggedMissingInput = false;
            while (!strokeConfirmedForCurrentWave || IsPaused)
            {
                ResolveStrokeInputReference();
                if (strokeInput == null && !loggedMissingInput)
                {
                    Debug.LogError("WaveController requires a StrokeInputController before enemies can spawn.");
                    loggedMissingInput = true;
                }

                yield return null;
            }
        }

        private void ResolveStrokeInputReference()
        {
            if (strokeInput == null)
            {
                strokeInput = FindAnyObjectByType<StrokeInputController>();
            }

            RegisterStrokeInputListener();
        }

        private void RegisterStrokeInputListener()
        {
            if (strokeInput == null || strokeInputListenerRegistered)
            {
                return;
            }

            strokeInput.StrokeConfirmed += HandleStrokeConfirmedForWave;
            strokeInput.StrokeCleared += HandleStrokeClearedForWave;
            strokeInputListenerRegistered = true;
        }

        private void UnregisterStrokeInputListener()
        {
            if (strokeInput == null || !strokeInputListenerRegistered)
            {
                return;
            }

            strokeInput.StrokeConfirmed -= HandleStrokeConfirmedForWave;
            strokeInput.StrokeCleared -= HandleStrokeClearedForWave;
            strokeInputListenerRegistered = false;
        }

        private void HandleStrokeConfirmedForWave(RuneStroke stroke)
        {
            // 只接收普通波次 Drawing 状态下的有效确认，Boss 阶段重画不推动普通波次。
            if (!DrawingEnabled || stroke == null || stroke.Points == null || stroke.Points.Length < 2)
            {
                return;
            }

            strokeConfirmedForCurrentWave = true;
        }

        private void HandleStrokeClearedForWave()
        {
            // 玩家在本波确认后又重画时，必须重新确认，避免无符线也开始出怪。
            if (DrawingEnabled)
            {
                strokeConfirmedForCurrentWave = false;
            }
        }

        private IEnumerator WaitForSecondsOrPaused(float seconds)
        {
            // 逻辑等待会尊重波次暂停，暂停期间不累计 elapsed。
            var elapsed = 0f;
            while (elapsed < seconds)
            {
                if (!IsPaused)
                {
                    elapsed += Time.deltaTime;
                }

                yield return null;
            }
        }

        private void StopRunningWave()
        {
            if (runCoroutine != null)
            {
                StopCoroutine(runCoroutine);
                runCoroutine = null;
            }
        }

        private void DespawnActiveEnemies()
        {
            // 重开或销毁时倒序回收，避免遍历中集合变化影响索引。
            for (var i = activeEnemies.Count - 1; i >= 0; i--)
            {
                if (activeEnemies[i] != null)
                {
                    activeEnemies[i].Despawn();
                }
            }

            activeEnemies.Clear();
            UpdateHud();
        }

        private void EnsurePool()
        {
            // 敌人池延迟创建，只有第一次真正刷怪时才实例化池根节点。
            if (enemyPool != null)
            {
                return;
            }

            if (poolRoot == null)
            {
                var poolObject = new GameObject("EnemyPool");
                poolObject.transform.SetParent(transform, false);
                poolRoot = poolObject.transform;
            }

            enemyPool = new ObjectPool<EnemyController>(enemyPrefab, poolRoot);
        }

        private void BindHud()
        {
            if (hud == null)
            {
                return;
            }

            hud.Bind(shrine);
            hud.SetPlaceholders(cinnabarLength, 0);
            UpdateHud();
        }

        private void UpdateHud()
        {
            if (hud == null)
            {
                return;
            }

            hud.SetWave(CurrentWaveNumber, TotalWaves, currentWave == null ? string.Empty : currentWave.DisplayName);
            hud.SetEnemyCount(activeEnemies.Count, spawnedInCurrentWave, currentWaveTotalEnemies);
        }

        private bool ShouldOfferBlessingChoice()
        {
            // MVP 只在指定波次后提供一次祝福，且最后一波之后不再弹出。
            return !blessingOffered
                && blessingRuntime != null
                && CurrentWaveNumber == Mathf.Max(1, blessingAfterWaveNumber)
                && TotalWaves > CurrentWaveNumber;
        }

        private IEnumerator OfferBlessingChoice()
        {
            blessingOffered = true;
            EnterState(BattleState.BlessingChoice, false, false);
            blessingPanel?.Show(blessingRuntime);

            while (blessingRuntime != null && !blessingRuntime.HasSelected)
            {
                yield return null;
            }

            blessingPanel?.Hide();
        }

        private void OnDestroy()
        {
            StopRunningWave();
            UnregisterStrokeInputListener();
            if (hud != null)
            {
                hud.Unbind();
            }
        }
    }
}
