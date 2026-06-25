using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OneStrokeDemon
{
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
