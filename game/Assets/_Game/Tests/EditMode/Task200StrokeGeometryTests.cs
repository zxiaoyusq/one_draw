using NUnit.Framework;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    // TASK-200 笔迹几何测试，覆盖采样长度限制和简化结果边界。
    public sealed class Task200StrokeGeometryTests
    {
        [Test]
        public void SamplerClipsSegmentAtMaxLength()
        {
            // 单段超过最大长度时，采样器应把末点截断到长度上限。
            var sampler = new StrokeSampler(0.1f, 2f);
            sampler.Begin(Vector3.zero);

            Assert.That(sampler.TryAppend(new Vector3(3f, 0f, 0f)), Is.True);
            var stroke = sampler.End(0.01f, 64);

            Assert.That(sampler.ReachedMaxLength, Is.True);
            Assert.That(stroke.Length, Is.EqualTo(2f).Within(0.001f));
            Assert.That(stroke.RawPoints[1].x, Is.EqualTo(2f).Within(0.001f));
        }

        [Test]
        public void SamplerIgnoresTinyMovement()
        {
            var sampler = new StrokeSampler(0.5f, 10f);
            sampler.Begin(Vector3.zero);

            Assert.That(sampler.TryAppend(new Vector3(0.2f, 0f, 0f)), Is.False);
            Assert.That(sampler.PointCount, Is.EqualTo(1));
            Assert.That(sampler.Length, Is.EqualTo(0f));
        }

        [Test]
        public void SimplifierReducesStraightLineToEndpoints()
        {
            var points = new Vector3[12];
            for (var i = 0; i < points.Length; i++)
            {
                points[i] = new Vector3(i * 0.2f, 0f, 0f);
            }

            var simplified = StrokeSimplifier.Simplify(points, 0.01f, 64);
            Assert.That(simplified.Length, Is.EqualTo(2));
            Assert.That(simplified[0], Is.EqualTo(points[0]));
            Assert.That(simplified[1], Is.EqualTo(points[points.Length - 1]));
        }

        [Test]
        public void SimplifierCapsPointCount()
        {
            // 高密度曲线简化后仍超过上限时，应被重采样到最大点数以内。
            var points = new Vector3[80];
            for (var i = 0; i < points.Length; i++)
            {
                points[i] = new Vector3(i * 0.1f, Mathf.Sin(i * 0.35f), 0f);
            }

            var simplified = StrokeSimplifier.Simplify(points, 0f, 16);
            Assert.That(simplified.Length, Is.LessThanOrEqualTo(16));
            Assert.That(simplified[0], Is.EqualTo(points[0]));
            Assert.That(simplified[simplified.Length - 1], Is.EqualTo(points[points.Length - 1]));
        }
    }
}
