using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace OneStrokeDemon.Tests
{
    // TASK-200 PlayMode 测试，覆盖真实场景中的绘符输入、按钮接线和重绘清理。
    public sealed class Task200StrokeInputPlayModeTests
    {
        [UnityTest]
        public IEnumerator StrokeInputHandlesDrawingLimitsUiAndRedraw()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
            }

            var controller = Object.FindAnyObjectByType<StrokeInputController>();
            Assert.That(controller, Is.Not.Null);

            AssertSlowDrawCanConfirm(controller);
            AssertFastDrawClipsAtLimit(controller);
            AssertUiAndScreenBoundsBlockDrawing(controller);
            AssertRedrawHasNoResidualPreview(controller);
            AssertButtonsAreConnected();
        }

        private static void AssertSlowDrawCanConfirm(StrokeInputController controller)
        {
            // 慢速绘制应形成可确认笔迹，并保留简化后的预览点。
            controller.Redraw();
            Assert.That(controller.BeginStrokeAtScreen(WorldToScreen(new Vector3(-2f, -1f, 0f))), Is.True);
            for (var i = 1; i <= 20; i++)
            {
                var x = -2f + 4f * (i / 20f);
                controller.AppendStrokeAtScreen(WorldToScreen(new Vector3(x, -1f, 0f)));
            }

            controller.EndStroke();
            var confirmed = controller.Confirm();

            Assert.That(confirmed, Is.Not.Null);
            Assert.That(controller.IsConfirmed, Is.True);
            Assert.That(confirmed.Length, Is.EqualTo(4f).Within(0.2f));
            Assert.That(confirmed.Points.Length, Is.LessThanOrEqualTo(64));
            Assert.That(controller.PreviewPositionCount, Is.EqualTo(confirmed.Points.Length));
        }

        private static void AssertFastDrawClipsAtLimit(StrokeInputController controller)
        {
            // 快速跨屏绘制会触发最大长度截断。
            controller.Redraw();
            var start = new Vector2(Screen.width * 0.05f, Screen.height * 0.09f);
            var points = new[]
            {
                new Vector2(Screen.width * 0.95f, Screen.height * 0.91f),
                new Vector2(Screen.width * 0.05f, Screen.height * 0.91f),
                new Vector2(Screen.width * 0.95f, Screen.height * 0.09f),
                new Vector2(Screen.width * 0.05f, Screen.height * 0.09f)
            };

            Assert.That(controller.BeginStrokeAtScreen(start), Is.True);
            for (var i = 0; i < points.Length && !controller.ReachedMaxLength; i++)
            {
                controller.AppendStrokeAtScreen(points[i]);
            }

            controller.EndStroke();
            var confirmed = controller.Confirm();

            Assert.That(confirmed, Is.Not.Null);
            Assert.That(controller.ReachedMaxLength, Is.True);
            Assert.That(confirmed.Length, Is.LessThanOrEqualTo(controller.MaxLength + 0.01f));
        }

        private static void AssertUiAndScreenBoundsBlockDrawing(StrokeInputController controller)
        {
            // UI 遮挡和屏幕外点都不能追加到当前笔迹。
            controller.Redraw();
            var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            Assert.That(controller.BeginStrokeAtScreen(center, true), Is.False);
            Assert.That(controller.CurrentPointCount, Is.EqualTo(0));

            Assert.That(controller.BeginStrokeAtScreen(center), Is.True);
            var before = controller.CurrentPointCount;
            Assert.That(controller.AppendStrokeAtScreen(new Vector2(-100f, -100f)), Is.False);
            Assert.That(controller.CurrentPointCount, Is.EqualTo(before));
        }

        private static void AssertRedrawHasNoResidualPreview(StrokeInputController controller)
        {
            for (var i = 0; i < 30; i++)
            {
                controller.Redraw();
                Assert.That(controller.BeginStrokeAtScreen(WorldToScreen(new Vector3(-1f, 0f, 0f))), Is.True);
                Assert.That(controller.AppendStrokeAtScreen(WorldToScreen(new Vector3(1f, 0f, 0f))), Is.True);
                controller.EndStroke();
                Assert.That(controller.Confirm(), Is.Not.Null);
                controller.Redraw();
                Assert.That(controller.CurrentPointCount, Is.EqualTo(0));
                Assert.That(controller.PreviewPositionCount, Is.EqualTo(0));
                Assert.That(controller.ConfirmedStroke, Is.Null);
            }
        }

        private static void AssertButtonsAreConnected()
        {
            // 场景按钮必须有持久化事件，确保玩家可重绘和确认。
            var redraw = GameObject.Find("StrokeRedrawButton");
            var confirm = GameObject.Find("StrokeConfirmButton");
            Assert.That(redraw, Is.Not.Null);
            Assert.That(confirm, Is.Not.Null);
            Assert.That(redraw.TryGetComponent(out Button redrawButton), Is.True);
            Assert.That(confirm.TryGetComponent(out Button confirmButton), Is.True);
            Assert.That(redrawButton.onClick.GetPersistentEventCount(), Is.GreaterThan(0));
            Assert.That(confirmButton.onClick.GetPersistentEventCount(), Is.GreaterThan(0));
        }

        private static Vector2 WorldToScreen(Vector3 worldPosition)
        {
            return Camera.main.WorldToScreenPoint(worldPosition);
        }
    }
}
