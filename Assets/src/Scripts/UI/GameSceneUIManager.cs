using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

public class GameSceneUIManager : MonoBehaviour
{
    [SerializeField] public GameObject clueContainer;

    public void OnBackToLobby()
    {
        ShutdownAndLoad(1);
    }

    public void OnBackToTitle()
    {
        ShutdownAndLoad(0);
    }

    private async void ShutdownAndLoad(int sceneNumber)
    {
        LobbyManager lobbyManager = FindFirstObjectByType<LobbyManager>();
        if (lobbyManager != null)
        {
            lobbyManager.DeleteLobby();
            await Task.Yield();
        }

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
            NetworkManager.Singleton.NetworkConfig.ConnectionData = null;
            await Task.Yield();
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneNumber);
    }
}
