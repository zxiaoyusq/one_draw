using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    // 主菜单控制器，负责进入战斗场景和基础静音开关。
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button muteButton;

        public bool IsMuted { get; private set; }

        public void StartGame()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
        }

        public void ToggleMute()
        {
            // MVP 使用全局 AudioListener 音量实现简单静音。
            IsMuted = !IsMuted;
            AudioListener.volume = IsMuted ? 0f : 1f;
        }

        private void Awake()
        {
            if (muteButton != null)
            {
                muteButton.onClick.AddListener(ToggleMute);
            }
        }

        private void OnDestroy()
        {
            if (muteButton != null)
            {
                muteButton.onClick.RemoveListener(ToggleMute);
            }
        }
    }
}
