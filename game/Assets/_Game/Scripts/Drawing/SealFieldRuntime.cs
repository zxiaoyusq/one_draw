using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(PolygonCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    // 封阵运行体，负责闭合符阵内的敌人追踪、周期印记、减速和禁锢。
    public sealed class SealFieldRuntime : MonoBehaviour
    {
        private readonly List<EnemyController> trackedEnemies = new List<EnemyController>();
        private readonly Dictionary<EnemyController, float> nextMarkTimes = new Dictionary<EnemyController, float>();

        [SerializeField] private RuneForceController runeForce;
        [SerializeField] private int markForceGain = 4;

        private PolygonCollider2D polygonCollider;
        private Rigidbody2D body;
        private Vector3[] polygonPoints = System.Array.Empty<Vector3>();
        private float markTickSeconds = 1f;
        private float slowSpeedMultiplier = 0.75f;
        private float immobilizeSeconds = 0.5f;
        private int immobilizeMarkThreshold = 3;

        public int TrackedEnemyCount => trackedEnemies.Count;
        public int PolygonPointCount => polygonPoints.Length;
        public bool IsConfigured { get; private set; }
        public float Area { get; private set; }
        public float EdictDamageMultiplier { get; private set; } = 1f;

        public void SetRuneForceController(RuneForceController controller)
        {
            runeForce = controller;
        }

        public void Configure(
            Vector3[] points,
            float tickSeconds,
            float speedMultiplier,
            int stunMarkThreshold,
            float stunSeconds,
            float edictDamageMultiplier = 1f)
        {
            EnsureComponents();
            // 保存多边形副本，防止外部复用点数组时影响当前封阵。
            polygonPoints = points == null ? System.Array.Empty<Vector3>() : (Vector3[])points.Clone();
            Area = Mathf.Abs(StrokeValidator.CalculateSignedArea(polygonPoints));
            markTickSeconds = Mathf.Max(0.1f, tickSeconds);
            slowSpeedMultiplier = Mathf.Clamp(speedMultiplier, 0.05f, 1f);
            immobilizeMarkThreshold = Mathf.Max(1, stunMarkThreshold);
            immobilizeSeconds = Mathf.Max(0f, stunSeconds);
            EdictDamageMultiplier = Mathf.Max(0.01f, edictDamageMultiplier);

            var path = new Vector2[polygonPoints.Length];
            for (var i = 0; i < polygonPoints.Length; i++)
            {
                // PolygonCollider2D 只需要二维路径，运行时规则统一投影到 XY 平面。
                path[i] = polygonPoints[i];
            }

            polygonCollider.pathCount = 1;
            polygonCollider.SetPath(0, path);
            polygonCollider.isTrigger = true;

            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.simulated = true;

            IsConfigured = polygonPoints.Length >= 3;
            gameObject.SetActive(IsConfigured);
        }

        public void Clear()
        {
            trackedEnemies.Clear();
            nextMarkTimes.Clear();
            polygonPoints = System.Array.Empty<Vector3>();
            Area = 0f;
            EdictDamageMultiplier = 1f;
            IsConfigured = false;
            gameObject.SetActive(false);
        }

        public bool ContainsPoint(Vector3 point)
        {
            return StrokeValidator.ContainsPoint(polygonPoints, point);
        }

        public bool TryTrackEnemy(EnemyController enemy, float now)
        {
            // 只追踪当前位于封阵内且尚未登记的敌人，避免重复写入计时字典。
            if (!IsConfigured || enemy == null || trackedEnemies.Contains(enemy) || !ContainsPoint(enemy.transform.position))
            {
                return false;
            }

            trackedEnemies.Add(enemy);
            nextMarkTimes[enemy] = now + markTickSeconds;
            enemy.ApplySlow(slowSpeedMultiplier, markTickSeconds + 0.1f);
            return true;
        }

        public void TickTrackedEnemies(float now)
        {
            // 倒序遍历便于移除离开封阵或失效的敌人。
            for (var i = trackedEnemies.Count - 1; i >= 0; i--)
            {
                var enemy = trackedEnemies[i];
                if (enemy == null || !enemy.gameObject.activeInHierarchy || !ContainsPoint(enemy.transform.position))
                {
                    trackedEnemies.RemoveAt(i);
                    if (enemy != null)
                    {
                        nextMarkTimes.Remove(enemy);
                    }
                    continue;
                }

                enemy.ApplySlow(slowSpeedMultiplier, markTickSeconds + 0.1f);
                if (!nextMarkTimes.TryGetValue(enemy, out var nextMarkTime) || now < nextMarkTime)
                {
                    continue;
                }

                if (enemy.Marks != null)
                {
                    // 每次成功追加印记都会给符势充能，形成封阵控场收益。
                    if (enemy.Marks.AddMark(1))
                    {
                        runeForce?.Gain(markForceGain);
                    }

                    if (enemy.CanBeImmobilizedBySeal && enemy.Marks.MarkCount >= immobilizeMarkThreshold)
                    {
                        enemy.ApplyImmobilize(immobilizeSeconds);
                    }
                }

                nextMarkTimes[enemy] = now + markTickSeconds;
            }
        }

        private void Awake()
        {
            EnsureComponents();
            gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (!IsConfigured)
            {
                return;
            }

            TickTrackedEnemies(Time.time);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryTrackFromCollider(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryTrackFromCollider(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var enemy = other == null ? null : other.GetComponentInParent<EnemyController>();
            if (enemy == null)
            {
                return;
            }

            trackedEnemies.Remove(enemy);
            nextMarkTimes.Remove(enemy);
        }

        private void TryTrackFromCollider(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            TryTrackEnemy(other.GetComponentInParent<EnemyController>(), Time.time);
        }

        private void EnsureComponents()
        {
            if (polygonCollider == null)
            {
                polygonCollider = GetComponent<PolygonCollider2D>();
            }

            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }
        }
    }
}
