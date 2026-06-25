using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace OneStrokeDemon.Tests
{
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

            try
            {
                var deadline = Time.realtimeSinceStartup + 80f / Mathf.Max(1f, Time.timeScale);
                while (!bootstrap.WaveController.BlessingChoicePending && Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                }

                Assert.That(bootstrap.WaveController.BlessingChoicePending, Is.True, "WaveController did not enter pending blessing choice.");
                Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.BlessingChoice));
                Assert.That(bootstrap.BlessingPanel.IsVisible, Is.True, "Blessing panel was not visible while choice was pending.");

                var buttonObject = GameObject.Find("BlessingOption1");
                Assert.That(buttonObject, Is.Not.Null);
                Assert.That(buttonObject.TryGetComponent(out Button button), Is.True, "BlessingOption1 did not have a Button component.");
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
    }
}
