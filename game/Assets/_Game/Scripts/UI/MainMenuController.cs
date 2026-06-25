using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneStrokeDemon
{
    public sealed class MainMenuController : MonoBehaviour
    {
        public void StartGame()
        {
            SceneManager.LoadScene(MvpSceneNames.Battle);
        }
    }
}
