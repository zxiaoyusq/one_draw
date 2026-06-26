using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace OneStrokeDemon.Tests
{
    // MCP 冒烟测试，确认 Unity 版本和渲染管线符合项目文档约束。
    public sealed class McpSmokeTests
    {
        [Test]
        public void ProjectUsesExpectedUnityVersion()
        {
            // 版本固定为 6000.5.1f1，避免编辑器升级带来序列化或包差异。
            Assert.That(Application.unityVersion, Is.EqualTo("6000.5.1f1"));
        }

        [Test]
        public void DefaultPipelineUsesRenderer2D()
        {
            // 默认管线必须是 URP 且首个 Renderer 为 2D Renderer。
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(pipeline, Is.Not.Null);
            Assert.That(pipeline.rendererDataList.Length, Is.GreaterThan(0));
            Assert.That(pipeline.rendererDataList[0], Is.TypeOf<Renderer2DData>());
        }
    }
}
