using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace OneStrokeDemon.Tests
{
    // TASK-400 完整循环 PlayMode 测试，覆盖菜单、暂停、静音、胜负结算和多次重开。
    public sealed class Task400LoopPlayModeTests
    {
        [TearDown]
        public void ResetGlobalState()
        {
            Time.timeScale = 1f;
            AudioListener.volume = 1f;
        }

        [UnityTest]
        public IEnumerator MainMenuStartAndMuteAreConnected()
        {
            // 主菜单静音和开始按钮通过真实 UI 点击验证接线。
            SceneManager.LoadScene(MvpSceneNames.MainMenu);
            yield return null;

            var startButton = GameObject.Find("StartButton")?.GetComponent<Button>();
            var muteButton = GameObject.Find("MuteButton")?.GetComponent<Button>();
            Assert.That(startButton, Is.Not.Null);
            Assert.That(muteButton, Is.Not.Null);

            muteButton.onClick.Invoke();
            Assert.That(AudioListener.volume, Is.EqualTo(0f));
            muteButton.onClick.Invoke();
            Assert.That(AudioListener.volume, Is.EqualTo(1f));

            startButton.onClick.Invoke();
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MvpSceneNames.Battle));
        }

        [UnityTest]
        public IEnumerator BattleSceneShowsTutorialSupportsPauseMuteVictoryAndRestart()
        {
            // 战斗场景验证教程、暂停、静音、胜利结算和结果面板重开。
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var flow = Object.FindAnyObjectByType<BattleFlowController>();
            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            var resultPanel = Object.FindAnyObjectByType<ResultPanel>(FindObjectsInactive.Include);
            var coach = Object.FindAnyObjectByType<TutorialCoach>(FindObjectsInactive.Include);
            Assert.That(flow, Is.Not.Null);
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(resultPanel, Is.Not.Null);
            Assert.That(coach, Is.Not.Null);

            Assert.That(coach.IsVisible, Is.True);
            Assert.That(coach.CurrentTip, Is.Not.Empty);

            var pauseButton = GameObject.Find("PauseButton")?.GetComponent<Button>();
            var muteButton = GameObject.Find("BattleMuteButton")?.GetComponent<Button>();
            var quickRestartButton = GameObject.Find("QuickRestartButton")?.GetComponent<Button>();
            Assert.That(pauseButton, Is.Not.Null);
            Assert.That(muteButton, Is.Not.Null);
            Assert.That(quickRestartButton, Is.Not.Null);

            pauseButton.onClick.Invoke();
            Assert.That(flow.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            pauseButton.onClick.Invoke();
            Assert.That(flow.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.GreaterThan(0f));

            muteButton.onClick.Invoke();
            Assert.That(flow.IsMuted, Is.True);
            Assert.That(AudioListener.volume, Is.EqualTo(0f));
            muteButton.onClick.Invoke();
            Assert.That(flow.IsMuted, Is.False);
            Assert.That(AudioListener.volume, Is.EqualTo(1f));

            bootstrap.WaveController.RestartRun();
            bootstrap.WaveController.SetPaused(true);
            yield return null;

            // 直接启动并击杀 Boss，用最短路径触发胜利结算。
            var bossController = Object.FindAnyObjectByType<BossPhaseController>();
            Assert.That(bossController, Is.Not.Null);
            bossController.BeginEncounter();
            yield return null;
            bossController.Boss.Enemy.Damageable.TakeDamage(1000);
            yield return null;

            Assert.That(flow.IsResolved, Is.True);
            Assert.That(resultPanel.IsVisible, Is.True);
            Assert.That(resultPanel.LastWasVictory, Is.True);
            Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.Result));
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            var resultRestart = GameObject.Find("ResultRestartButton")?.GetComponent<Button>();
            Assert.That(resultRestart, Is.Not.Null);
            resultRestart.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.That(flow.IsResolved, Is.False);
            Assert.That(resultPanel.IsVisible, Is.False);
            Assert.That(coach.IsVisible, Is.True);
            Assert.That(coach.CurrentTip, Is.Not.Empty);
            Assert.That(bootstrap.WaveController.ActiveEnemyCount, Is.EqualTo(0));
            Assert.That(flow.RestartCount, Is.GreaterThanOrEqualTo(1));

            quickRestartButton.onClick.Invoke();
            yield return null;
            Assert.That(flow.RestartCount, Is.GreaterThanOrEqualTo(2));
        }

        [UnityTest]
        public IEnumerator BattleSceneDefeatResultAndThreeRestartsDoNotLeakState()
        {
            // 连续三次失败和重开，验证结算状态、神龛血量和敌人列表不会泄漏。
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var flow = Object.FindAnyObjectByType<BattleFlowController>();
            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            var resultPanel = Object.FindAnyObjectByType<ResultPanel>(FindObjectsInactive.Include);
            Assert.That(flow, Is.Not.Null);
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(resultPanel, Is.Not.Null);

            for (var i = 0; i < 3; i++)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;

                bootstrap.Shrine.TakeDamage(bootstrap.Shrine.MaxHealth);
                yield return null;

                Assert.That(flow.IsResolved, Is.True);
                Assert.That(resultPanel.IsVisible, Is.True);
                Assert.That(resultPanel.LastWasVictory, Is.False);
                Assert.That(resultPanel.LastReason, Is.Not.Empty);
                Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.Result));

                flow.RestartRun();
                yield return null;
                yield return null;

                Assert.That(flow.IsResolved, Is.False);
                Assert.That(resultPanel.IsVisible, Is.False);
                Assert.That(bootstrap.Shrine.CurrentHealth, Is.EqualTo(bootstrap.Shrine.MaxHealth));
                Assert.That(bootstrap.WaveController.ActiveEnemyCount, Is.EqualTo(0));
            }

            Assert.That(flow.RestartCount, Is.GreaterThanOrEqualTo(3));
        }
    }
}
