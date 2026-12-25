using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public static StartGame Instance { get; private set; }
    
    public static bool IsSingleplayer;
    private bool _isLoading;

    [SerializeField] private LobbyManager lobbyManager;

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

        int numberOfPlayers = lobbyManager.GetLobbyNumberOfPlayers();

        _isLoading = true;
        IsSingleplayer = false;

        Debug.Log("start multiplayer waiting for clients to connect relay");

        float timeout = 30f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
            if (NetworkManager.Singleton.ConnectedClients.Count >= numberOfPlayers)
            {
                Debug.Log("start multiplayer client connected, loading scene");
                break;
            }

            elapsed += Time.deltaTime;
            await Task.Yield();
        }

        if (elapsed >= timeout)
        {
            Debug.LogWarning("start multiplayer timed out waiting for relay connection");
            return;
        }

        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
        _isLoading = false;
    }

    public async void StartSingleplayerGame()
    {
        if (_isLoading) return;

        _isLoading = true;
        IsSingleplayer = true;

        Debug.Log("[StartGame] sending setup connection payload");

        PayloadManager.Instance.PrepareHost();
        PayloadManager.Instance.SetupConnectionPayload();
        await RelayManager.Instance.CreateRelay();
        //await Task.Delay(3000);
        NetworkManager.Singleton.StartHost();
        
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }
}
