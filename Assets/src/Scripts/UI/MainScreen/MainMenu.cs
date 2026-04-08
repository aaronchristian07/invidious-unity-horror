using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private bool _isLoading = false;
    private bool _isQuitting = false;

    public async void LoadScene(int sceneNumber)
    {
        if (_isLoading)
        {
            Debug.LogWarning("Already loading scene");
            return;
        }
        _isLoading = true;
        await Task.Delay(3000);
        SceneManager.LoadScene(sceneNumber);
    }

    public void OpenSettings()
    {
        // no settings panel yet
    }

    public void QuitGame()
    {
        if (_isQuitting)
        {
            Debug.LogWarning("Already quitting game");
            return;
        }
        _isQuitting = true;
        OnApplicationQuit();
        Application.Quit();
    }
    private void OnApplicationQuit()
    {
        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
            NetworkManager.Singleton.NetworkConfig.ConnectionData = null;
        }
    }

}
