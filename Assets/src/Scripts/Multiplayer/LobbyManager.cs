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
    private bool _isUpdating, _isRefreshing, _isInteracting;

    private PopupManager popupManager;
    private LobbyLabelManager lobbyLabelManager;
    private LobbyListManager lobbyListManager;
    private List<Lobby> queryLobbyList = new List<Lobby>();

    private Lobby lobby;
    private float heartbeatTimer, heartbeatTimerMax, getLobbyTimer, getLobbyTimerMax;
    private string userID;

    private bool IsLobbyHost => lobby.HostId == AuthenticationService.Instance.PlayerId;

    private void Awake()
    {
        popupManager = GetComponent<PopupManager>();
        lobbyListManager = GetComponent<LobbyListManager>();
        lobbyLabelManager = GetComponent<LobbyLabelManager>();
        _isInteracting = _isUpdating = _isRefreshing = false;
    }

    public async void Start()
    {
        if (UnityServices.State == ServicesInitializationState.Initialized) return;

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
            if (lobby.HostId == AuthenticationService.Instance.PlayerId)
                OnHandleHeartbeat(time);

            OnUpdateLobby(time);
        }
    }

    public async void JoinRelayBeforeStart()
    {
        if (IsLobbyHost)
        {
            try
            {
                Debug.Log("StartGame");

                string relayCode = await RelayManager.Instance.CreateRelay();
                Debug.Log("start game wiht relay code: " + relayCode);

                Lobby relayLobby = await Lobbies.Instance.UpdateLobbyAsync(lobby.Id, new UpdateLobbyOptions
                {
                    Data = new Dictionary<string, DataObject> {
                        { "RelayCode", new DataObject(DataObject.VisibilityOptions.Member, relayCode) }
                    }
                });

                lobby = relayLobby;
                StartGame.Instance.StartMultiplayerGame();
            }
            catch (LobbyServiceException e)
            {
                Debug.Log("lobby manager start game error: " + e);
            }
        }
    }

    private async void OnHandleHeartbeat(float time)
    {
        if (lobby == null) return;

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
            getLobbyTimer += getLobbyTimerMax;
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
        if (lobby == null || _isUpdating) return;
        _isUpdating = true;

        try
        {
            lobby = await LobbyService.Instance.GetLobbyAsync(lobby.Id);

            Debug.Log("updating data");

            string kickKey = "KickedMessage_" + AuthenticationService.Instance.PlayerId;
            Debug.Log(username + "'s kick key: " + kickKey);
            if (lobby.Data != null)
            {
                foreach (var entry in lobby.Data)
                {
                    Debug.Log($"Key: {entry.Key} / Value: {entry.Value.Value} / Visibility: {entry.Value.Visibility}");
                }

                if (lobby.Data.ContainsKey(kickKey))
                {
                    Debug.Log("I HAVE BEEN KICKED");
                    OnLocalPlayerKicked(lobby.Data[kickKey].Value);
                    return;
                }

                if (lobby.Data.ContainsKey("HostLeft"))
                {
                    Debug.Log("Host has left");
                    OnHostLeft(lobby.Data["HostLeft"].Value);
                    return;
                }

                if (lobby.Data["RelayCode"].Value != "empty")
                {
                    if (!IsLobbyHost)
                    {
                        RelayManager.Instance.JoinRelay(lobby.Data["RelayCode"].Value);
                    }
                    lobby = null;
                }
            }
        }
        catch (LobbyServiceException e)
        {
            OnHostLeft("The room has been closed. " + e);
        }
        finally
        {
            _isUpdating = false;
        }
    }

    public Lobby GetCurrentLobby()
    {
        return lobby;
    }

    public async void CreateLobbyAsync()
    {
        // cannot create lobby if in one already
        if (_isInteracting || lobby != null) return;
        _isInteracting = true;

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
                Player = GetPlayer(),
                Data = new Dictionary<string, DataObject>() {
                    { "RelayCode", new DataObject(DataObject.VisibilityOptions.Member, "empty") }
                }
            };
            lobby = await LobbyService.Instance.CreateLobbyAsync(roomName, maxPlayers, options);
            PayloadManager.Instance.PrepareHost();
            PayloadManager.Instance.SetupConnectionPayload();
            //NetworkManager.Singleton.StartHost();

            Debug.Log("created lobby " + lobby.Name + " " + lobby.Id + " " + lobby.LobbyCode + " " + lobby.MaxPlayers + " " + username + " " + lobbyIsPrivate);
            OnHandleLobbyLabels(lobby.Name, lobby.LobbyCode);
            success = true;
        }
        catch (LobbyServiceException e)
        {
            success = false;
            Debug.Log("create lobby error " + e);
        }
        finally
        {
            popupManager.OnHandleCreateLobby(success);
            _isInteracting = false;
        }
    }

    private void OnHandleLobbyLabels(string lobbyName, string lobbyCode)
    {
        lobbyLabelManager.EditLabels();
    }

    public async void CheckLobbies()
    {
        if (_isRefreshing) return;

        _isRefreshing = true;

        try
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
        catch (LobbyServiceException e)
        {
            Debug.LogWarning("check lobbies error " + e);
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    public async void JoinLobbyByCode()
    {
        // cannot join lobby if in one already
        if (lobby != null || _isInteracting) return;

        _isInteracting = true;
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
            PayloadManager.Instance.PrepareHost();
            PayloadManager.Instance.SetupConnectionPayload();
            //NetworkManager.Singleton.StartClient();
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
            _isInteracting = false;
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
            PayloadManager.Instance.PrepareHost();
            PayloadManager.Instance.SetupConnectionPayload();
            //NetworkManager.Singleton.StartClient();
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

    public async void KickPlayer(string playerToKickId)
    {
        if (lobby == null || _isInteracting) return;

        _isInteracting = true;
        try
        {
            UpdateLobbyOptions options = new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject> {
                    { "KickedMessage_" + playerToKickId,
                        new DataObject(DataObject.VisibilityOptions.Member, "You have been removed from the room!") }
                }
            };
            Debug.Log("Generated Kick key: " + "KickedMessage_" + playerToKickId);
            await LobbyService.Instance.UpdateLobbyAsync(lobby.Id, options);
            await LobbyService.Instance.RemovePlayerAsync(lobby.Id, playerToKickId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log("kick player error " + e);
        }
        finally
        {
            _isInteracting = false;
        }
    }

    private void OnLocalPlayerLeft()
    {
        lobby = null;
        popupManager.HideLobbyPanel();
    }

    private void OnLocalPlayerKicked(string message)
    {
        ShutDown();
        popupManager.ShowInfoPopup(message);
    }

    private void OnHostLeft(string message)
    {
        ShutDown();
        popupManager.ShowInfoPopup(message);
    }

    private void ShutDown()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
            NetworkManager.Singleton.NetworkConfig.ConnectionData = null;
        }

        lobby = null;
        _isInteracting = false;
        _isUpdating = false;
        popupManager.HideLobbyPanel();
    }

    public async void LeaveLobby()
    {
        if (lobby == null || _isInteracting) return;
        _isInteracting = true;

        try
        {
            if (lobby.HostId == AuthenticationService.Instance.PlayerId)
            {
                Debug.Log("Host is leaving");

                UpdateLobbyOptions options = new UpdateLobbyOptions
                {
                    Data = new Dictionary<string, DataObject> {
                    { "HostLeft", new DataObject(DataObject.VisibilityOptions.Member, "The host has left the lobby!") }
                }
                };
                await LobbyService.Instance.UpdateLobbyAsync(lobby.Id, options);
                await LobbyService.Instance.DeleteLobbyAsync(lobby.Id);
            }
            else
            {
                await LobbyService.Instance.RemovePlayerAsync(lobby.Id, AuthenticationService.Instance.PlayerId);
            }

            NetworkManager.Singleton.Shutdown();
            NetworkManager.Singleton.NetworkConfig.ConnectionData = null;
            OnLocalPlayerLeft();
        }
        catch (LobbyServiceException e)
        {
            Debug.LogWarning("Leave lobby error: " + e);
            OnLocalPlayerLeft();
        }
        finally
        {
            _isInteracting = false;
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
        if (_isRefreshing)
        {
            Debug.LogWarning("Can't refresh, still refreshing!");
            return;
        }

        _isRefreshing = true;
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
        finally
        {
            _isRefreshing = false;
        }
    }
}
