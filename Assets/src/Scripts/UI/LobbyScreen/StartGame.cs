using Unity.Netcode;
using UnityEngine.SceneManagement;

public class StartGame : NetworkBehaviour
{
    LobbyManager LobbyManager;

    void Start()
    {
        //LobbyManager = FindFirstObjectByType<LobbyManager>();
        LobbyManager = GetComponent<LobbyManager>();
    }

    [ServerRpc]
    public void StartGameServerRpc()
    {
        if (!IsServer) return;

        NetworkManager.SceneManager.LoadScene("Dock Thing", LoadSceneMode.Single);
    }
}
