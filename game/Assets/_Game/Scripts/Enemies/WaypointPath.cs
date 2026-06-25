using System;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class WaypointPath : MonoBehaviour
    {
        [SerializeField] private Vector3[] localPoints = Array.Empty<Vector3>();

        private float[] cumulativeLengths = Array.Empty<float>();
        private float totalLength;
        private bool cacheDirty = true;

        public int PointCount => localPoints == null ? 0 : localPoints.Length;

        public float TotalLength
        {
            get
            {
                EnsureCache();
                return totalLength;
            }
        }

        public void SetLocalPoints(Vector3[] points)
        {
            if (points == null || points.Length < 2)
            {
                throw new ArgumentException("A waypoint path requires at least two points.", nameof(points));
            }

            localPoints = new Vector3[points.Length];
            Array.Copy(points, localPoints, points.Length);
            MarkDirty();
        }

        public Vector3 GetWorldPoint(int index)
        {
            if (index < 0 || index >= PointCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return transform.TransformPoint(localPoints[index]);
        }

        public Vector3 EvaluatePosition(float distance)
        {
            EnsureCache();

            if (PointCount == 0)
            {
                return transform.position;
            }

            if (PointCount == 1 || distance <= 0f)
            {
                return GetWorldPoint(0);
            }

            if (distance >= totalLength)
            {
                return GetWorldPoint(PointCount - 1);
            }

            for (var i = 1; i < cumulativeLengths.Length; i++)
            {
                if (distance > cumulativeLengths[i])
                {
                    continue;
                }

                var segmentStartDistance = cumulativeLengths[i - 1];
                var segmentLength = cumulativeLengths[i] - segmentStartDistance;
                if (segmentLength <= Mathf.Epsilon)
                {
                    return GetWorldPoint(i);
                }

                var t = (distance - segmentStartDistance) / segmentLength;
                return Vector3.Lerp(GetWorldPoint(i - 1), GetWorldPoint(i), t);
            }

            return GetWorldPoint(PointCount - 1);
        }

        private void OnValidate()
        {
            MarkDirty();
        }

        private void MarkDirty()
        {
            cacheDirty = true;
        }

        private void EnsureCache()
        {
            if (!cacheDirty)
            {
                return;
            }

            if (PointCount == 0)
            {
                cumulativeLengths = Array.Empty<float>();
                totalLength = 0f;
                cacheDirty = false;
                return;
            }

            cumulativeLengths = new float[PointCount];
            totalLength = 0f;

            for (var i = 1; i < PointCount; i++)
            {
                totalLength += Vector3.Distance(localPoints[i - 1], localPoints[i]);
                cumulativeLengths[i] = totalLength;
            }

            cacheDirty = false;
        }
    }
}
