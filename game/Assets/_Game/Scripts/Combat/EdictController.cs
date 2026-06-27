using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    // 主动敕令控制器，负责消耗符势并按当前符线或封阵引爆敌人印记。
    public sealed class EdictController : MonoBehaviour
    {
        private readonly List<EnemyController> enemyBuffer = new List<EnemyController>(64);
        private readonly List<EnemyController> affectedBuffer = new List<EnemyController>(32);
        private readonly List<int> firstPassDamageBuffer = new List<int>(32);

        [SerializeField] private RuneForceController runeForce;
        [SerializeField] private OpenRuneRuntime runeRuntime;
        [SerializeField] private WaveController waveController;
        [SerializeField] private BossPhaseController bossPhaseController;
        [SerializeField] private BlessingRuntime blessingRuntime;
        [SerializeField] private Button edictButton;
        [SerializeField] private int baseDamage = 15;
        [SerializeField] private int damagePerMark = 8;
        [SerializeField] private float openPulseRadius = 0.55f;

        private bool buttonListenerRegistered;

        public int CastCount { get; private set; }
        public int LastAffectedEnemyCount { get; private set; }
        public int LastTotalDamage { get; private set; }
        public int LastReturnHitCount { get; private set; }
        public int LastReturnDamage { get; private set; }
        public bool LastCastUsedFireWindCombo { get; private set; }
        public Vector3 LastFireWindComboCenter { get; private set; }

        public void ApplyConfig(BattleBalanceConfig config)
        {
            // 敕令基础伤害、印记伤害和脉冲半径来自平衡配置。
            if (config == null)
            {
                return;
            }

            baseDamage = Mathf.Max(0, config.edictBaseDamage);
            damagePerMark = Mathf.Max(0, config.edictDamagePerMark);
            openPulseRadius = Mathf.Max(0.01f, config.edictPulseRadius);
        }

        public void Configure(RuneForceController force, OpenRuneRuntime runtime, WaveController waves)
        {
            runeForce = force;
            runeRuntime = runtime;
            waveController = waves;
            UpdateButtonState();
        }

        public void SetBlessingRuntime(BlessingRuntime runtime)
        {
            blessingRuntime = runtime;
        }

        public void SetEdictButton(Button button)
        {
            if (edictButton == button)
            {
                UpdateButtonState();
                return;
            }

            if (edictButton != null)
            {
                UnregisterButtonListener();
            }

            edictButton = button;
            RegisterButtonListener();

            UpdateButtonState();
        }

        public bool TryCast()
        {
            ResolveReferences();
            enemyBuffer.Clear();
            // 实战释放时优先复用波次和 Boss 维护的敌人列表，避免频繁全场扫描。
            if (waveController != null)
            {
                waveController.CopyActiveEnemies(enemyBuffer);
                bossPhaseController?.CopyActiveBossEnemies(enemyBuffer);
            }
            else
            {
                var enemies = FindObjectsByType<EnemyController>(FindObjectsInactive.Exclude);
                for (var i = 0; i < enemies.Length; i++)
                {
                    enemyBuffer.Add(enemies[i]);
                }
            }

            return TryCast(enemyBuffer);
        }

        public bool TryCast(IReadOnlyList<EnemyController> enemies)
        {
            ResolveReferences();
            if (runeForce == null || !runeForce.TrySpendFull())
            {
                UpdateButtonState();
                return false;
            }

            ApplyCurrentRune(enemies);
            CastCount++;
            UpdateButtonState();
            return true;
        }

        public int ApplyCurrentRune(IReadOnlyList<EnemyController> enemies)
        {
            // 每次敕令重新统计命中、伤害和组合信息，供 UI、测试和反馈系统读取。
            affectedBuffer.Clear();
            firstPassDamageBuffer.Clear();
            LastAffectedEnemyCount = 0;
            LastTotalDamage = 0;
            LastReturnHitCount = 0;
            LastReturnDamage = 0;
            LastCastUsedFireWindCombo = runeRuntime != null && runeRuntime.HasFireWindCombo;
            LastFireWindComboCenter = Vector3.zero;

            if (enemies == null)
            {
                return 0;
            }

            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (!CanAffect(enemy) || !IsInsideCurrentRune(enemy.transform.position))
                {
                    continue;
                }

                affectedBuffer.Add(enemy);
            }

            for (var i = 0; i < affectedBuffer.Count; i++)
            {
                // 先统一收集命中对象，再结算伤害，保证回锋敕可以复用首轮伤害结果。
                var damage = DetonateMarks(affectedBuffer[i]);
                firstPassDamageBuffer.Add(damage);
                LastTotalDamage += damage;
            }

            ApplyReturningEdictIfNeeded();
            LastAffectedEnemyCount = affectedBuffer.Count;
            if (LastCastUsedFireWindCombo && affectedBuffer.Count > 0)
            {
                // 火+风组合当前记录触发中心，具体旋风表现由后续反馈任务接入。
                LastFireWindComboCenter = ComputeCenter(affectedBuffer);
            }

            return LastAffectedEnemyCount;
        }

        public int DetonateMarks(EnemyController enemy)
        {
            if (!CanAffect(enemy) || enemy.Damageable == null)
            {
                return 0;
            }

            var marks = enemy.Marks == null ? 0 : enemy.Marks.MarkCount;
            var damage = Mathf.Max(0, baseDamage) + marks * Mathf.Max(0, damagePerMark);
            damage = Mathf.RoundToInt(damage * GetCurrentRuneDamageMultiplier());
            if (enemy.Marks != null)
            {
                enemy.Marks.ClearMarks();
            }

            enemy.PlayHitFeedback();
            enemy.Damageable.TakeDamage(damage);
            return damage;
        }

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnEnable()
        {
            ResolveReferences();
            if (runeForce != null)
            {
                runeForce.ForceChanged += HandleForceChanged;
            }

            RegisterButtonListener();

            UpdateButtonState();
        }

        private void OnDisable()
        {
            if (runeForce != null)
            {
                runeForce.ForceChanged -= HandleForceChanged;
            }

            UnregisterButtonListener();
        }

        private void ResolveReferences()
        {
            if (runeForce == null)
            {
                runeForce = GetComponent<RuneForceController>();
            }

            if (runeForce == null)
            {
                runeForce = FindAnyObjectByType<RuneForceController>();
            }

            if (runeRuntime == null)
            {
                runeRuntime = FindAnyObjectByType<OpenRuneRuntime>();
            }

            if (waveController == null)
            {
                waveController = GetComponent<WaveController>();
            }

            if (waveController == null)
            {
                waveController = FindAnyObjectByType<WaveController>();
            }

            if (bossPhaseController == null)
            {
                bossPhaseController = FindAnyObjectByType<BossPhaseController>();
            }

            if (blessingRuntime == null)
            {
                blessingRuntime = FindAnyObjectByType<BlessingRuntime>();
            }
        }

        private void HandleForceChanged(int current, int maximum)
        {
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            if (edictButton != null)
            {
                edictButton.interactable = runeForce != null && runeForce.IsReady;
            }
        }

        private void RegisterButtonListener()
        {
            if (edictButton == null || buttonListenerRegistered)
            {
                return;
            }

            edictButton.onClick.AddListener(HandleEdictButtonClicked);
            buttonListenerRegistered = true;
        }

        private void UnregisterButtonListener()
        {
            if (edictButton == null || !buttonListenerRegistered)
            {
                return;
            }

            edictButton.onClick.RemoveListener(HandleEdictButtonClicked);
            buttonListenerRegistered = false;
        }

        private void HandleEdictButtonClicked()
        {
            TryCast();
        }

        private bool IsInsideCurrentRune(Vector3 point)
        {
            if (runeRuntime == null)
            {
                return false;
            }

            var seal = runeRuntime.ActiveSealField;
            if (seal != null)
            {
                // 封阵敕令用点在多边形内判定，避免依赖美术贴图或道路像素。
                return seal.ContainsPoint(point);
            }

            for (var i = 0; i < runeRuntime.ActiveSegmentCount; i++)
            {
                var segment = runeRuntime.GetActiveSegment(i);
                if (segment != null && DistancePointToSegment(point, segment.StartPoint, segment.EndPoint) <= openPulseRadius)
                {
                    // 开放符线用点到线段距离模拟脉冲宽度。
                    return true;
                }
            }

            return false;
        }

        private float GetCurrentRuneDamageMultiplier()
        {
            if (runeRuntime == null || runeRuntime.ActiveSealField == null)
            {
                return 1f;
            }

            return runeRuntime.ActiveSealField.EdictDamageMultiplier;
        }

        private void ApplyReturningEdictIfNeeded()
        {
            // 回锋敕只对开放符线生效；封阵敕令不触发返回脉冲。
            if (blessingRuntime == null
                || !blessingRuntime.ShouldReturnOpenEdict()
                || runeRuntime == null
                || runeRuntime.ActiveSealField != null)
            {
                return;
            }

            for (var i = 0; i < affectedBuffer.Count && i < firstPassDamageBuffer.Count; i++)
            {
                var enemy = affectedBuffer[i];
                if (!CanAffect(enemy))
                {
                    continue;
                }

                var returnDamage = blessingRuntime.CalculateReturningEdictDamage(firstPassDamageBuffer[i]);
                if (returnDamage <= 0)
                {
                    continue;
                }

                enemy.PlayHitFeedback();
                enemy.Damageable.TakeDamage(returnDamage);
                LastReturnDamage += returnDamage;
                LastReturnHitCount++;
            }
        }

        private static bool CanAffect(EnemyController enemy)
        {
            return enemy != null
                && enemy.isActiveAndEnabled
                && enemy.Damageable != null
                && enemy.Damageable.IsAlive;
        }

        private static Vector3 ComputeCenter(IReadOnlyList<EnemyController> enemies)
        {
            var sum = Vector3.zero;
            for (var i = 0; i < enemies.Count; i++)
            {
                sum += enemies[i].transform.position;
            }

            return sum / Mathf.Max(1, enemies.Count);
        }

        private static float DistancePointToSegment(Vector3 point, Vector3 start, Vector3 end)
        {
            // 使用平方长度先处理退化线段，避免极短线段带来的除零风险。
            var a = (Vector2)start;
            var b = (Vector2)end;
            var p = (Vector2)point;
            var ab = b - a;
            var lengthSquared = ab.sqrMagnitude;
            if (lengthSquared <= Mathf.Epsilon)
            {
                return Vector2.Distance(p, a);
            }

            var t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSquared);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
