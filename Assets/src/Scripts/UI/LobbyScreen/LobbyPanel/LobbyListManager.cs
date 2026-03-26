using System.Collections.Generic;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyListManager : MonoBehaviour
{
    [SerializeField] private GameObject lobbyEntryPrefab;
    [SerializeField] private Transform lobbyListContainer;

    private LobbyManager lobbyManager;
    private float refreshTimer, maxRefreshTimer;

    private void Awake()
    {
        lobbyManager = GetComponent<LobbyManager>();
        refreshTimer = maxRefreshTimer = 2f;
    }

    void Update()
    {
        HandleTimer();
    }

    private void HandleTimer()
    {
        refreshTimer -= Time.deltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer += maxRefreshTimer;
            lobbyManager.RefreshLobbyList();
        }
    }

    public void UpdateLobbyListUI(List<Lobby> lobbies)
    {
        if (lobbyListContainer == null) return;

        foreach (Transform child in lobbyListContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (Lobby lobby in lobbies)
        {
            if (lobbyListContainer == null) return;
            GameObject entry = Instantiate(lobbyEntryPrefab, lobbyListContainer);
            entry.GetComponent<LobbyListEntry>().Setup(lobby, lobbyManager);
        }
    }
}
