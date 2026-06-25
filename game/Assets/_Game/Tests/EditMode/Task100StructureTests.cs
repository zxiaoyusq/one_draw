using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace OneStrokeDemon.Tests
{
    public sealed class Task100StructureTests
    {
        [Test]
        public void MvpScenesExist()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(MvpSceneNames.BootPath), Is.Not.Null);
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(MvpSceneNames.MainMenuPath), Is.Not.Null);
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(MvpSceneNames.BattlePath), Is.Not.Null);
        }

        [Test]
        public void BuildSettingsStartWithMvpScenes()
        {
            var scenes = EditorBuildSettings.scenes;
            Assert.That(scenes.Length, Is.GreaterThanOrEqualTo(3));
            Assert.That(scenes[0].path, Is.EqualTo(MvpSceneNames.BootPath));
            Assert.That(scenes[1].path, Is.EqualTo(MvpSceneNames.MainMenuPath));
            Assert.That(scenes[2].path, Is.EqualTo(MvpSceneNames.BattlePath));
            Assert.That(scenes[0].enabled, Is.True);
            Assert.That(scenes[1].enabled, Is.True);
            Assert.That(scenes[2].enabled, Is.True);
        }

        [Test]
        public void BattleStateMachineAdvancesBetweenDistinctStates()
        {
            var stateMachine = new BattleStateMachine();
            Assert.That(stateMachine.Current, Is.EqualTo(BattleState.Boot));

            Assert.That(stateMachine.TryEnter(BattleState.WavePreview), Is.True);
            Assert.That(stateMachine.Current, Is.EqualTo(BattleState.WavePreview));

            Assert.That(stateMachine.TryEnter(BattleState.WavePreview), Is.False);
        }

        [Test]
        public void RuntimeAssemblyDefinitionExists()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Game/Scripts/OneStrokeDemon.Runtime.asmdef"), Is.Not.Null);
        }
    }
}
