using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    public sealed class Task120WaveControllerPlayModeTests
    {
        [UnityTest]
        public IEnumerator TemporaryWavesResolveOnceAndRestartCleanly()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.WaveController, Is.Not.Null);
            Assert.That(bootstrap.BattleHud, Is.Not.Null);

            yield return WaitForRunComplete(bootstrap.WaveController, 8f);
            AssertCompletedTwoWaveRun(bootstrap);

            var runId = bootstrap.WaveController.RunId;
            bootstrap.WaveController.RestartRun();
            bootstrap.WaveController.SetPaused(true);
            yield return null;
            yield return null;

            Assert.That(bootstrap.WaveController.RunId, Is.EqualTo(runId + 1));
            Assert.That(bootstrap.WaveController.ActiveEnemyCount, Is.EqualTo(0));
            Assert.That(bootstrap.WaveController.SpawnedEnemyCount, Is.EqualTo(0));

            bootstrap.WaveController.SetPaused(false);
            yield return WaitForRunComplete(bootstrap.WaveController, 8f);
            AssertCompletedTwoWaveRun(bootstrap);

            var waveLabel = FindHudText("HudWave");
            var shrineLabel = FindHudText("HudShrineHp");
            var enemyLabel = FindHudText("HudEnemyCount");
            var cinnabarLabel = FindHudText("HudCinnabar");
            var forceLabel = FindHudText("HudForce");
            Assert.That(waveLabel.text, Does.Contain("Wave 2/2"));
            Assert.That(shrineLabel.text, Does.Contain("Shrine"));
            Assert.That(enemyLabel.text, Does.Contain("Enemies 0"));
            Assert.That(cinnabarLabel.text, Does.Contain("Cinnabar"));
            Assert.That(forceLabel.text, Does.Contain("Force"));
        }

        private static IEnumerator WaitForRunComplete(WaveController controller, float timeoutSeconds)
        {
            var deadline = Time.time + timeoutSeconds;
            while (!controller.IsRunComplete && Time.time < deadline)
            {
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

        private static void AssertCompletedTwoWaveRun(BattleBootstrap bootstrap)
        {
            var controller = bootstrap.WaveController;
            Assert.That(controller.WaveStartedCount, Is.EqualTo(2));
            Assert.That(controller.WaveResolvedCount, Is.EqualTo(2));
            Assert.That(controller.SpawnedEnemyCount, Is.EqualTo(7));
            Assert.That(controller.ReturnedEnemyCount, Is.EqualTo(7));
            Assert.That(controller.ActiveEnemyCount, Is.EqualTo(0));
            Assert.That(controller.DrawingEnabled, Is.False);
            Assert.That(controller.SpawningEnabled, Is.False);
            Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.WaveResolved));
        }
    }
}
