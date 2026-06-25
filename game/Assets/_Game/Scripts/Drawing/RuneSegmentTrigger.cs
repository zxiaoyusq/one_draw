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
        private RuneElementFlags elementFlags;
        private float fireDamagePerSecond;
        private float fireSeconds;
        private float windKnockbackDistance;
        private float windCooldownSeconds;
        private int triggerCount;
        private float disabledUntil = float.NegativeInfinity;

        public int SegmentId { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public Vector3 EndPoint { get; private set; }
        public float Length { get; private set; }
        public int TriggerCount => triggerCount;
        public float DisabledUntil => disabledUntil;

        public void Configure(
            int segmentId,
            Vector3 startPoint,
            Vector3 endPoint,
            float width,
            int baseDamage,
            float segmentCooldownSeconds,
            float speedMultiplier,
            float slowDurationSeconds,
            RuneElementFlags elements,
            float fireDps,
            float burnSeconds,
            float windDistance,
            float windCooldown,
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
            elementFlags = elements;
            fireDamagePerSecond = Mathf.Max(0f, fireDps);
            fireSeconds = Mathf.Max(0f, burnSeconds);
            windKnockbackDistance = Mathf.Max(0f, windDistance);
            windCooldownSeconds = Mathf.Max(0f, windCooldown);
            owner = runtimeOwner;
            triggerCount = 0;
            disabledUntil = float.NegativeInfinity;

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
            disabledUntil = float.NegativeInfinity;
            gameObject.SetActive(false);
        }

        public bool DisableFor(float seconds, float now)
        {
            if (seconds <= 0f)
            {
                return false;
            }

            disabledUntil = Mathf.Max(disabledUntil, now + seconds);
            return true;
        }

        public bool IsTemporarilyDisabled(float now)
        {
            return now < disabledUntil;
        }

        public bool TryApply(EnemyController enemy, float now)
        {
            if (IsTemporarilyDisabled(now) || enemy == null || !enemy.TryRecordRuneSegmentHit(SegmentId, now, cooldownSeconds))
            {
                return false;
            }

            var marked = enemy.Marks != null && enemy.Marks.AddMark(1);
            var slowed = enemy.ApplySlow(slowSpeedMultiplier, slowSeconds);
            enemy.PlayHitFeedback();
            owner?.PlayTemporaryHitAudio();

            var damaged = enemy.TakeOpenRuneDamage(damage);
            if ((elementFlags & RuneElementFlags.Fire) != 0)
            {
                enemy.ApplyBurn(fireDamagePerSecond, fireSeconds);
            }

            if ((elementFlags & RuneElementFlags.Wind) != 0)
            {
                enemy.TryApplyWindKnockback(windKnockbackDistance, now, windCooldownSeconds);
            }

            owner?.NotifyOpenRuneHit(enemy);
            triggerCount++;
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
