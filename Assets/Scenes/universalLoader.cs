using UnityEngine;
using UnityEngine.SceneManagement;

// loads all scenes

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