using System;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OneStrokeDemon
{
    [RequireComponent(typeof(LineRenderer))]
    // 玩家绘符输入控制器，统一处理鼠标/触屏采样、预览线和确认事件。
    public sealed class StrokeInputController : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private EventSystem eventSystem;
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private WaveController waveController;
        [SerializeField] private bool requireWaveDrawingState;
        [SerializeField] private bool blockUi = true;
        [SerializeField] private Rect normalizedDrawableArea = new Rect(0f, 0f, 1f, 1f);
        [SerializeField] private float maxLength = 14f;
        [SerializeField] private float minSampleDistance = 0.1f;
        [SerializeField] private float simplifyTolerance = 0.04f;
        [SerializeField] private int maxSimplifiedPoints = 64;

        private StrokeSampler sampler;
        private int activeFingerId = -1;
        private bool externalDrawingAllowed;

        public event Action<RuneStroke> StrokeConfirmed;
        public event Action StrokeCleared;

        public RuneStroke ConfirmedStroke { get; private set; }
        public bool IsConfirmed { get; private set; }
        public bool IsDrawing => sampler != null && sampler.IsDrawing;
        public int CurrentPointCount => sampler == null ? 0 : sampler.PointCount;
        public float CurrentLength => sampler == null ? 0f : sampler.Length;
        public bool ReachedMaxLength => sampler != null && sampler.ReachedMaxLength;
        public int PreviewPositionCount => lineRenderer == null ? 0 : lineRenderer.positionCount;
        public float MaxLength => maxLength;

        public void ApplyConfig(BattleBalanceConfig config)
        {
            // 输入采样参数由配置控制；重建 sampler 让长度上限立即生效。
            if (config == null)
            {
                return;
            }

            maxLength = Mathf.Max(0.01f, config.strokeMaxLength);
            minSampleDistance = Mathf.Max(0.01f, config.strokeMinSampleDistance);
            simplifyTolerance = Mathf.Max(0f, config.strokeSimplifyTolerance);
            maxSimplifiedPoints = Mathf.Max(2, config.strokeMaxSimplifiedPoints);
            sampler = new StrokeSampler(minSampleDistance, maxLength);
        }

        public bool BeginStrokeAtScreen(Vector2 screenPosition, bool isOverUi = false)
        {
            // 起笔必须满足战斗状态、未确认、UI 遮挡和可绘制区域约束。
            if (IsConfirmed || !CanDraw() || !IsScreenPositionDrawable(screenPosition, isOverUi))
            {
                return false;
            }

            EnsureSampler();
            ConfirmedStroke = null;
            IsConfirmed = false;
            sampler.Begin(ScreenToWorld(screenPosition));
            UpdatePreview();
            return true;
        }

        public bool AppendStrokeAtScreen(Vector2 screenPosition, bool isOverUi = false)
        {
            if (sampler == null || !sampler.IsDrawing || !IsScreenPositionDrawable(screenPosition, isOverUi))
            {
                return false;
            }

            var appended = sampler.TryAppend(ScreenToWorld(screenPosition));
            if (appended)
            {
                UpdatePreview();
            }

            return appended;
        }

        public RuneStroke EndStroke()
        {
            if (sampler == null || !sampler.IsDrawing)
            {
                return null;
            }

            var stroke = sampler.End(simplifyTolerance, maxSimplifiedPoints);
            UpdatePreview(stroke.RawPoints);
            return stroke;
        }

        public RuneStroke Confirm()
        {
            // 确认时如果仍在绘制，先结束采样再生成最终笔迹。
            RuneStroke stroke;
            if (sampler != null && sampler.IsDrawing)
            {
                stroke = EndStroke();
            }
            else
            {
                stroke = new RuneStroke(
                    sampler == null ? new Vector3[0] : sampler.GetPreviewPoints(),
                    sampler == null ? new Vector3[0] : StrokeSimplifier.Simplify(sampler.GetPreviewPoints(), simplifyTolerance, maxSimplifiedPoints),
                    sampler == null ? 0f : sampler.Length);
            }

            if (stroke == null || stroke.Points.Length < 2)
            {
                return null;
            }

            ConfirmedStroke = stroke;
            IsConfirmed = true;
            UpdatePreview(stroke.Points);
            StrokeConfirmed?.Invoke(stroke);
            return stroke;
        }

        public void ConfirmCurrentStroke()
        {
            Confirm();
        }

        public void Redraw()
        {
            // 重绘会清空当前采样、确认状态和预览线，并通知运行时清理符线。
            EnsureSampler();
            sampler.Clear();
            ConfirmedStroke = null;
            IsConfirmed = false;
            activeFingerId = -1;
            if (lineRenderer != null)
            {
                lineRenderer.positionCount = 0;
            }

            StrokeCleared?.Invoke();
        }

        public void SetExternalDrawingAllowed(bool allowed)
        {
            externalDrawingAllowed = allowed;
        }

        public bool IsScreenPositionDrawable(Vector2 screenPosition, bool isOverUi = false)
        {
            if (isOverUi || !IsInsideDrawableArea(screenPosition))
            {
                return false;
            }

            if (!blockUi || eventSystem == null)
            {
                return true;
            }

            return !eventSystem.IsPointerOverGameObject(activeFingerId);
        }

        private void Awake()
        {
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }

            if (eventSystem == null)
            {
                eventSystem = EventSystem.current;
            }

            if (lineRenderer == null)
            {
                lineRenderer = GetComponent<LineRenderer>();
            }

            ConfigureLineRenderer();
            EnsureSampler();
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            UpdateInputSystem();
#elif ENABLE_LEGACY_INPUT_MANAGER
            UpdateTouchInput();
            UpdateMouseInput();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        private void UpdateInputSystem()
        {
            // 新输入系统下优先处理主触点，编辑器鼠标作为无触屏时的回退输入。
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                var touch = Touchscreen.current.primaryTouch;
                activeFingerId = touch.touchId.ReadValue();
                var position = touch.position.ReadValue();
                var overUi = eventSystem != null && eventSystem.IsPointerOverGameObject(activeFingerId);

                if (touch.press.wasPressedThisFrame)
                {
                    BeginStrokeAtScreen(position, overUi);
                }
                else
                {
                    AppendStrokeAtScreen(position, overUi);
                }

                return;
            }

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
            {
                EndStroke();
                activeFingerId = -1;
                return;
            }

            if (Mouse.current == null)
            {
                return;
            }

            activeFingerId = -1;
            var mousePosition = Mouse.current.position.ReadValue();
            var mouseOverUi = eventSystem != null && eventSystem.IsPointerOverGameObject();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                BeginStrokeAtScreen(mousePosition, mouseOverUi);
            }
            else if (Mouse.current.leftButton.isPressed)
            {
                AppendStrokeAtScreen(mousePosition, mouseOverUi);
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                EndStroke();
            }
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        private void UpdateTouchInput()
        {
            // 旧输入管理器路径保留移动端触屏支持。
            if (Input.touchCount == 0)
            {
                return;
            }

            var touch = Input.GetTouch(0);
            activeFingerId = touch.fingerId;
            var overUi = eventSystem != null && eventSystem.IsPointerOverGameObject(touch.fingerId);

            if (touch.phase == TouchPhase.Began)
            {
                BeginStrokeAtScreen(touch.position, overUi);
            }
            else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                AppendStrokeAtScreen(touch.position, overUi);
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                EndStroke();
                activeFingerId = -1;
            }
        }

        private void UpdateMouseInput()
        {
            if (Input.touchCount > 0)
            {
                return;
            }

            activeFingerId = -1;
            var screenPosition = (Vector2)Input.mousePosition;
            var overUi = eventSystem != null && eventSystem.IsPointerOverGameObject();

            if (Input.GetMouseButtonDown(0))
            {
                BeginStrokeAtScreen(screenPosition, overUi);
            }
            else if (Input.GetMouseButton(0))
            {
                AppendStrokeAtScreen(screenPosition, overUi);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                EndStroke();
            }
        }
