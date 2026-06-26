using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 符线可激活的阵眼类型，当前 MVP 只包含火与风两种。
    [Flags]
    public enum RuneElementFlags
    {
        None = 0,
        Fire = 1,
        Wind = 2
    }

    // 场景中的阵眼节点，负责判断笔画是否经过半径并切换激活视觉。
    public sealed class ElementNode : MonoBehaviour
    {
        [SerializeField] private RuneElementFlags element = RuneElementFlags.Fire;
        [SerializeField] private float activationRadius = 0.55f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color inactiveColor = Color.white;
        [SerializeField] private Color activeColor = Color.yellow;

        public RuneElementFlags Element => element;
        public float ActivationRadius => Mathf.Max(0.01f, activationRadius);
        public bool IsActive { get; private set; }

        public void Configure(RuneElementFlags elementType, float radius)
        {
            element = elementType;
            activationRadius = Mathf.Max(0.01f, radius);
            ApplyVisualState();
        }

        public void SetActiveState(bool active)
        {
            IsActive = active;
            ApplyVisualState();
        }

        public bool IntersectsStroke(Vector3[] points)
        {
            // 使用点到线段距离而不是碰撞器，保证 EditMode 下也能测试阵眼激活。
            if (points == null || points.Length < 2)
            {
                return false;
            }

            var center = transform.position;
            for (var i = 1; i < points.Length; i++)
            {
                if (DistancePointToSegment(center, points[i - 1], points[i]) <= ActivationRadius)
                {
                    return true;
                }
            }

            return false;
        }

        public static float DistancePointToSegment(Vector3 point, Vector3 start, Vector3 end)
        {
            // 退化线段按点距离处理，避免极短采样段造成除零。
            var segment = end - start;
            var lengthSquared = segment.sqrMagnitude;
            if (lengthSquared <= Mathf.Epsilon)
            {
                return Vector3.Distance(point, start);
            }

            var t = Mathf.Clamp01(Vector3.Dot(point - start, segment) / lengthSquared);
            var closest = start + segment * t;
            return Vector3.Distance(point, closest);
        }

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                inactiveColor = spriteRenderer.color;
            }

            ApplyVisualState();
        }

        private void ApplyVisualState()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer == null)
            {
                return;
            }

            spriteRenderer.color = IsActive ? activeColor : inactiveColor;
            transform.localScale = Vector3.one * (IsActive ? 1.18f : 1f);
        }
    }
}
