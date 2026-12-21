using UnityEngine;
using UnityEngine.SceneManagement;

// All used Libaries

public class mainMenuLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
// loads all scenes
