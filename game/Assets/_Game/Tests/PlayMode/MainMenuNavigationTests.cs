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

            var startButton = UnityEngine.Object.FindAnyObjectByType<Button>();
            Assert.That(startButton, Is.Not.Null);

            startButton.onClick.Invoke();
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MvpSceneNames.Battle));
        }
    }
}
