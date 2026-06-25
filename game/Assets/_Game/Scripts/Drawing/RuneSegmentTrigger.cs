using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class RuneSegmentTrigger : MonoBehaviour
    {
        private BoxCollider2D boxCollider;
        private Rigidbody2D body;
        private OpenRuneRuntime owner;
        private int damage;
        private float cooldownSeconds;
        private float slowSpeedMultiplier;
        private float slowSeconds;

        public int SegmentId { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public Vector3 EndPoint { get; private set; }
        public float Length { get; private set; }

        public void Configure(
            int segmentId,
            Vector3 startPoint,
            Vector3 endPoint,
            float width,
            int baseDamage,
            float segmentCooldownSeconds,
            float speedMultiplier,
            float slowDurationSeconds,
            OpenRuneRuntime runtimeOwner)
        {
            EnsureComponents();

            SegmentId = segmentId;
            StartPoint = startPoint;
            EndPoint = endPoint;
            Length = Vector3.Distance(startPoint, endPoint);
            damage = Mathf.Max(0, baseDamage);
            cooldownSeconds = Mathf.Max(0f, segmentCooldownSeconds);
            slowSpeedMultiplier = Mathf.Clamp(speedMultiplier, 0.05f, 1f);
            slowSeconds = Mathf.Max(0f, slowDurationSeconds);
            owner = runtimeOwner;

            var midpoint = (startPoint + endPoint) * 0.5f;
            var direction = endPoint - startPoint;
            transform.position = midpoint;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            boxCollider.isTrigger = true;
            boxCollider.offset = Vector2.zero;
            boxCollider.size = new Vector2(Mathf.Max(0.01f, Length), Mathf.Max(0.01f, width));

            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.simulated = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            owner = null;
            gameObject.SetActive(false);
        }

        public bool TryApply(EnemyController enemy, float now)
        {
            if (enemy == null || !enemy.TryRecordRuneSegmentHit(SegmentId, now, cooldownSeconds))
            {
                return false;
            }

            var marked = enemy.Marks != null && enemy.Marks.AddMark(1);
            var slowed = enemy.ApplySlow(slowSpeedMultiplier, slowSeconds);
            enemy.PlayHitFeedback();
            owner?.PlayTemporaryHitAudio();

            var damaged = enemy.Damageable != null && enemy.Damageable.TakeDamage(damage);
            return marked || slowed || damaged;
        }

        private void Awake()
        {
            EnsureComponents();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryApplyFromCollider(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryApplyFromCollider(other);
        }

        private void TryApplyFromCollider(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            TryApply(other.GetComponentInParent<EnemyController>(), Time.time);
        }

        private void EnsureComponents()
        {
            if (boxCollider == null)
            {
                boxCollider = GetComponent<BoxCollider2D>();
            }

            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }
        }
    }
}
