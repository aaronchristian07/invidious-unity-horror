using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyListEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI roomNameText;
    [SerializeField] private TextMeshProUGUI playerCountText;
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
        lobbyId = lobby.Id;

        Debug.Log("lobby id " + lobbyId);
    }

    public void JoinThisLobby()
    {
        lobbyManager.JoinLobbyById(lobbyId);
    }
}
