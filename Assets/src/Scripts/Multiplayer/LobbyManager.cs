using System.Collections.Generic;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] string username;
    private Lobby lobby;
    private float heartbeatTimer, heartbeatTimerMax, getLobbyTimer, getLobbyTimerMax;

    public async void Start()
    {
        InitializationOptions options = new InitializationOptions().SetProfile(username);
        await UnityServices.InitializeAsync(options);

        AuthenticationService.Instance.SignedIn += () =>
        {
            Debug.Log("signed in user " + AuthenticationService.Instance.PlayerId);
        };

        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        heartbeatTimerMax = 25f;
        heartbeatTimer = heartbeatTimerMax;
        getLobbyTimerMax = 3f;
        getLobbyTimer = getLobbyTimerMax;
    }

    private async void Update()
    {
        if (lobby != null)
        {
            float time = Time.deltaTime;

            heartbeatTimer -= time;
            if (heartbeatTimer <= 0f)
            {
                heartbeatTimer = heartbeatTimerMax;
                await LobbyService.Instance.SendHeartbeatPingAsync(lobby.Id);
                Debug.Log("heartbeat");
            }

            getLobbyTimer -= time;
            if (getLobbyTimer <= 0f)
            {
                getLobbyTimer = getLobbyTimerMax;
                GetLobbyData();

            }
        }
    }

    private Player GetPlayer()
    {
        return new Player
        {
            Data = new Dictionary<string, PlayerDataObject>
            {
                { "Name", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, username) }
            }
        };
    }

    private async void GetLobbyData()
    {
        lobby = await LobbyService.Instance.GetLobbyAsync(lobby.Id);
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
                IsPrivate = false,
                Player = GetPlayer()
            };
            lobby = await LobbyService.Instance.CreateLobbyAsync(LobbyName, maxPlayers, options);

            Debug.Log("created lobby " + lobby.Name + " " + lobby.Id + " " + lobby.LobbyCode + " " + lobby.MaxPlayers);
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
        foreach (Lobby result in list.Results)
        {
            count++;
            Debug.Log($"{count}.  {result.Id}    {result.LobbyCode}    {result.Name}   Players: {result.Players.Count}");
        }
    }

    public async void QuickJoinLobby()
    {
        // cannot join lobby if in one already
        if (lobby != null) return;
        
        try {
            QuickJoinLobbyOptions options = new QuickJoinLobbyOptions
            {
                Player = GetPlayer()
            };

            lobby = await LobbyService.Instance.QuickJoinLobbyAsync(options);
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void JoinLobbyByCode(string lobbyToJoinCode)
    {
        // cannot join lobby if in one already
        if (lobby != null) return;

        try
        {
            JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions
            {
                Player = GetPlayer()
            };

            lobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyToJoinCode, options);
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count + " by code " + lobbyToJoinCode);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void JoinLobbyById (string lobbyToJoinId)
    {
        // cannot join lobby if in one already
        if (lobby != null) return;
        
        try {
            JoinLobbyByIdOptions options = new JoinLobbyByIdOptions
            {
                Player = GetPlayer()
            };

            lobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyToJoinId, options);
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count + " by ID " + lobbyToJoinId);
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
        foreach (Player player in lobby.Players)
        {
            Debug.Log(player.Id + " " + player.Data["Name"].Value);    
        }
    }
}
