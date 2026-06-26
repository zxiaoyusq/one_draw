using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 封阵校验失败原因，用于提示和测试定位。
    public enum SealValidationReason
    {
        None,
        NotEnoughPoints,
        NotClosed,
        AreaTooSmall,
        SelfIntersecting
    }

    // 封阵校验结果，携带是否有效、失败原因、多边形点和面积。
    public readonly struct SealValidationResult
    {
        public SealValidationResult(bool isValid, SealValidationReason reason, Vector3[] polygonPoints, float area, float closureDistance)
        {
            IsValid = isValid;
            Reason = reason;
            PolygonPoints = polygonPoints ?? Array.Empty<Vector3>();
            Area = area;
            ClosureDistance = closureDistance;
        }

        public bool IsValid { get; }
        public SealValidationReason Reason { get; }
        public Vector3[] PolygonPoints { get; }
        public float Area { get; }
        public float ClosureDistance { get; }
        public bool IsClosedAttempt => Reason != SealValidationReason.NotClosed && Reason != SealValidationReason.NotEnoughPoints;
    }

    // 笔迹规则校验工具，负责闭合、面积、自交和点在多边形内判定。
    public static class StrokeValidator
    {
        public const float DefaultCloseDistance = 0.5f;
        public const float DefaultMinimumArea = 1f;
        public const int DefaultMinimumPointCount = 5;

        public static SealValidationResult ValidateSeal(
            RuneStroke stroke,
            float closeDistance = DefaultCloseDistance,
            float minimumArea = DefaultMinimumArea,
            int minimumPointCount = DefaultMinimumPointCount)
        {
            return ValidateSeal(stroke == null ? null : stroke.Points, closeDistance, minimumArea, minimumPointCount);
        }

        public static SealValidationResult ValidateSeal(
            Vector3[] points,
            float closeDistance = DefaultCloseDistance,
            float minimumArea = DefaultMinimumArea,
            int minimumPointCount = DefaultMinimumPointCount)
        {
            // 封阵至少需要足够点数、首尾闭合、面积达标且不自交。
            if (points == null || points.Length < minimumPointCount)
            {
                return new SealValidationResult(false, SealValidationReason.NotEnoughPoints, Array.Empty<Vector3>(), 0f, float.PositiveInfinity);
            }

            var closureDistance = Vector3.Distance(points[0], points[points.Length - 1]);
            if (closureDistance > closeDistance)
            {
                return new SealValidationResult(false, SealValidationReason.NotClosed, Array.Empty<Vector3>(), 0f, closureDistance);
            }

            var polygon = BuildPolygonPoints(points, closeDistance);
            if (polygon.Length < minimumPointCount - 1)
            {
                return new SealValidationResult(false, SealValidationReason.NotEnoughPoints, polygon, 0f, closureDistance);
            }

            var area = Mathf.Abs(CalculateSignedArea(polygon));
            if (area < minimumArea)
            {
                return new SealValidationResult(false, SealValidationReason.AreaTooSmall, polygon, area, closureDistance);
            }

            if (HasSelfIntersection(polygon))
            {
                return new SealValidationResult(false, SealValidationReason.SelfIntersecting, polygon, area, closureDistance);
            }

            return new SealValidationResult(true, SealValidationReason.None, polygon, area, closureDistance);
        }

        public static float CalculateSignedArea(Vector3[] polygon)
        {
            if (polygon == null || polygon.Length < 3)
            {
                return 0f;
            }

            var area = 0f;
            for (var i = 0; i < polygon.Length; i++)
            {
                var current = polygon[i];
                var next = polygon[(i + 1) % polygon.Length];
                area += current.x * next.y - next.x * current.y;
            }

            return area * 0.5f;
        }

        public static bool ContainsPoint(Vector3[] polygon, Vector3 point)
        {
            // 使用射线法判断点是否位于封阵多边形内。
            if (polygon == null || polygon.Length < 3)
            {
                return false;
            }

            var inside = false;
            var x = point.x;
            var y = point.y;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
            {
                var pi = polygon[i];
                var pj = polygon[j];
                var intersects = (pi.y > y) != (pj.y > y) &&
                    x < (pj.x - pi.x) * (y - pi.y) / (pj.y - pi.y) + pi.x;
                if (intersects)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static Vector3[] BuildPolygonPoints(Vector3[] points, float closeDistance)
        {
            var lastIndex = points.Length - 1;
            if (Vector3.Distance(points[0], points[lastIndex]) <= closeDistance)
            {
                lastIndex--;
            }

            var polygon = new Vector3[lastIndex + 1];
            for (var i = 0; i <= lastIndex; i++)
            {
                polygon[i] = new Vector3(points[i].x, points[i].y, 0f);
            }

            return polygon;
        }

        private static bool HasSelfIntersection(Vector3[] polygon)
        {
            // 检查非相邻边是否相交，相邻边共享端点不视为自交。
            for (var i = 0; i < polygon.Length; i++)
            {
                var a1 = polygon[i];
                var a2 = polygon[(i + 1) % polygon.Length];
                for (var j = i + 1; j < polygon.Length; j++)
                {
                    if (AreAdjacentEdges(i, j, polygon.Length))
                    {
                        continue;
                    }

                    var b1 = polygon[j];
                    var b2 = polygon[(j + 1) % polygon.Length];
                    if (SegmentsIntersect(a1, a2, b1, b2))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool AreAdjacentEdges(int a, int b, int length)
        {
            return Mathf.Abs(a - b) == 1 || (a == 0 && b == length - 1);
        }

        private static bool SegmentsIntersect(Vector3 a1, Vector3 a2, Vector3 b1, Vector3 b2)
        {
            var o1 = Orientation(a1, a2, b1);
            var o2 = Orientation(a1, a2, b2);
            var o3 = Orientation(b1, b2, a1);
            var o4 = Orientation(b1, b2, a2);

            if (o1 != o2 && o3 != o4)
            {
                return true;
            }

            return o1 == 0 && OnSegment(a1, b1, a2) ||
                o2 == 0 && OnSegment(a1, b2, a2) ||
                o3 == 0 && OnSegment(b1, a1, b2) ||
                o4 == 0 && OnSegment(b1, a2, b2);
        }

        private static int Orientation(Vector3 a, Vector3 b, Vector3 c)
        {
            var value = (b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y);
            if (Mathf.Abs(value) <= 0.0001f)
            {
                return 0;
            }

            return value > 0f ? 1 : 2;
        }

        private static bool OnSegment(Vector3 a, Vector3 b, Vector3 c)
        {
            return b.x <= Mathf.Max(a.x, c.x) + 0.0001f &&
                b.x + 0.0001f >= Mathf.Min(a.x, c.x) &&
                b.y <= Mathf.Max(a.y, c.y) + 0.0001f &&
                b.y + 0.0001f >= Mathf.Min(a.y, c.y);
        }
    }
}
