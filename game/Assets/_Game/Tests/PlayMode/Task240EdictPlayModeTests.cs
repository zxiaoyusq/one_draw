using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace OneStrokeDemon.Tests
{
    // TASK-240 PlayMode 测试，验证真实场景中的符势、敕令按钮和神龛自动攻击。
    public sealed class Task240EdictPlayModeTests
    {
        [UnityTest]
        public IEnumerator BattleSceneSupportsRuneForceEdictAndShrineAutoAttack()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MvpSceneNames.Battle);
            yield return null;
            yield return null;

            var bootstrap = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(bootstrap, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonPrefab, Is.Not.Null);
            Assert.That(bootstrap.PaperDemonConfig, Is.Not.Null);

            if (bootstrap.WaveController != null)
            {
                bootstrap.WaveController.RestartRun();
                bootstrap.WaveController.SetPaused(true);
                yield return null;
            }

            bootstrap.BlessingRuntime?.ResetSelection();

            var runtime = Object.FindAnyObjectByType<OpenRuneRuntime>();
            var force = Object.FindAnyObjectByType<RuneForceController>();
            var edict = Object.FindAnyObjectByType<EdictController>();
            var autoAttack = Object.FindAnyObjectByType<ShrineAutoAttack>();
            var button = GameObject.Find("EdictButton")?.GetComponent<Button>();
            Assert.That(runtime, Is.Not.Null);
            Assert.That(force, Is.Not.Null);
            Assert.That(edict, Is.Not.Null);
            Assert.That(autoAttack, Is.Not.Null);
            Assert.That(button, Is.Not.Null);

            autoAttack.enabled = false;
            runtime.ClearSegments();
            force.ResetForce();

            // 使用静止敌人测试敕令伤害，避免路径移动影响范围判定。
            var pathObject = new GameObject("Task240Path");
            var poolRoot = new GameObject("Task240PoolRoot");
            var path = pathObject.AddComponent<WaypointPath>();
            path.SetLocalPoints(new[]
            {
                new Vector3(-5f, 0.2f, 0f),
                new Vector3(5f, 0.2f, 0f)
            });

            var pool = new ObjectPool<EnemyController>(bootstrap.PaperDemonPrefab, poolRoot.transform);
            var enemy = pool.Get();
            enemy.Spawn(bootstrap.PaperDemonConfig, path, bootstrap.Shrine, pool);
            enemy.Mover.Stop();
            enemy.transform.position = new Vector3(0f, 0.2f, 0f);
            enemy.Damageable.ResetHealth(100);
            enemy.Marks.AddMark(2);

            runtime.ApplyStroke(new RuneStroke(
                new[] { new Vector3(-1f, 0.2f, 0f), new Vector3(1f, 0.2f, 0f) },
                new[] { new Vector3(-1f, 0.2f, 0f), new Vector3(1f, 0.2f, 0f) },
                2f));

            Assert.That(button.interactable, Is.False);
            force.Gain(100);
            yield return null;
            // 符势满值后，敕令按钮应从不可交互变为可点击。
            Assert.That(button.interactable, Is.True);

            enemy.Damageable.ResetHealth(100);
            enemy.Marks.ClearMarks();
            enemy.Marks.AddMark(2);

            Assert.That(edict.TryCast(new[] { enemy }), Is.True);
            Assert.That(force.CurrentForce, Is.EqualTo(0));
            Assert.That(enemy.Damageable.CurrentHealth, Is.EqualTo(69));
            Assert.That(enemy.Marks.MarkCount, Is.EqualTo(0));
            Assert.That(edict.LastAffectedEnemyCount, Is.EqualTo(1));

            force.Gain(100);
            enemy.Marks.AddMark(1);
            Assert.That(edict.TryCast(new[] { enemy }), Is.True);
            Assert.That(force.CurrentForce, Is.EqualTo(0));
            Assert.That(enemy.Damageable.CurrentHealth, Is.EqualTo(46));
            Assert.That(edict.CastCount, Is.GreaterThanOrEqualTo(2));

            enemy.Marks.AddMark(1);
            Assert.That(autoAttack.TryAttackOnce(new[] { enemy }), Is.True);
            Assert.That(autoAttack.LastTarget, Is.EqualTo(enemy));
            Assert.That(enemy.Damageable.CurrentHealth, Is.EqualTo(41));

            Object.Destroy(pathObject);
            Object.Destroy(poolRoot);
            runtime.ClearSegments();
        }
    }
}
