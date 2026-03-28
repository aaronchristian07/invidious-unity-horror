using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    private bool _isLoading;

    private void Awake()
    {
        _isLoading = false;
    }

    public async void Game()
    {
        if (!NetworkManager.Singleton.IsServer || _isLoading) return;

        _isLoading = true;
        await Task.Delay(3000);
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }

    public void StartSinglePlayerGame()
    {
        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }
}
