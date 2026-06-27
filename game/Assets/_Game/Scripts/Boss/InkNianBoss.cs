using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 吞墨年兽本体逻辑：根据血量切换三阶段，并把移动路径交给 EnemyMover 执行。
    [RequireComponent(typeof(EnemyController))]
    public sealed class InkNianBoss : MonoBehaviour
    {
        [SerializeField] private EnemyController enemy;
        [SerializeField] private EnemyConfig bossConfig;
        [SerializeField] private ShrineController shrine;
        [SerializeField] private WaypointPath[] chargePaths = Array.Empty<WaypointPath>();
        [SerializeField] private WaypointPath phaseTwoPath;
        [SerializeField] private WaypointPath phaseThreeRingPath;
        [SerializeField] private float phaseOneSwitchSeconds = 2.5f;
        [SerializeField] private float phaseTwoHealthRatio = 0.65f;
        [SerializeField] private float phaseThreeHealthRatio = 0.3f;

        private int chargePathIndex;
        private float nextPathSwitchTime;
        private bool subscribed;

        public event Action<BossPhase, BossPhase> PhaseChanged;

        public EnemyController Enemy => enemy;
        public BossPhase CurrentPhase { get; private set; }
        public bool IsEncounterActive { get; private set; }
        public bool IsDefeated => CurrentPhase == BossPhase.Defeated;
        public int PhaseChangeCount { get; private set; }
        public int PhaseOnePathSwitchCount { get; private set; }
        public float HealthRatio => enemy == null || enemy.Damageable == null || enemy.Damageable.MaxHealth <= 0
            ? 0f
            : enemy.Damageable.CurrentHealth / (float)enemy.Damageable.MaxHealth;

        public void Configure(EnemyConfig config, ShrineController targetShrine, WaypointPath[] p1Paths, WaypointPath p2Path, WaypointPath p3Path)
        {
            bossConfig = config;
            shrine = targetShrine;
            chargePaths = p1Paths ?? Array.Empty<WaypointPath>();
            phaseTwoPath = p2Path;
            phaseThreeRingPath = p3Path;
        }

        public void ApplyConfig(GameplayConfigDatabase database)
        {
            // Boss 本体血量和移动来自敌人表，换路节奏与阶段阈值来自 BossConfig。
            if (database == null)
            {
                return;
            }

            EnsureReferences();
            var bossRow = database.boss;
            if (bossRow != null)
            {
                phaseOneSwitchSeconds = Mathf.Max(0.1f, bossRow.phaseOneSwitchSeconds);
                phaseTwoHealthRatio = Mathf.Clamp01(bossRow.phaseTwoHealthRatio);
                phaseThreeHealthRatio = Mathf.Clamp01(bossRow.phaseThreeHealthRatio);
            }

            if (bossConfig != null && bossRow != null)
            {
                bossConfig.ApplyConfig(database.FindEnemy(bossRow.bossId));
            }
        }

        public void BeginEncounter()
        {
            // Boss 作为特殊 EnemyController 生成，但不进入普通波次对象池。
            EnsureReferences();
            if (bossConfig == null || shrine == null || GetPhasePath(BossPhase.PhaseOneCharge) == null)
            {
                Debug.LogError("InkNianBoss is missing config, shrine, or paths.");
                return;
            }

            IsEncounterActive = true;
            gameObject.SetActive(true);
            PhaseChangeCount = 0;
            PhaseOnePathSwitchCount = 0;
            chargePathIndex = 0;
            enemy.Spawn(bossConfig, GetPhasePath(BossPhase.PhaseOneCharge), shrine, null);
            SubscribeDamageable();
            EnterPhase(BossPhase.PhaseOneCharge, true);
        }

        public void ForcePhase(BossPhase phase)
        {
            EnterPhase(phase, true);
        }

        public void SetMovementPaused(bool paused)
        {
            EnsureReferences();
            if (enemy != null && enemy.Mover != null)
            {
                enemy.Mover.SetPaused(paused);
            }
        }

        public void ResetEncounter()
        {
            // 重开或退出结算时撤销事件并隐藏 Boss，避免残留阶段继续触发。
            UnsubscribeDamageable();
            IsEncounterActive = false;
            CurrentPhase = BossPhase.Inactive;
            PhaseChangeCount = 0;
            PhaseOnePathSwitchCount = 0;
            if (enemy != null)
            {
                enemy.Despawn();
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public bool SwitchPhaseOnePath()
        {
            // P1 在左右冲阵路径间切换，用路径切换模拟快速换线压力。
            if (CurrentPhase != BossPhase.PhaseOneCharge || chargePaths == null || chargePaths.Length < 2)
            {
                return false;
            }

            chargePathIndex = (chargePathIndex + 1) % chargePaths.Length;
            RouteOnPath(chargePaths[chargePathIndex]);
            PhaseOnePathSwitchCount++;
            nextPathSwitchTime = Time.time + Mathf.Max(0.1f, phaseOneSwitchSeconds);
            return true;
        }

        private void Awake()
        {
            EnsureReferences();
            if (!IsEncounterActive)
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsEncounterActive || IsDefeated)
            {
                return;
            }

            if (CurrentPhase == BossPhase.PhaseOneCharge && Time.time >= nextPathSwitchTime)
            {
                SwitchPhaseOnePath();
            }
        }

        private void OnDestroy()
        {
            UnsubscribeDamageable();
        }

        private void SubscribeDamageable()
        {
            if (subscribed || enemy == null || enemy.Damageable == null)
            {
                return;
            }

            enemy.Damageable.Damaged += HandleDamaged;
            enemy.Damageable.Died += HandleDied;
            subscribed = true;
        }

        private void UnsubscribeDamageable()
        {
            if (!subscribed || enemy == null || enemy.Damageable == null)
            {
                return;
            }

            enemy.Damageable.Damaged -= HandleDamaged;
            enemy.Damageable.Died -= HandleDied;
            subscribed = false;
        }

        private void HandleDamaged(Damageable damageable, int amount)
        {
            EvaluatePhaseThresholds();
        }

        private void HandleDied(Damageable damageable)
        {
            EnterPhase(BossPhase.Defeated, true);
            IsEncounterActive = false;
        }

        private void EvaluatePhaseThresholds()
        {
            // 阶段阈值由 BossConfig 控制，便于策划调节 P2/P3 压力点。
            if (CurrentPhase == BossPhase.PhaseOneCharge && HealthRatio <= phaseTwoHealthRatio)
            {
                EnterPhase(BossPhase.PhaseTwoDevour, false);
                return;
            }

            if (CurrentPhase == BossPhase.PhaseTwoDevour && HealthRatio <= phaseThreeHealthRatio)
            {
                EnterPhase(BossPhase.PhaseThreeRing, false);
            }
        }

        private void EnterPhase(BossPhase next, bool force)
        {
            // 统一入口确保路径重绑、计数和 PhaseChanged 事件顺序稳定。
            if (!force && CurrentPhase == next)
            {
                return;
            }

            var previous = CurrentPhase;
            CurrentPhase = next;
            PhaseChangeCount++;

            if (next == BossPhase.PhaseOneCharge)
            {
                chargePathIndex = Mathf.Clamp(chargePathIndex, 0, Mathf.Max(0, chargePaths.Length - 1));
                nextPathSwitchTime = Time.time + Mathf.Max(0.1f, phaseOneSwitchSeconds);
            }

            var path = GetPhasePath(next);
            if (path != null && enemy != null && enemy.Mover != null && bossConfig != null)
            {
                RouteOnPath(path);
            }

            PhaseChanged?.Invoke(previous, CurrentPhase);
        }

        private void RouteOnPath(WaypointPath path)
        {
            if (path != null && enemy != null && bossConfig != null)
            {
                enemy.Mover.Begin(path, bossConfig.MoveSpeed);
            }
        }

        private WaypointPath GetPhasePath(BossPhase phase)
        {
            switch (phase)
            {
                case BossPhase.PhaseOneCharge:
                    return chargePaths == null || chargePaths.Length == 0 ? null : chargePaths[Mathf.Clamp(chargePathIndex, 0, chargePaths.Length - 1)];
                case BossPhase.PhaseTwoDevour:
                    return phaseTwoPath != null ? phaseTwoPath : GetPhasePath(BossPhase.PhaseOneCharge);
                case BossPhase.PhaseThreeRing:
                    return phaseThreeRingPath;
                default:
                    return null;
            }
        }

        private void EnsureReferences()
        {
            if (enemy == null)
            {
                enemy = GetComponent<EnemyController>();
            }
        }
    }
}