#endif

        private bool CanDraw()
        {
            // 外部授权可用于测试或教程强制开放绘制权限。
            return externalDrawingAllowed || !requireWaveDrawingState || waveController == null || waveController.DrawingEnabled;
        }

        private bool IsInsideDrawableArea(Vector2 screenPosition)
        {
            if (Screen.width <= 0 || Screen.height <= 0)
            {
                return false;
            }

            var normalized = new Vector2(screenPosition.x / Screen.width, screenPosition.y / Screen.height);
            return normalizedDrawableArea.Contains(normalized);
        }

        private Vector3 ScreenToWorld(Vector2 screenPosition)
        {
            // 统一把屏幕点投影到 XY 平面，保证绘符逻辑不依赖相机深度。
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }

            var distance = worldCamera == null ? 0f : Mathf.Abs(worldCamera.transform.position.z);
            var world = worldCamera == null
                ? new Vector3(screenPosition.x, screenPosition.y, 0f)
                : worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, distance));
            world.z = 0f;
            return world;
        }

        private void EnsureSampler()
        {
            if (sampler == null)
            {
                sampler = new StrokeSampler(minSampleDistance, maxLength);
            }
        }

        private void ConfigureLineRenderer()
        {
            if (lineRenderer == null)
            {
                return;
            }

            lineRenderer.useWorldSpace = true;
            lineRenderer.positionCount = 0;
            lineRenderer.startWidth = 0.08f;
            lineRenderer.endWidth = 0.08f;
            lineRenderer.numCapVertices = 4;
            lineRenderer.sortingLayerName = "Rune";
            lineRenderer.sortingOrder = 20;
        }

        private void UpdatePreview()
        {
            if (sampler == null)
            {
                return;
            }

            UpdatePreview(sampler.GetPreviewPoints());
        }

        private void UpdatePreview(Vector3[] points)
        {
            if (lineRenderer == null)
            {
                return;
            }

            lineRenderer.positionCount = points == null ? 0 : points.Length;
            if (points != null && points.Length > 0)
            {
                lineRenderer.SetPositions(points);
            }
        }
    }
}
