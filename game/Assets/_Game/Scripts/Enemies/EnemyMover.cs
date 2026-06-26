using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 敌人路径移动器，按 WaypointPath 的距离推进并处理减速、禁锢和击退。
    public sealed class EnemyMover : MonoBehaviour
    {
        private WaypointPath path;
        private float baseSpeed;
        private float slowSpeedMultiplier = 1f;
        private float slowRemainingSeconds;
        private float immobilizeRemainingSeconds;
        private bool isPaused;

        public event Action<EnemyMover> ReachedEnd;

        public bool IsMoving { get; private set; }
        public float DistanceTravelled { get; private set; }
        public bool IsPaused => isPaused;
        public bool IsImmobilized => immobilizeRemainingSeconds > 0f;
        public float CurrentSpeedMultiplier => IsImmobilized ? 0f : slowRemainingSeconds > 0f ? slowSpeedMultiplier : 1f;
        public float CurrentSpeed => baseSpeed * CurrentSpeedMultiplier;

        public void Begin(WaypointPath waypointPath, float moveSpeed)
        {
            // 开始移动时重置所有临时控制效果，并定位到路径起点。
            path = waypointPath != null ? waypointPath : throw new ArgumentNullException(nameof(waypointPath));
            baseSpeed = Mathf.Max(0.01f, moveSpeed);
            slowSpeedMultiplier = 1f;
            slowRemainingSeconds = 0f;
            immobilizeRemainingSeconds = 0f;
            isPaused = false;
            DistanceTravelled = 0f;
            IsMoving = true;
            transform.position = path.EvaluatePosition(0f);
        }

        public void SetPaused(bool paused)
        {
            isPaused = paused;
        }

        public bool ApplyImmobilize(float seconds)
        {
            if (seconds <= 0f)
            {
                return false;
            }

            immobilizeRemainingSeconds = Mathf.Max(immobilizeRemainingSeconds, seconds);
            return true;
        }

        public bool ApplySlow(float speedMultiplier, float seconds)
        {
            // 多个减速叠加时保留更强的减速倍率，并延长剩余时间。
            if (seconds <= 0f || speedMultiplier >= 1f)
            {
                return false;
            }

            speedMultiplier = Mathf.Clamp(speedMultiplier, 0.05f, 1f);
            if (slowRemainingSeconds <= 0f || speedMultiplier < slowSpeedMultiplier)
            {
                slowSpeedMultiplier = speedMultiplier;
            }

            slowRemainingSeconds = Mathf.Max(slowRemainingSeconds, seconds);
            return true;
        }

        public bool KnockbackAlongPath(float distance)
        {
            // 击退通过减少已行进距离实现，敌人仍严格沿路径移动。
            if (path == null || distance <= 0f)
            {
                return false;
            }

            DistanceTravelled = Mathf.Max(0f, DistanceTravelled - distance);
            transform.position = path.EvaluatePosition(DistanceTravelled);
            return true;
        }

        public void Tick(float deltaTime)
        {
            // 暂停、未开始或缺少路径时不推进距离。
            if (!IsMoving || isPaused || path == null)
            {
                return;
            }

            deltaTime = Mathf.Max(0f, deltaTime);
            var speedMultiplier = CurrentSpeedMultiplier;
            DistanceTravelled += baseSpeed * speedMultiplier * deltaTime;
            TickImmobilize(deltaTime);
            TickSlow(deltaTime);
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
            baseSpeed = 0f;
            slowSpeedMultiplier = 1f;
            slowRemainingSeconds = 0f;
            immobilizeRemainingSeconds = 0f;
            isPaused = false;
        }

        private void TickImmobilize(float deltaTime)
        {
            if (immobilizeRemainingSeconds <= 0f)
            {
                return;
            }

            immobilizeRemainingSeconds = Mathf.Max(0f, immobilizeRemainingSeconds - deltaTime);
        }

        private void TickSlow(float deltaTime)
        {
            if (slowRemainingSeconds <= 0f)
            {
                return;
            }

            slowRemainingSeconds -= deltaTime;
            if (slowRemainingSeconds <= 0f)
            {
                slowRemainingSeconds = 0f;
                slowSpeedMultiplier = 1f;
            }
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }
    }
}
