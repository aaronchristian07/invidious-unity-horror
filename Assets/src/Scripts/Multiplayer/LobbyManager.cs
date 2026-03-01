using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] TMP_InputField UsernameField, RoomNameField, LobbyCodeField;
    [SerializeField] GameObject PrivateCheckbox, hostPanel, clientPanel;
    [SerializeField] 
    private string username, roomName, lobbyToJoinCode;
    private bool lobbyIsPrivate;
    LobbyPanel lobbyPanel;

    private Lobby lobby;
    private float heartbeatTimer, heartbeatTimerMax, getLobbyTimer, getLobbyTimerMax;
    private string userID;

    public async void Start()
    {
        userID = Random.Range(1, 10000).ToString();

        InitializationOptions options = new InitializationOptions().SetProfile(userID);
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

        lobbyPanel = GetComponent<LobbyPanel>();
    }

    private void Update()
    {
        if (lobby != null)
        {
            float time = Time.deltaTime;
            OnHandleHeartbeat(time);
            OnUpdateLobby(time);
        }
    }

    private async void OnHandleHeartbeat(float time)
    {
        heartbeatTimer -= time;
        if (heartbeatTimer <= 0f)
        {
            heartbeatTimer = heartbeatTimerMax;
            await LobbyService.Instance.SendHeartbeatPingAsync(lobby.Id);
            Debug.Log("heartbeat");
        }
    }

    private void OnUpdateLobby(float time)
    {
        getLobbyTimer -= time;
        if (getLobbyTimer <= 0f)
        {
            getLobbyTimer = getLobbyTimerMax;
            GetLobbyData();
        }
    }

    private Player GetPlayer()
    {
        username = UsernameField.text;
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
        if (lobby == null) return;
        
        try
        {
            lobby = await LobbyService.Instance.GetLobbyAsync(lobby.Id);
            Debug.Log("lobby data refreshed");
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("get lobby data " + e);
            lobby = null;
        }
    }

    public async void CreateLobbyAsync()
    {
        // cannot create lobby if in one already
        if (lobby != null) return;

        bool success = false;

        try
        {
            roomName = RoomNameField.text;
            if (roomName == "") return;

            lobbyIsPrivate = PrivateCheckbox.activeSelf;
            int maxPlayers = 4;
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = lobbyIsPrivate,
                Player = GetPlayer()
            };
            lobby = await LobbyService.Instance.CreateLobbyAsync(roomName, maxPlayers, options);
            NetworkManager.Singleton.StartHost();

            Debug.Log("created lobby " + lobby.Name + " " + lobby.Id + " " + lobby.LobbyCode + " " + lobby.MaxPlayers + " " + username + " " + lobbyIsPrivate);
            OnHandleLobbyLabels(lobby.Name, lobby.LobbyCode);
            success = true;
        }
        catch
        {
            success = false;
        }
        finally
        {
            lobbyPanel.OnHandleCreateLobby(success);
        }
    }

    private void OnHandleLobbyLabels(string lobbyName, string lobbyCode)
    {
        lobbyPanel.EditLabels();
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
            NetworkManager.Singleton.StartClient();
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void JoinLobbyByCode()
    {
        // cannot join lobby if in one already
        if (lobby != null) return;

        bool success = false;
        try
        {
            lobbyToJoinCode = LobbyCodeField.text;
            Debug.Log("to join code " + lobbyToJoinCode);
            if (lobbyToJoinCode == "") return;

            JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions
            {
                Player = GetPlayer()
            };

            lobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyToJoinCode, options);
            NetworkManager.Singleton.StartClient();
            success = true;
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count + " by code " + lobbyToJoinCode);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e.Message);
            success = false;
        }
        finally
        {
            lobbyPanel.OnHandleJoinLobby(success);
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
            NetworkManager.Singleton.StartClient();
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count + " by ID " + lobbyToJoinId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void KickPlayer(string playerToKickId)
    {
        if (lobby == null) return;

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(lobby.Id, playerToKickId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("kickplayer error " + e);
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

    public async void DeleteLobby()
    {
        if (lobby == null) return;

        try
        {
            await LobbyService.Instance.DeleteLobbyAsync(lobby.Id);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("del lobby " + e);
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

    public string GetLobbyName()
    {
        if (lobby == null) return "null";

        Debug.Log("naem: " + lobby.Name);
        return lobby.Name;
    }

    public string GetLobbyCode()
    {
        if (lobby == null) return "null";

        Debug.Log("code: " + lobby.LobbyCode);
        return lobby.LobbyCode;
    }
}
