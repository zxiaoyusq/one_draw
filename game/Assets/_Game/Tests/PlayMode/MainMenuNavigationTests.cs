using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    public sealed class MainMenuNavigationTests
    {
        [UnityTest]
        public IEnumerator StartButtonLoadsBattleScene()
        {
            SceneManager.LoadScene(MvpSceneNames.MainMenu);
            yield return null;

            var startButtonObject = UnityEngine.GameObject.Find("StartButton");
            Assert.That(startButtonObject, Is.Not.Null);
            Assert.That(startButtonObject.TryGetComponent(out Button startButton), Is.True);

            startButton.onClick.Invoke();
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MvpSceneNames.Battle));
        }
    }
}
