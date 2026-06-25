using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    public static class StrokeSimplifier
    {
        public static Vector3[] Simplify(Vector3[] points, float tolerance, int maxPoints)
        {
            if (points == null || points.Length == 0)
            {
                return new Vector3[0];
            }

            if (points.Length <= 2)
            {
                return Copy(points);
            }

            var keep = new bool[points.Length];
            keep[0] = true;
            keep[points.Length - 1] = true;
            SimplifySection(points, keep, 0, points.Length - 1, Mathf.Max(0f, tolerance));

            var simplified = new List<Vector3>();
            for (var i = 0; i < points.Length; i++)
            {
                if (keep[i])
                {
                    simplified.Add(points[i]);
                }
            }

            var result = simplified.ToArray();
            if (maxPoints > 1 && result.Length > maxPoints)
            {
                result = ResampleByDistance(result, maxPoints);
            }

            return result;
        }

        public static float CalculateLength(Vector3[] points)
        {
            if (points == null || points.Length < 2)
            {
                return 0f;
            }

            var length = 0f;
            for (var i = 1; i < points.Length; i++)
            {
                length += Vector3.Distance(points[i - 1], points[i]);
            }

            return length;
        }

        private static void SimplifySection(Vector3[] points, bool[] keep, int startIndex, int endIndex, float tolerance)
        {
            var maxDistance = 0f;
            var maxIndex = -1;

            for (var i = startIndex + 1; i < endIndex; i++)
            {
                var distance = PerpendicularDistance(points[i], points[startIndex], points[endIndex]);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    maxIndex = i;
                }
            }

            if (maxIndex < 0 || maxDistance <= tolerance)
            {
                return;
            }

            keep[maxIndex] = true;
            SimplifySection(points, keep, startIndex, maxIndex, tolerance);
            SimplifySection(points, keep, maxIndex, endIndex, tolerance);
        }

        private static float PerpendicularDistance(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
        {
            var line = lineEnd - lineStart;
            var lengthSquared = line.sqrMagnitude;
            if (lengthSquared <= Mathf.Epsilon)
            {
                return Vector3.Distance(point, lineStart);
            }

            var t = Mathf.Clamp01(Vector3.Dot(point - lineStart, line) / lengthSquared);
            var projection = lineStart + line * t;
            return Vector3.Distance(point, projection);
        }

        private static Vector3[] ResampleByDistance(Vector3[] points, int maxPoints)
        {
            var totalLength = CalculateLength(points);
            if (totalLength <= Mathf.Epsilon)
            {
                return new[] { points[0], points[points.Length - 1] };
            }

            var result = new Vector3[maxPoints];
            result[0] = points[0];
            result[maxPoints - 1] = points[points.Length - 1];

            var spacing = totalLength / (maxPoints - 1);
            var segmentIndex = 1;
            var distanceBeforeSegment = 0f;

            for (var i = 1; i < maxPoints - 1; i++)
            {
                var targetDistance = spacing * i;
                while (segmentIndex < points.Length - 1)
                {
                    var segmentLength = Vector3.Distance(points[segmentIndex - 1], points[segmentIndex]);
                    if (distanceBeforeSegment + segmentLength >= targetDistance)
                    {
                        break;
                    }

                    distanceBeforeSegment += segmentLength;
                    segmentIndex++;
                }

                var currentSegmentLength = Vector3.Distance(points[segmentIndex - 1], points[segmentIndex]);
                var t = currentSegmentLength <= Mathf.Epsilon
                    ? 0f
                    : (targetDistance - distanceBeforeSegment) / currentSegmentLength;
                result[i] = Vector3.Lerp(points[segmentIndex - 1], points[segmentIndex], Mathf.Clamp01(t));
            }

            return result;
        }

        private static Vector3[] Copy(Vector3[] points)
        {
            var copy = new Vector3[points.Length];
            System.Array.Copy(points, copy, points.Length);
            return copy;
        }
    }
}
