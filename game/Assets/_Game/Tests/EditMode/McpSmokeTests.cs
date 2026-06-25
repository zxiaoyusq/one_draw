using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace OneStrokeDemon.Tests
{
    public sealed class McpSmokeTests
    {
        [Test]
        public void ProjectUsesExpectedUnityVersion()
        {
            Assert.That(Application.unityVersion, Is.EqualTo("6000.5.1f1"));
        }

        [Test]
        public void DefaultPipelineUsesRenderer2D()
        {
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(pipeline, Is.Not.Null);
            Assert.That(pipeline.rendererDataList.Length, Is.GreaterThan(0));
            Assert.That(pipeline.rendererDataList[0], Is.TypeOf<Renderer2DData>());
        }
    }
}
