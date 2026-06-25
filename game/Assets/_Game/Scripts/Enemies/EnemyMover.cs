using System;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class EnemyMover : MonoBehaviour
    {
        private WaypointPath path;
        private float speed;

        public event Action<EnemyMover> ReachedEnd;

        public bool IsMoving { get; private set; }
        public float DistanceTravelled { get; private set; }

        public void Begin(WaypointPath waypointPath, float moveSpeed)
        {
            path = waypointPath != null ? waypointPath : throw new ArgumentNullException(nameof(waypointPath));
            speed = Mathf.Max(0.01f, moveSpeed);
            DistanceTravelled = 0f;
            IsMoving = true;
            transform.position = path.EvaluatePosition(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!IsMoving || path == null)
            {
                return;
            }

            DistanceTravelled += speed * Mathf.Max(0f, deltaTime);
            var endDistance = path.TotalLength;

            if (DistanceTravelled >= endDistance)
            {
                DistanceTravelled = endDistance;
                transform.position = path.EvaluatePosition(endDistance);
                IsMoving = false;
                ReachedEnd?.Invoke(this);
                return;
            }

            transform.position = path.EvaluatePosition(DistanceTravelled);
        }

        public void Stop()
        {
            IsMoving = false;
            path = null;
            speed = 0f;
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }
    }
}
