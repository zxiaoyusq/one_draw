using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.TestTools;

namespace OneStrokeDemon.Tests
{
    // 主菜单导航 PlayMode 测试，确认开始按钮能进入战斗场景。
    public sealed class MainMenuNavigationTests
    {
        [UnityTest]
        public IEnumerator StartButtonLoadsBattleScene()
        {
            // 从真实 MainMenu 场景触发按钮点击，验证场景跳转接线。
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
