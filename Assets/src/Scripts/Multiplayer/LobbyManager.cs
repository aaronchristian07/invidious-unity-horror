using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    private Lobby lobby;
    private float heartbeatTimer;
    private float heartbeatTimerMax;

    public async void Start()
    {
        await UnityServices.InitializeAsync();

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
            heartbeatTimer = Time.deltaTime;
            if (heartbeatTimer <= 0f)
            {
                heartbeatTimer = heartbeatTimerMax;
                await LobbyService.Instance.SendHeartbeatPingAsync(lobby.Id);
            }
        }
    }

    public async void CreateLobbyAsync()
    {
        try
        {
            string LobbyName = "Room";  // temp hard code
            int maxPlayers = 4;
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = false,
                IsLocked = false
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
            Debug.Log(count + ": " + result);
        }
    }

    public async void QuickJoinLobby()
    {
        try {
            await LobbyService.Instance.QuickJoinLobbyAsync();
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }
}
