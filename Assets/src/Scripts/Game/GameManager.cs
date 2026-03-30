using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    [SerializeField] private GameObject maleExorcistPrefab, femaleExorcistPrefab, kuntiPrefab, tuyulPrefab, wewePrefab;
    private ItemSpawner spawner;
    private LobbySettings lobbySettings;

    private Vector3 exorcistSpawnpoint;

    private void Awake()
    {
        exorcistSpawnpoint = new Vector3(27, 10, 39);
        spawner = GetComponent<ItemSpawner>();
        lobbySettings = GetComponent<LobbySettings>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(string sceneName, LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut
    )
    {
        if (!IsServer) return;

        if (StartGame.IsSingleplayer)
        {
            LoadSingleplayerGame(clientsCompleted[0]);
        }
        else
        {
            LoadMultiplayerGame(clientsCompleted);
        }

        foreach (Controller player in FindObjectsByType<Controller>(FindObjectsSortMode.None))
        {
            player.EnableControllerClientRpc();
        }

        spawner.SpawnItems();

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoaded;
    }

    private void SpawnPlayerForClient(ulong clientId, bool isGhost)
    {
        Vector3 spawnpoint;
        GameObject prefabToSpawn;

        if (!isGhost)
        {
            string gender = "Female";
            if (PayloadManager.PlayerGenderChoices.ContainsKey(clientId))
            {
                gender = PayloadManager.PlayerGenderChoices[clientId];
            }
            else
            {
                Debug.Log("does not contain key");
            }
            Debug.Log("final gender " + gender);

            prefabToSpawn = (gender == "Female") ? femaleExorcistPrefab : maleExorcistPrefab;
            spawnpoint = exorcistSpawnpoint;
        }
        else
        {
            string ghost = "Random";
            if (PayloadManager.PlayerGhostChoices.ContainsKey(clientId))
                ghost = PayloadManager.PlayerGhostChoices[clientId];
            else
                Debug.LogWarning("ghost dict does not contain key");

            prefabToSpawn = PickGhost(ghost);
            spawnpoint = spawner.GetRandomPointOnNavMesh(20f, 20);
        }

        GameObject playerInstance = Instantiate(prefabToSpawn, spawnpoint, Quaternion.identity);
        NetworkObject netObj = playerInstance.GetComponent<NetworkObject>();

        netObj.SpawnAsPlayerObject(clientId);
    }

    private GameObject PickGhost(string ghost)
    {
        switch (ghost)
        {
            case "Random":
                string[] ghosts = { "Kunti", "Tuyul", "Wewe" };
                string randomGhost = ghosts[Random.Range(0, ghosts.Length)];
                return PickGhost(randomGhost);
            case "Kunti":
                return kuntiPrefab;
            case "Tuyul":
                return tuyulPrefab;
            case "Wewe":
                return wewePrefab;
            default:
                return PickGhost("Random");
        }
    }

    private void LoadSingleplayerGame(ulong clientCompleted)
    {
        SpawnPlayerForClient(clientCompleted, false);
        int ghostCount = lobbySettings.GetGhostCount();
        for (int i = 0; i < ghostCount; i++)
        {
            GameObject prefab = PickGhost("Random");  // will add prefab for AI
            Vector3 spawnpoint = spawner.GetRandomPointOnNavMesh(20f, 20);

            GameObject ghostAI = Instantiate(prefab, spawnpoint, Quaternion.identity);
            ghostAI.GetComponent<NetworkObject>().Spawn();
        }
    }

    private void LoadMultiplayerGame(List<ulong> clientsCompleted)
    {
        int ghostCount = lobbySettings.GetGhostCount();
        int[] playersToBeGhosts = new int[ghostCount];
        int ghosts = 0, i = 0;
        while (ghosts < ghostCount)
        {
            int toBeGhostIndex = Random.Range(0, clientsCompleted.Count);
            if (playersToBeGhosts.Contains(toBeGhostIndex))
                continue;
            else
            {
                playersToBeGhosts[i] = toBeGhostIndex;
                i++;
            }
        }

        int playerIndex = 0;
        foreach (ulong clientId in clientsCompleted)
        {
            bool isGhost = false;
            if (playersToBeGhosts.Contains(playerIndex))
                isGhost = true;

            SpawnPlayerForClient(clientId, isGhost);
        }
    }
}
