using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-120 PlayMode 测试，验证配置波次能完整跑完并可干净重开。
    public sealed class Task120WaveControllerPlayModeTests
    {
        [TearDown]
        public void ResetTimeScale()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator ConfiguredWavesResolveOnceAndRestartCleanly()
        {
            // 提升时间缩放以缩短测试耗时，结束时在 finally 中恢复。
            var previousTimeScale = Time.timeScale;
            Time.timeScale = 8f;
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var flowController = Object.FindAnyObjectByType<BattleFlowController>();
            if (flowController != null)
            {
                // 该测试只关注波次控制器，移除总流程避免 Boss 阶段干扰断言。
                Object.Destroy(flowController);
                yield return null;
                Time.timeScale = 8f;
            }

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.WaveController, Is.Not.Null);
            Assert.That(bootstrap.BattleHud, Is.Not.Null);

            try
            {
                yield return WaitForRunComplete(bootstrap.WaveController, 80f);
                AssertCompletedConfiguredRun(bootstrap);

                var runId = bootstrap.WaveController.RunId;
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
                yield return null;

                Assert.That(bootstrap.WaveController.RunId, Is.EqualTo(runId + 1));
                Assert.That(bootstrap.WaveController.ActiveEnemyCount, Is.EqualTo(0));
                Assert.That(bootstrap.WaveController.SpawnedEnemyCount, Is.EqualTo(0));

                bootstrap.WaveController.SetPaused(false);
                yield return WaitForRunComplete(bootstrap.WaveController, 80f);
                AssertCompletedConfiguredRun(bootstrap);

                var waveLabel = FindHudText("HudWave");
                var shrineLabel = FindHudText("HudShrineHp");
                var enemyLabel = FindHudText("HudEnemyCount");
                var cinnabarLabel = FindHudText("HudCinnabar");
                var forceLabel = FindHudText("HudForce");
                Assert.That(waveLabel.text, Does.Contain("Wave 6/6"));
                Assert.That(shrineLabel.text, Does.Contain("Shrine"));
                Assert.That(enemyLabel.text, Does.Contain("Enemies 0"));
                Assert.That(cinnabarLabel.text, Does.Contain("Cinnabar"));
                Assert.That(forceLabel.text, Does.Contain("Force"));
            }
            finally
            {
                Time.timeScale = previousTimeScale;
            }
        }

        private static IEnumerator WaitForRunComplete(WaveController controller, float timeoutSeconds)
        {
            // 等待期间自动选择祝福，保证波次流程能够继续向后推进。
            var timeout = timeoutSeconds / Mathf.Max(1f, Time.timeScale);
            var deadline = Time.realtimeSinceStartup + timeout;
            while (!controller.IsRunComplete && Time.realtimeSinceStartup < deadline)
            {
                if (controller.BlessingChoicePending)
                {
                    controller.SelectBlessing(BlessingType.CinnabarFierce);
                }

                yield return null;
            }

            Assert.That(controller.IsRunComplete, Is.True);
        }

        private static TMP_Text FindHudText(string name)
        {
            var gameObject = GameObject.Find(name);
            Assert.That(gameObject, Is.Not.Null);
            Assert.That(gameObject.TryGetComponent(out TMP_Text text), Is.True);
            return text;
        }

        private static void AssertCompletedConfiguredRun(BattleBootstrap bootstrap)
        {
            // 完整波次跑完后，刷怪、回收和状态开关都应回到稳定状态。
            var controller = bootstrap.WaveController;
            Assert.That(controller.TotalWaves, Is.EqualTo(6));
            Assert.That(controller.WaveStartedCount, Is.EqualTo(controller.TotalWaves));
            Assert.That(controller.WaveResolvedCount, Is.EqualTo(controller.TotalWaves));
            Assert.That(controller.SpawnedEnemyCount, Is.EqualTo(controller.ConfiguredEnemyCount));
            Assert.That(controller.ReturnedEnemyCount, Is.EqualTo(controller.ConfiguredEnemyCount));
            Assert.That(controller.ActiveEnemyCount, Is.EqualTo(0));
            Assert.That(controller.DrawingEnabled, Is.False);
            Assert.That(controller.SpawningEnabled, Is.False);
            Assert.That(
                bootstrap.StateMachine.Current == BattleState.WaveResolved
                || bootstrap.StateMachine.Current == BattleState.BossPhasePreview
                || bootstrap.StateMachine.Current == BattleState.BossCombat,
                Is.True);
        }
    }
}
