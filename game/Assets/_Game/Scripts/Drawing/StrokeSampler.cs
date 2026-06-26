using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // 笔迹采样器，限制最小采样间距和单笔最大长度。
    public sealed class StrokeSampler
    {
        private readonly List<Vector3> points = new List<Vector3>();

        public StrokeSampler(float minSampleDistance, float maxLength)
        {
            MinSampleDistance = Mathf.Max(0.001f, minSampleDistance);
            MaxLength = Mathf.Max(0.01f, maxLength);
        }

        public float MinSampleDistance { get; }
        public float MaxLength { get; }
        public float Length { get; private set; }
        public bool IsDrawing { get; private set; }
        public bool ReachedMaxLength { get; private set; }
        public int PointCount => points.Count;

        public void Begin(Vector3 point)
        {
            // 起笔时清空上一笔状态，第一点直接进入采样列表。
            points.Clear();
            points.Add(point);
            Length = 0f;
            IsDrawing = true;
            ReachedMaxLength = false;
        }

        public bool TryAppend(Vector3 point)
        {
            // 未在绘制、已达上限或没有起点时不接受追加采样。
            if (!IsDrawing || ReachedMaxLength || points.Count == 0)
            {
                return false;
            }

            var last = points[points.Count - 1];
            var segmentLength = Vector3.Distance(last, point);
            if (segmentLength < MinSampleDistance)
            {
                return false;
            }

            var remaining = MaxLength - Length;
            if (segmentLength > remaining)
            {
                // 超出最大长度时把末点截断到允许长度，保证预览与规则一致。
                var direction = (point - last).normalized;
                point = last + direction * remaining;
                segmentLength = remaining;
                ReachedMaxLength = true;
            }

            points.Add(point);
            Length += segmentLength;
            return true;
        }

        public RuneStroke End(float simplifyTolerance, int maxPoints)
        {
            // 结束时同时返回原始采样和简化后的规则点。
            IsDrawing = false;
            var raw = points.ToArray();
            var simplified = StrokeSimplifier.Simplify(raw, simplifyTolerance, maxPoints);
            return new RuneStroke(raw, simplified, Length);
        }

        public void Clear()
        {
            points.Clear();
            Length = 0f;
            IsDrawing = false;
            ReachedMaxLength = false;
        }

        public Vector3[] GetPreviewPoints()
        {
            return points.ToArray();
        }
    }
}
