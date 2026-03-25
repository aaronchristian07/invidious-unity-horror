using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyListEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI roomNameText;
    [SerializeField] private TextMeshProUGUI playerCountText;
    //private string lobbyCode;
    private string lobbyId;

    private LobbyManager lobbyManager;

    private void Awake()
    {
        lobbyManager = GetComponent<LobbyManager>();
    }

    public void Setup(Lobby lobby, LobbyManager manager)
    {
        roomNameText.text = lobby.Name;
        playerCountText.text = $"{lobby.Players.Count}/{lobby.MaxPlayers}";
        lobbyManager = manager;
        //lobbyCode = manager.GetLobbyCode();
        lobbyId = lobby.Id;

        //Debug.Log("lobby code " + lobbyCode);
        Debug.Log("lobby id " + lobbyId);
    }

    public void JoinThisLobby()
    {
        //lobbyManager.JoinLobbyByCodeManual(lobbyCode);
        lobbyManager.JoinLobbyById(lobbyId);
    }
}
