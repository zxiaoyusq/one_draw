using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(AudioSource))]
    // 开放符线运行时，负责把确认后的笔迹转换成可命中的符线或封阵。
    public sealed class OpenRuneRuntime : MonoBehaviour
    {
        private readonly List<RuneSegmentTrigger> activeSegments = new List<RuneSegmentTrigger>();
        private readonly Stack<RuneSegmentTrigger> inactiveSegments = new Stack<RuneSegmentTrigger>();

        [SerializeField] private StrokeInputController strokeInput;
        [SerializeField] private Transform segmentRoot;
        [SerializeField] private SealFieldRuntime sealField;
        [SerializeField] private ElementNode[] elementNodes = System.Array.Empty<ElementNode>();
        [SerializeField] private RuneForceController runeForce;
        [SerializeField] private BlessingRuntime blessingRuntime;
        [SerializeField] private int maxActivatedElementNodes = 2;
        [SerializeField] private float segmentWidth = 0.24f;
        [SerializeField] private int baseDamage = 10;
        [SerializeField] private int openHitForceGain = 8;
        [SerializeField] private float segmentCooldownSeconds = 0.35f;
        [SerializeField] private float slowSpeedMultiplier = 0.8f;
        [SerializeField] private float slowSeconds = 0.8f;
        [SerializeField] private float duplicateTolerance = 0.12f;
        [SerializeField] private float sealCloseDistance = StrokeValidator.DefaultCloseDistance;
        [SerializeField] private float sealMinimumArea = StrokeValidator.DefaultMinimumArea;
        [SerializeField] private int sealMinimumPointCount = StrokeValidator.DefaultMinimumPointCount;
        [SerializeField] private float sealMarkTickSeconds = 1f;
        [SerializeField] private float sealSlowSpeedMultiplier = 0.75f;
        [SerializeField] private int sealImmobilizeMarkThreshold = 3;
        [SerializeField] private float sealImmobilizeSeconds = 0.5f;
        [SerializeField] private float fireDamagePerSecond = 3f;
        [SerializeField] private float fireBurnSeconds = 2f;
        [SerializeField] private float windKnockbackDistance = 0.5f;
        [SerializeField] private float windCooldownSeconds = 1f;
        [SerializeField] private bool playTemporaryAudio = true;
        [SerializeField] private AudioSource audioSource;

        private int nextStrokeSerial = 1;
        private AudioClip hitClip;

        public int ActiveSegmentCount => activeSegments.Count;
        public int PooledSegmentCount => activeSegments.Count + inactiveSegments.Count;
        public RuneStroke ActiveStroke { get; private set; }
        public SealFieldRuntime ActiveSealField => sealField != null && sealField.IsConfigured ? sealField : null;
        public SealValidationResult LastSealValidation { get; private set; }
        public SealValidationReason LastRejectedSealReason { get; private set; }
        public RuneElementFlags ActiveElements { get; private set; }
        public int ActiveElementNodeCount { get; private set; }
        public bool HasFireWindCombo => (ActiveElements & RuneElementFlags.Fire) != 0 && (ActiveElements & RuneElementFlags.Wind) != 0;

        public void ApplyConfig(BattleBalanceConfig config)
        {
            // 符线、封阵、阵眼数值来自配置表，笔迹和线段池仍是运行时状态。
            if (config == null)
            {
                return;
            }

            maxActivatedElementNodes = Mathf.Max(0, config.maxActivatedElementNodes);
            baseDamage = Mathf.Max(0, config.openRuneBaseDamage);
            openHitForceGain = Mathf.Max(0, config.openHitForceGain);
            segmentCooldownSeconds = Mathf.Max(0f, config.segmentCooldownSeconds);
            slowSpeedMultiplier = Mathf.Max(0f, config.openSlowMultiplier);
            slowSeconds = Mathf.Max(0f, config.openSlowSeconds);
            duplicateTolerance = Mathf.Max(0f, config.duplicateTolerance);
            sealCloseDistance = Mathf.Max(0.01f, config.sealCloseDistance);
            sealMinimumArea = Mathf.Max(0.01f, config.sealMinimumArea);
            sealMinimumPointCount = Mathf.Max(3, config.sealMinimumPointCount);
            sealMarkTickSeconds = Mathf.Max(0.05f, config.sealMarkTickSeconds);
            sealSlowSpeedMultiplier = Mathf.Max(0f, config.sealSlowMultiplier);
            sealImmobilizeMarkThreshold = Mathf.Max(1, config.sealImmobilizeMarks);
            sealImmobilizeSeconds = Mathf.Max(0f, config.sealImmobilizeSeconds);
            fireDamagePerSecond = Mathf.Max(0f, config.fireDamagePerSecond);
            fireBurnSeconds = Mathf.Max(0f, config.fireBurnSeconds);
            windKnockbackDistance = Mathf.Max(0f, config.windKnockbackDistance);
            windCooldownSeconds = Mathf.Max(0f, config.windCooldownSeconds);
        }

        public void SetRuneForceController(RuneForceController controller)
        {
            runeForce = controller;
            if (sealField != null)
            {
                sealField.SetRuneForceController(runeForce);
            }
        }

        public void SetBlessingRuntime(BlessingRuntime runtime)
        {
            blessingRuntime = runtime;
        }

        public void SetElementNodes(ElementNode[] nodes)
        {
            elementNodes = nodes ?? System.Array.Empty<ElementNode>();
            ResetElementNodes();
        }

        public void ApplyStroke(RuneStroke stroke)
        {
            // 新笔迹会替换旧符线，避免场上同时存在多套玩家绘制结果。
            ClearSegments();
            ActiveStroke = stroke;
            SetRuneLineColor(Color.white);

            if (stroke == null || stroke.Points == null || stroke.Points.Length < 2)
            {
                return;
            }

            ActivateElementNodes(stroke.Points);
            LastSealValidation = StrokeValidator.ValidateSeal(stroke, sealCloseDistance, sealMinimumArea, sealMinimumPointCount);
            if (LastSealValidation.IsValid)
            {
                // 合格闭合笔迹优先生成封阵，不再拆成开放符线段。
                LastRejectedSealReason = SealValidationReason.None;
                EnsureSealField();
                var sealArea = LastSealValidation.Area;
                sealField.Configure(
                    LastSealValidation.PolygonPoints,
                    blessingRuntime == null ? sealMarkTickSeconds : blessingRuntime.ModifySealMarkTickSeconds(sealMarkTickSeconds, sealArea),
                    sealSlowSpeedMultiplier,
                    sealImmobilizeMarkThreshold,
                    sealImmobilizeSeconds,
                    blessingRuntime == null ? 1f : blessingRuntime.GetSealEdictDamageMultiplier(sealArea));
                return;
            }

            if (LastSealValidation.IsClosedAttempt)
            {
                // 玩家明显尝试闭合但未达标时保留失败原因，并用颜色提示。
                LastRejectedSealReason = LastSealValidation.Reason;
                ShowInvalidSealHint();
            }

            var lineDamage = blessingRuntime == null ? baseDamage : blessingRuntime.ModifyOpenRuneDamage(baseDamage);
            var strokeSerial = nextStrokeSerial++;
            for (var i = 1; i < stroke.Points.Length; i++)
            {
                var start = stroke.Points[i - 1];
                var end = stroke.Points[i];
                if (Vector3.Distance(start, end) <= Mathf.Epsilon || HasDuplicateSegment(start, end))
                {
                    // 跳过零长度或近似重复线段，避免同一笔迹重复刷伤害。
                    continue;
                }

                var segment = GetSegment();
                segment.Configure(
                    strokeSerial * 1000 + i,
                    start,
                    end,
                    segmentWidth,
                    lineDamage,
                    segmentCooldownSeconds,
                    slowSpeedMultiplier,
                    slowSeconds,
                    ActiveElements,
                    fireDamagePerSecond,
                    fireBurnSeconds,
                    windKnockbackDistance,
                    windCooldownSeconds,
                    this);
                activeSegments.Add(segment);
            }
        }

        public void ClearSegments()
        {
            // 清理时回收线段对象，同时重置封阵、元素阵眼和验证状态。
            for (var i = activeSegments.Count - 1; i >= 0; i--)
            {
                var segment = activeSegments[i];
                if (segment != null)
                {
                    segment.Deactivate();
                    inactiveSegments.Push(segment);
                }
            }

            activeSegments.Clear();
            ActiveStroke = null;
            LastRejectedSealReason = SealValidationReason.None;
            ActiveElements = RuneElementFlags.None;
            ActiveElementNodeCount = 0;
            ResetElementNodes();
            if (sealField != null)
            {
                sealField.Clear();
            }
        }

        public RuneSegmentTrigger GetActiveSegment(int index)
        {
            return activeSegments[index];
        }

        public RuneSegmentTrigger GetMostTriggeredSegment()
        {
            RuneSegmentTrigger best = null;
            var bestCount = 0;
            for (var i = 0; i < activeSegments.Count; i++)
            {
                var segment = activeSegments[i];
                if (segment != null && segment.TriggerCount > bestCount)
                {
                    best = segment;
                    bestCount = segment.TriggerCount;
                }
            }

            return best;
        }

        public bool TryDisableMostTriggeredSegment(float seconds, float now)
        {
            var segment = GetMostTriggeredSegment();
            return segment != null && segment.DisableFor(seconds, now);
        }

        public void PlayTemporaryHitAudio()
        {
            if (!playTemporaryAudio)
            {
                return;
            }

            EnsureAudioSource();
            if (audioSource == null)
            {
                return;
            }

            if (hitClip == null)
            {
                hitClip = CreateHitClip();
            }

            audioSource.PlayOneShot(hitClip, 0.25f);
        }

        public void NotifyOpenRuneHit(EnemyController enemy)
        {
            if (enemy != null)
            {
                runeForce?.Gain(openHitForceGain);
            }
        }

        public static bool AreSegmentsNearDuplicate(Vector3 aStart, Vector3 aEnd, Vector3 bStart, Vector3 bEnd, float tolerance)
        {
            // 近似重复允许正向或反向匹配，也允许大段共线重叠。
            var a = (Vector2)aStart;
            var b = (Vector2)aEnd;
            var c = (Vector2)bStart;
            var d = (Vector2)bEnd;
            var ab = b - a;
            var cd = d - c;
            var abLength = ab.magnitude;
            var cdLength = cd.magnitude;
            if (abLength <= Mathf.Epsilon || cdLength <= Mathf.Epsilon)
            {
                return false;
            }

            var direct = Vector2.Distance(a, c) <= tolerance && Vector2.Distance(b, d) <= tolerance;
            var reversed = Vector2.Distance(a, d) <= tolerance && Vector2.Distance(b, c) <= tolerance;
            if (direct || reversed)
            {
                return true;
            }

            var abDirection = ab / abLength;
            var cdDirection = cd / cdLength;
            if (Mathf.Abs(Vector2.Dot(abDirection, cdDirection)) < 0.985f)
            {
                return false;
            }

            if (DistancePointToLine(c, a, abDirection) > tolerance || DistancePointToLine(d, a, abDirection) > tolerance)
            {
                return false;
            }

            var cProjection = Vector2.Dot(c - a, abDirection);
            var dProjection = Vector2.Dot(d - a, abDirection);
            var overlapStart = Mathf.Max(0f, Mathf.Min(cProjection, dProjection));
            var overlapEnd = Mathf.Min(abLength, Mathf.Max(cProjection, dProjection));
            var overlap = Mathf.Max(0f, overlapEnd - overlapStart);
            return overlap >= Mathf.Min(abLength, cdLength) * 0.8f;
        }

        private void Awake()
        {
            if (strokeInput == null)
            {
                strokeInput = GetComponent<StrokeInputController>();
            }

            EnsureAudioSource();
            EnsureSegmentRoot();
            EnsureSealField();
            EnsureElementNodes();
            if (runeForce == null)
            {
                runeForce = FindAnyObjectByType<RuneForceController>();
            }

            if (blessingRuntime == null)
            {
                blessingRuntime = FindAnyObjectByType<BlessingRuntime>();
            }

            if (sealField != null)
            {
                sealField.SetRuneForceController(runeForce);
            }
        }

        private void OnEnable()
        {
            if (strokeInput != null)
            {
                strokeInput.StrokeConfirmed += ApplyStroke;
                strokeInput.StrokeCleared += ClearSegments;
            }
        }

        private void OnDisable()
        {
            if (strokeInput != null)
            {
                strokeInput.StrokeConfirmed -= ApplyStroke;
                strokeInput.StrokeCleared -= ClearSegments;
            }
        }

        private bool HasDuplicateSegment(Vector3 start, Vector3 end)
        {
            for (var i = 0; i < activeSegments.Count; i++)
            {
                var existing = activeSegments[i];
                if (existing != null && AreSegmentsNearDuplicate(start, end, existing.StartPoint, existing.EndPoint, duplicateTolerance))
                {
                    return true;
                }
            }

            return false;
        }

        private RuneSegmentTrigger GetSegment()
        {
            EnsureSegmentRoot();

            if (inactiveSegments.Count > 0)
            {
                // 线段触发器走本地池复用，降低频繁重绘时的对象创建成本。
                return inactiveSegments.Pop();
            }

            var segmentObject = new GameObject("RuneSegmentTrigger");
            segmentObject.transform.SetParent(segmentRoot, false);
            return segmentObject.AddComponent<RuneSegmentTrigger>();
        }

        private void EnsureElementNodes()
        {
            if (elementNodes != null && elementNodes.Length > 0)
            {
                return;
            }

            elementNodes = FindObjectsByType<ElementNode>(FindObjectsInactive.Include);
        }

        private void ActivateElementNodes(Vector3[] points)
        {
            // 阵眼按场景顺序最多激活指定数量，形成本次符线的元素标记。
            EnsureElementNodes();
            ResetElementNodes();

            if (elementNodes == null)
            {
                return;
            }

            for (var i = 0; i < elementNodes.Length && ActiveElementNodeCount < maxActivatedElementNodes; i++)
            {
                var node = elementNodes[i];
                if (node == null || !node.IntersectsStroke(points))
                {
                    continue;
                }

                node.SetActiveState(true);
                ActiveElements |= node.Element;
                ActiveElementNodeCount++;
            }
        }

        private void ResetElementNodes()
        {
            if (elementNodes == null)
            {
                return;
            }

            for (var i = 0; i < elementNodes.Length; i++)
            {
                if (elementNodes[i] != null)
                {
                    elementNodes[i].SetActiveState(false);
                }
            }
        }

        private void EnsureSealField()
        {
            if (sealField != null)
            {
                return;
            }

            // 封阵运行体作为当前绘符对象的子节点创建，便于整套逻辑一起管理。
            var fieldTransform = transform.Find("SealFieldRuntime");
            var fieldObject = fieldTransform == null ? new GameObject("SealFieldRuntime") : fieldTransform.gameObject;
            fieldObject.transform.SetParent(transform, false);
            sealField = fieldObject.GetComponent<SealFieldRuntime>();
            if (sealField == null)
            {
                sealField = fieldObject.AddComponent<SealFieldRuntime>();
            }

            sealField.SetRuneForceController(runeForce);
        }

        private void EnsureSegmentRoot()
        {
            if (segmentRoot != null)
            {
                return;
            }

            var root = new GameObject("RuneSegmentPool");
            root.transform.SetParent(transform, false);
            segmentRoot = root.transform;
        }

        private void EnsureAudioSource()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        private static float DistancePointToLine(Vector2 point, Vector2 linePoint, Vector2 lineDirection)
        {
            var offset = point - linePoint;
            var projection = Vector2.Dot(offset, lineDirection);
            var closest = linePoint + lineDirection * projection;
            return Vector2.Distance(point, closest);
        }

        private static AudioClip CreateHitClip()
        {
            // MVP 临时命中音效由代码生成，后续可替换为正式音频资源。
            const int sampleRate = 22050;
            const float duration = 0.08f;
            var sampleCount = Mathf.CeilToInt(sampleRate * duration);
            var samples = new float[sampleCount];
            for (var i = 0; i < sampleCount; i++)
            {
                var t = i / (float)sampleRate;
                var envelope = 1f - i / (float)sampleCount;
                samples[i] = Mathf.Sin(t * 900f * Mathf.PI * 2f) * envelope * 0.2f;
            }

            var clip = AudioClip.Create("RuneHitTemp", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            clip.hideFlags = HideFlags.HideAndDontSave;
            return clip;
        }

        private void ShowInvalidSealHint()
        {
            SetRuneLineColor(new Color(1f, 0.35f, 0.1f, 1f));
        }

        private void SetRuneLineColor(Color color)
        {
            // 线条颜色只用于即时反馈，不改变符线命中规则。
            var lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                return;
            }

            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
        }
    }
}
