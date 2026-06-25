using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class RuneStroke
    {
        public RuneStroke(Vector3[] rawPoints, Vector3[] points, float length)
        {
            RawPoints = rawPoints ?? new Vector3[0];
            Points = points ?? new Vector3[0];
            Length = Mathf.Max(0f, length);
        }

        public Vector3[] RawPoints { get; }
        public Vector3[] Points { get; }
        public float Length { get; }
    }
}
