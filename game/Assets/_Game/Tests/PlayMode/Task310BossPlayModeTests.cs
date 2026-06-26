using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // TASK-310 PlayMode 测试，验证真实战斗场景 Boss 三阶段、吞线和召唤逻辑。
    public sealed class Task310BossPlayModeTests
    {
        [TearDown]
        public void ResetTimeScale()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator BattleSceneRunsBossPhasesDisableLineAndSummons()
        {
            var previousTimeScale = Time.timeScale;
            Time.timeScale = 8f;
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var flowController = UnityEngine.Object.FindAnyObjectByType<BattleFlowController>();
            if (flowController != null)
            {
                // 手动驱动 Boss 流程，避免完整战斗循环带来的等待和不稳定因素。
                UnityEngine.Object.Destroy(flowController);
                yield return null;
                Time.timeScale = 8f;
            }

            var bootstrap = UnityEngine.Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.WaveController, Is.Not.Null);
            bootstrap.WaveController.RestartRun();
            bootstrap.WaveController.SetPaused(true);
            yield return null;

            var bossController = UnityEngine.Object.FindAnyObjectByType<BossPhaseController>();
            var runtime = UnityEngine.Object.FindAnyObjectByType<OpenRuneRuntime>();
            var strokeInput = UnityEngine.Object.FindAnyObjectByType<StrokeInputController>();
            var healthBar = UnityEngine.Object.FindAnyObjectByType<BossHealthBar>(FindObjectsInactive.Include);

            Assert.That(bossController, Is.Not.Null);
            Assert.That(bossController.Boss, Is.Not.Null);
            Assert.That(runtime, Is.Not.Null);
            Assert.That(strokeInput, Is.Not.Null);
            Assert.That(healthBar, Is.Not.Null);

            var ringPath = FindPath("BossRingPath");
            Assert.That(ringPath, Is.Not.Null);
            Assert.That(ringPath.PointCount, Is.EqualTo(5));

            try
            {
                bossController.BeginEncounter();
                yield return null;

                Assert.That(bossController.EncounterStarted, Is.True);
                Assert.That(bossController.Boss.CurrentPhase, Is.EqualTo(BossPhase.PhaseOneCharge));
                Assert.That(bossController.Boss.gameObject.activeInHierarchy, Is.True);
                Assert.That(bossController.IsInPhasePreview, Is.True);
                Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.BossPhasePreview));
                Assert.That(healthBar.IsVisible, Is.True);
                Assert.That(strokeInput.BeginStrokeAtScreen(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)), Is.True);
                strokeInput.Redraw();

                yield return WaitFor(() => !bossController.IsInPhasePreview && bootstrap.StateMachine.Current == BattleState.BossCombat, 3f);
                Assert.That(bossController.Boss.Enemy.Mover.IsPaused, Is.False);

                bossController.Boss.Enemy.Damageable.TakeDamage(110);
                yield return WaitFor(() => bossController.Boss.CurrentPhase == BossPhase.PhaseTwoDevour, 1f);
                yield return WaitFor(() => !bossController.IsInPhasePreview && bootstrap.StateMachine.Current == BattleState.BossCombat, 3f);

                runtime.ApplyStroke(new RuneStroke(
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f) },
                    2f));
                // 先让 Boss 命中线段，再等待二阶段吞掉触发最多的线段。
                var segment = runtime.GetActiveSegment(0);
                Assert.That(segment.TryApply(bossController.Boss.Enemy, Time.time + 10f), Is.True);

                var disabledBefore = bossController.DisabledSegmentCount;
                yield return WaitFor(() => bossController.DisabledSegmentCount > disabledBefore, 3f);
                Assert.That(segment.IsTemporarilyDisabled(Time.time), Is.True);

                var summon = bossController.SummonPaperDemon();
                Assert.That(summon, Is.Not.Null);
                Assert.That(bossController.ActiveSummonCount, Is.EqualTo(1));

                bossController.Boss.Enemy.Damageable.TakeDamage(110);
                yield return WaitFor(() => bossController.Boss.CurrentPhase == BossPhase.PhaseThreeRing, 1f);
                yield return WaitFor(() => !bossController.IsInPhasePreview && bootstrap.StateMachine.Current == BattleState.BossCombat, 3f);
                Assert.That(bossController.Boss.Enemy.Mover.IsMoving, Is.True);
                Assert.That(healthBar.CurrentLabelText, Does.Contain("Close Seal"));
                Assert.That(bossController.IsSealPromptVisible, Is.True);

                bossController.Boss.Enemy.Damageable.TakeDamage(1000);
                yield return WaitFor(() => bossController.Boss.CurrentPhase == BossPhase.Defeated, 1f);
                Assert.That(bootstrap.StateMachine.Current, Is.EqualTo(BattleState.Victory));
            }
            finally
            {
                Time.timeScale = previousTimeScale;
            }
        }

        private static WaypointPath FindPath(string name)
        {
            // 场景路径可能处于非激活对象下，因此包含 inactive 查找。
            var paths = UnityEngine.Object.FindObjectsByType<WaypointPath>(FindObjectsInactive.Include);
            for (var i = 0; i < paths.Length; i++)
            {
                if (paths[i] != null && paths[i].name == name)
                {
                    return paths[i];
                }
            }

            return null;
        }

        private static IEnumerator WaitFor(Func<bool> condition, float timeoutSeconds)
        {
            // PlayMode 条件等待工具，超时后用断言暴露具体失败。
            var deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (!condition() && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.That(condition(), Is.True);
        }
    }
}
