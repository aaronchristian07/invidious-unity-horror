using System.Collections.Generic;
using Unity.Services.Lobbies.Models;
using Unity.Transforms;
using UnityEngine;

public class LobbyData : MonoBehaviour
{
    [SerializeField] private Transform hostPlayerContainer;
    [SerializeField] private Transform clientPlayerContainer;
    [SerializeField] private GameObject playerEntryPrefab;

    private LobbyManager lobbyManager;

    private void Awake()
    {
        lobbyManager = GetComponent<LobbyManager>();
    }

    public void UpdateLobbyData(Lobby lobby)
    {
        ClearPlayerList(hostPlayerContainer);
        ClearPlayerList(clientPlayerContainer);

        bool isLocalUserHost = lobby.HostId == Unity.Services.Authentication.AuthenticationService.Instance.PlayerId;

        foreach (Player player in lobby.Players)
        {
            string displayName = "ALEEN";

            if (player.Data != null && player.Data.ContainsKey("Name"))
            {
                displayName = player.Data["Name"].Value;
            }

            GameObject entry;
            if (isLocalUserHost)
                entry = CreatePlayerEntry(displayName, hostPlayerContainer);
            else
                entry = CreatePlayerEntry(displayName, clientPlayerContainer);

            entry.GetComponent<LobbyPlayerEntry>().Setup(
                displayName,
                player.Id,
                isLocalUserHost,
                lobbyManager
            );
        }
    }

    private GameObject CreatePlayerEntry(string name, Transform container)
    {
        GameObject entry = Instantiate(playerEntryPrefab, container);
        entry.GetComponent<LobbyPlayerEntry>().SetPlayerName(name);
        Debug.Log("created entry for " + name);

        return entry;
    }

    private void ClearPlayerList(Transform container)
    {
        if (container == null) return;

        List<GameObject> childrenToDestroy = new List<GameObject>();

        foreach (Transform child in container)
        {
            childrenToDestroy.Add(child.gameObject);
        }

        foreach (GameObject child in childrenToDestroy)
        {
            child.transform.SetParent(null);
            child.SetActive(false);
            Destroy(child);
        }
    }
}
