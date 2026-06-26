using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneStrokeDemon
{
    // Boot 场景只承担启动日志和主菜单跳转，不承载玩法状态。
    public sealed class BootBootstrap : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("OneStrokeDemon boot scene loaded.");
            SceneManager.LoadScene(MvpSceneNames.MainMenu);
        }
    }
}
