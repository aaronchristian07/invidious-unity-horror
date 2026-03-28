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
    [SerializeField] PayloadManager PayloadManager;
    
    private string username, roomName, lobbyToJoinCode;
    private bool lobbyIsPrivate;

    private PopupManager popupManager;
    private LobbyLabelManager lobbyLabelManager;
    private LobbyListManager lobbyListManager;
    private List<Lobby> queryLobbyList = new List<Lobby>();

    private Lobby lobby;
    private float heartbeatTimer, heartbeatTimerMax, getLobbyTimer, getLobbyTimerMax;
    private string userID;

    private bool isLeftLobby, _alreadyLeft;

    private void Awake()
    {
        popupManager = GetComponent<PopupManager>();
        lobbyListManager = GetComponent<LobbyListManager>();
        isLeftLobby = false;
        _alreadyLeft = false;
    }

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
            UpdateLobbyData();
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

    private async void UpdateLobbyData()
    {
        if (lobby == null) return;

        try
        {
            lobby = await LobbyService.Instance.GetLobbyAsync(lobby.Id);

            string kickKey = "KickedMessage_" + AuthenticationService.Instance.PlayerId;
            if (lobby.Data != null && lobby.Data.ContainsKey(kickKey))
            {
                string message = lobby.Data[kickKey].Value;
                OnLocalPlayerKicked(message);
            }
            
            if (lobby.Data != null && lobby.Data.ContainsKey("HostLeft"))
            {
                string message = lobby.Data["HostLeft"].Value;
                OnHostLeft(message);
                return;
            }
            
            Debug.Log("lobby data refreshed");
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("update lobby error " + e);

            if (isLeftLobby)
            {
                isLeftLobby = false;
                Debug.Log("e left lobby dont kick");
                OnLocalPlayerLeft();
                return;
            }

            Debug.Log("kicked by catch error");
            OnLocalPlayerKicked("You have been removed from the room! :0");
        }
    }

    public Lobby GetCurrentLobby()
    {
        return lobby;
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
            int maxPlayers = 5;
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = lobbyIsPrivate,
                Player = GetPlayer()
            };
            lobby = await LobbyService.Instance.CreateLobbyAsync(roomName, maxPlayers, options);
            PayloadManager.SetupConnectionPayload();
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
            popupManager.OnHandleCreateLobby(success);
        }
    }

    private void OnHandleLobbyLabels(string lobbyName, string lobbyCode)
    {
        lobbyLabelManager.EditLabels();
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
            PayloadManager.SetupConnectionPayload();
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
            popupManager.OnHandleJoinLobby(success);
        }
    }

    public async void JoinLobbyById(string lobbyToJoinId)
    {
        // cannot join lobby if in one already
        if (lobby != null) return;

        bool success = false;
        try
        {
            JoinLobbyByIdOptions options = new JoinLobbyByIdOptions
            {
                Player = GetPlayer()
            };

            lobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobbyToJoinId, options);
            PayloadManager.SetupConnectionPayload();
            NetworkManager.Singleton.StartClient();
            success = true;
            Debug.Log("Joined lobby " + lobby.Name + lobby.Players.Count + " by ID " + lobbyToJoinId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
        finally
        {
            popupManager.OnHandleJoinLobby(success);
        }
    }

    public async void KickPlayer(string playerToKickId) {
        if (lobby == null) return;
        
        try
        {
            UpdateLobbyOptions options = new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject> { 
                    { "KickedMessage_" + playerToKickId,
                        new DataObject(DataObject.VisibilityOptions.Member, "You have been removed from the room!") }
                }
            };
            await LobbyService.Instance.UpdateLobbyAsync(lobby.Id, options);
            await LobbyService.Instance.RemovePlayerAsync(lobby.Id, playerToKickId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("kick player error " + e);
        }
    }

    private void OnLocalPlayerKicked(string message)
    {
        lobby = null;
        popupManager.ShowInfoPopup(message);
    }

    private void OnLocalPlayerLeft()
    {
        lobby = null;
        popupManager.HideLobbyPanel();
    }
    private void OnHostLeft(string message)
    {
        LeaveLobby();
        _alreadyLeft = false;
        lobby = null;
        popupManager.ShowInfoPopup(message);
    }

    public async void LeaveLobby()
    {
        if (lobby == null) return;

        try
        {
            if (lobby.HostId == AuthenticationService.Instance.PlayerId && !_alreadyLeft)
            {
                Debug.Log("Host is leaving, updating lobby data...");
                UpdateLobbyOptions options = new UpdateLobbyOptions
                    {
                        Data = new Dictionary<string, DataObject> {
                        { "HostLeft", new DataObject(DataObject.VisibilityOptions.Member, "The host has left the lobby!") }
                    }
                };
                await LobbyService.Instance.UpdateLobbyAsync(lobby.Id, options);
                _alreadyLeft = true;
                return;
            }

            await LobbyService.Instance.RemovePlayerAsync(lobby.Id, AuthenticationService.Instance.PlayerId);
            NetworkManager.Singleton.Shutdown();
            Debug.Log("left lobby");
            lobby = null;
            isLeftLobby = true;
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

    public int GetLobbyNumberOfPlayers()
    {
        if (lobby == null) return 0;

        return lobby.Players.Count;
    }

    public string GetLobbyName()
    {
        if (lobby == null) return "null name";

        Debug.Log("name: " + lobby.Name);
        return lobby.Name;
    }

    public string GetLobbyCode()
    {
        if (lobby == null) return "null code";

        Debug.Log("code: " + lobby.LobbyCode);
        return lobby.LobbyCode;
    }

    public async void RefreshLobbyList()
    {
        try
        {
            QueryLobbiesOptions options = new QueryLobbiesOptions
            {
                Count = 25,
                Filters = new List<QueryFilter>
                {
                    new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT),
                },
                Order = new List<QueryOrder>
                {
                    new QueryOrder(asc: false, field: QueryOrder.FieldOptions.Created)
                }
            };

            QueryResponse response = await LobbyService.Instance.QueryLobbiesAsync(options);
            queryLobbyList = response.Results;

            Debug.Log("Lobbies found: " + queryLobbyList.Count);

            lobbyListManager.UpdateLobbyListUI(queryLobbyList);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }
}
