using NUnit.Framework;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-220 封阵几何测试，覆盖闭合、多边形面积、自交和禁锢优先级。
    public sealed class Task220SealGeometryTests
    {
        [Test]
        public void ConvexClosedPolygonIsValidSeal()
        {
            var result = StrokeValidator.ValidateSeal(new[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(2f, 0f, 0f),
                new Vector3(2.5f, 1f, 0f),
                new Vector3(1f, 2f, 0f),
                new Vector3(0f, 1f, 0f),
                new Vector3(0.1f, 0.1f, 0f)
            });

            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Reason, Is.EqualTo(SealValidationReason.None));
            Assert.That(result.PolygonPoints.Length, Is.EqualTo(5));
            Assert.That(result.Area, Is.GreaterThan(1f));
        }

        [Test]
        public void ConcaveClosedPolygonIsValidSeal()
        {
            // 凹多边形允许成为封阵，但点在多边形内判定仍需区分凹陷区域。
            var result = StrokeValidator.ValidateSeal(new[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(3f, 0f, 0f),
                new Vector3(3f, 2f, 0f),
                new Vector3(1.5f, 1f, 0f),
                new Vector3(0f, 2f, 0f),
                new Vector3(0.05f, 0.05f, 0f)
            });

            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Area, Is.GreaterThan(1f));
            Assert.That(StrokeValidator.ContainsPoint(result.PolygonPoints, new Vector3(1.5f, 0.5f, 0f)), Is.True);
            Assert.That(StrokeValidator.ContainsPoint(result.PolygonPoints, new Vector3(1.5f, 1.8f, 0f)), Is.False);
        }

        [Test]
        public void OpenStrokeIsNotASeal()
        {
            var result = StrokeValidator.ValidateSeal(new[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(2f, 0f, 0f),
                new Vector3(2f, 2f, 0f),
                new Vector3(0f, 2f, 0f),
                new Vector3(1f, 3f, 0f)
            });

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Reason, Is.EqualTo(SealValidationReason.NotClosed));
        }

        [Test]
        public void TooSmallClosedPolygonIsRejected()
        {
            var result = StrokeValidator.ValidateSeal(new[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(0.5f, 0f, 0f),
                new Vector3(0.6f, 0.2f, 0f),
                new Vector3(0.2f, 0.5f, 0f),
                new Vector3(0f, 0.2f, 0f),
                new Vector3(0.05f, 0.05f, 0f)
            });

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Reason, Is.EqualTo(SealValidationReason.AreaTooSmall));
        }

        [Test]
        public void SelfIntersectingClosedPolygonIsRejected()
        {
            var result = StrokeValidator.ValidateSeal(new[]
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(3f, 3f, 0f),
                new Vector3(0f, 3f, 0f),
                new Vector3(3f, 0f, 0f),
                new Vector3(3f, -1f, 0f),
                new Vector3(0.1f, 0.1f, 0f)
            });

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Reason, Is.EqualTo(SealValidationReason.SelfIntersecting));
        }

        [Test]
        public void EnemyMoverImmobilizeOverridesSlow()
        {
            // 禁锢期间速度倍率为零，结束后恢复之前的减速状态。
            var pathObject = new GameObject("Path");
            var enemyObject = new GameObject("Enemy");
            try
            {
                var path = pathObject.AddComponent<WaypointPath>();
                path.SetLocalPoints(new[]
                {
                    Vector3.zero,
                    new Vector3(10f, 0f, 0f)
                });

                var mover = enemyObject.AddComponent<EnemyMover>();
                mover.Begin(path, 10f);
                mover.ApplySlow(0.75f, 1f);
                mover.ApplyImmobilize(0.5f);

                mover.Tick(0.25f);
                Assert.That(mover.DistanceTravelled, Is.EqualTo(0f).Within(0.001f));
                Assert.That(mover.IsImmobilized, Is.True);
                Assert.That(mover.CurrentSpeedMultiplier, Is.EqualTo(0f));

                mover.Tick(0.3f);
                Assert.That(mover.IsImmobilized, Is.False);
                Assert.That(mover.CurrentSpeedMultiplier, Is.EqualTo(0.75f).Within(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(enemyObject);
                Object.DestroyImmediate(pathObject);
            }
        }
    }
}
