using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace OneStrokeDemon.Tests
{
    // TASK-300 PlayMode 测试，验证第三波后弹出祝福并能继续进入后续波次。
    public sealed class Task300BlessingWavePlayModeTests
    {
        [TearDown]
        public void ResetTimeScale()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator BattleSceneOffersBlessingAfterThirdWaveAndContinues()
        {
            var previousTimeScale = Time.timeScale;
            Time.timeScale = 8f;
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var flowController = Object.FindAnyObjectByType<BattleFlowController>();
            if (flowController != null)
            {
                // 本测试只验证波次和祝福，不让总流程提前进入 Boss 或结算。
                Object.Destroy(flowController);
                yield return null;
                Time.timeScale = 8f;
            }

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.WaveController, Is.Not.Null);
            Assert.That(bootstrap.BlessingRuntime, Is.Not.Null);
            Assert.That(bootstrap.BlessingPanel, Is.Not.Null);
            Assert.That(bootstrap.WaveController.TotalWaves, Is.EqualTo(6));
            Assert.That(bootstrap.WaveController.ConfiguredEnemyCount, Is.EqualTo(96));
            var strokeInput = Object.FindAnyObjectByType<StrokeInputController>();
            Assert.That(strokeInput, Is.Not.Null);

            try
            {
                var deadline = Time.realtimeSinceStartup + 80f / Mathf.Max(1f, Time.timeScale);
                var confirmedWaveNumber = 0;
                while (!bootstrap.WaveController.BlessingChoicePending && Time.realtimeSinceStartup < deadline)
                {
                    // 普通波现在必须等待玩家确认；测试用有效笔迹推进到祝福选择。
                    if (bootstrap.WaveController.DrawingEnabled && bootstrap.WaveController.CurrentWaveNumber > confirmedWaveNumber)
                    {
                        ConfirmSimpleStroke(strokeInput);
                        confirmedWaveNumber = bootstrap.WaveController.CurrentWaveNumber;
                    }

                    yield return null;
                }

                Assert.That(bootstrap.WaveController.BlessingChoicePending, Is.True, "WaveController did not enter pending blessing choice.");
                Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.BlessingChoice));
                Assert.That(bootstrap.BlessingPanel.IsVisible, Is.True, "Blessing panel was not visible while choice was pending.");

                var buttonObject = GameObject.Find("BlessingOption1");
                Assert.That(buttonObject, Is.Not.Null);
                Assert.That(buttonObject.TryGetComponent(out Button button), Is.True, "BlessingOption1 did not have a Button component.");
                // 通过真实按钮点击选择祝福，验证 UI 与运行时接线。
                button.onClick.Invoke();
                yield return null;

                Assert.That(bootstrap.BlessingRuntime.SelectedType, Is.EqualTo(BlessingType.CinnabarFierce));
                Assert.That(bootstrap.BlessingPanel.IsVisible, Is.False);

                deadline = Time.realtimeSinceStartup + 20f / Mathf.Max(1f, Time.timeScale);
                while (bootstrap.WaveController.CurrentWaveNumber < 4 && Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                }

                Assert.That(bootstrap.WaveController.CurrentWaveNumber, Is.GreaterThanOrEqualTo(4));
            }
            finally
            {
                Time.timeScale = previousTimeScale;
            }
        }

        private static void ConfirmSimpleStroke(StrokeInputController strokeInput)
        {
            // 测试笔迹放在远离路径的位置，只满足确认门槛，不主动影响波次平衡。
            Assert.That(strokeInput.BeginStrokeAtScreen(WorldToScreen(new Vector3(0f, 4f, 0f))), Is.True);
            Assert.That(strokeInput.AppendStrokeAtScreen(WorldToScreen(new Vector3(0.8f, 4f, 0f))), Is.True);
            strokeInput.EndStroke();
            Assert.That(strokeInput.Confirm(), Is.Not.Null);
        }

        private static Vector2 WorldToScreen(Vector3 worldPosition)
        {
            return Camera.main.WorldToScreenPoint(worldPosition);
        }
    }
}
