using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadScene(int sceneNumber)
    {
        SceneManager.LoadScene(sceneNumber);
    }

    public void OpenSettings()
    {
        // no settings panel yet
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
