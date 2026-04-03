using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public static bool IsSingleplayer;
    private bool _isLoading;


    public static StartGame Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _isLoading = false;
    }

    public async void StartMultiplayerGame()
    {
        if (!NetworkManager.Singleton.IsServer || _isLoading) return;

        _isLoading = true;
        IsSingleplayer = false;
        await Task.Delay(3000);
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }

    public async void StartSingleplayerGame()
    {
        if (_isLoading) return;

        _isLoading = true;
        IsSingleplayer = true;
        await Task.Delay(3000);
        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }
}
