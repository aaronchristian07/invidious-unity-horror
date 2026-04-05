using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject maleExorcistPrefab, femaleExorcistPrefab, kuntiPrefab, tuyulPrefab, wewePrefab;
    [SerializeField] public GameObject[] AIPrefabs;
    private ItemSpawner spawner;
    private LobbySettings lobbySettings;

    private Vector3 exorcistSpawnpoint;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        exorcistSpawnpoint = new Vector3(27, 10, 39);
        spawner = GetComponent<ItemSpawner>();
        lobbySettings = FindFirstObjectByType<LobbySettings>();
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
        Debug.Log("Completed count: " + clientsCompleted.Count);
        Debug.Log("Timed out count: " + clientsTimedOut.Count);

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
            Debug.Log("I am exoricst");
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
            Debug.Log("i am ghist");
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
                Debug.Log("Got kunti");
                return kuntiPrefab;
            case "Tuyul":
                Debug.Log("Got tuyul");
                return tuyulPrefab;
            case "Wewe":
                Debug.Log("Got wewe");
                return wewePrefab;
            default:
                Debug.Log("Got random");
                return PickGhost("Random");
        }
    }

    private void LoadSingleplayerGame(ulong clientCompleted)
    {
        SpawnPlayerForClient(clientCompleted, false);

        int rng = Random.Range(1, 101);
        //int ghostCount = (rng <= 70) ? 1 : 2;
        int ghostCount = 1;
        int usedIndex = -1;
        for (int i = 0; i < ghostCount; i++)
        {
            int randomIndex = usedIndex;
            while (usedIndex == randomIndex)
            {
                randomIndex = Random.Range(0, AIPrefabs.Length);
            }
            GameObject prefab = AIPrefabs[randomIndex];
            Vector3 spawnpoint = spawner.GetRandomPointOnNavMesh(20f, 20);

            GameObject ghostAI = Instantiate(prefab, spawnpoint, Quaternion.identity);
            ghostAI.GetComponent<NetworkObject>().Spawn();
        }
    }

    private void LoadMultiplayerGame(List<ulong> clientsCompleted)
    {
        int ghostCount = lobbySettings.GetGhostCount();
        int[] playersToBeGhosts = new int[ghostCount];
        Debug.Log("Ghost count: " + ghostCount);
        int ghosts = 0;
        while (ghosts < ghostCount)
        {
            int toBeGhostIndex = Random.Range(0, clientsCompleted.Count);
            Debug.Log("to be index: " +  toBeGhostIndex + " " + ghosts);
            if (playersToBeGhosts.Contains(toBeGhostIndex))
                continue;
            else
            {
                playersToBeGhosts[ghosts] = toBeGhostIndex;
                ghosts++;
            }
        }

        int playerIndex = 0;
        foreach (ulong clientId in clientsCompleted)
        {
            bool isGhost = false;
            if (playersToBeGhosts.Contains(playerIndex))
            {
                isGhost = true;
                Debug.Log("index present");
            }
            else
            {
                Debug.Log("index not present");
            }

            SpawnPlayerForClient(clientId, isGhost);
            playerIndex++;
        }
    }
}
