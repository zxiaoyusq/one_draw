using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneStrokeDemon
{
    public sealed class BootBootstrap : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("OneStrokeDemon boot scene loaded.");
            SceneManager.LoadScene(MvpSceneNames.MainMenu);
        }
    }
}
