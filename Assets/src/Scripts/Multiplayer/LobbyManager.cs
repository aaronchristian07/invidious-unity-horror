using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] string username;
    private Lobby lobby;
    private float heartbeatTimer;
    private float heartbeatTimerMax;

    public async void Start()
    {
        InitializationOptions options = new InitializationOptions().SetProfile(username);
        await UnityServices.InitializeAsync(options);

        AuthenticationService.Instance.SignedIn += () =>
        {
            Debug.Log("signed in user " + AuthenticationService.Instance.PlayerId);
        };

        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        heartbeatTimerMax = 20f;
        heartbeatTimer = heartbeatTimerMax;
    }

    private async void Update()
    {
        if (lobby != null)
        {
            heartbeatTimer -= Time.deltaTime;
            if (heartbeatTimer <= 0f)
            {
                heartbeatTimer = heartbeatTimerMax;
                await LobbyService.Instance.SendHeartbeatPingAsync(lobby.Id);
                Debug.Log("heartbeat");
            }
        }
    }

    public async void CreateLobbyAsync()
    {
        // cannot create lobby if in one already
        if (lobby != null) return;

        try
        {
            string LobbyName = "Room";  // temp hard code
            int maxPlayers = 4;
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = false
            };
            lobby = await LobbyService.Instance.CreateLobbyAsync(LobbyName, maxPlayers, options);

            Debug.Log("created lobby " + LobbyName + " " + maxPlayers);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("error" + e);
        }
    }

    public async void CheckLobbies()
    {
        QueryResponse list = await LobbyService.Instance.QueryLobbiesAsync();
        Debug.Log("lobbies count: " + list.Results.Count);
        int count = 0;
        foreach (var result in list.Results)
        {
            count++;
            Debug.Log($"{count}.  {result.Name}   Players: {result.Players.Count}");
        }
    }

    public async void QuickJoinLobby()
    {
        // cannot join lobby if in one already
        if (lobby != null) return;
        
        try {
            lobby = await LobbyService.Instance.QuickJoinLobbyAsync();
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void LeaveLobby()
    {
        if (lobby == null) return;

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(lobby.Id, AuthenticationService.Instance.PlayerId);
            Debug.Log("left lobby");
            lobby = null;
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public void PrintLobbyPlayers()
    {
        if (lobby == null) return;

        Debug.Log("currenly in lobby " + lobby.Name + " " + lobby.Players.Count + "/" + lobby.MaxPlayers);
        foreach (var player in lobby.Players)
        {
            Debug.Log(player);
        }
    }
}
