using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    [SerializeField] private GameObject maleExorcistPrefab, femaleExorcistPrefab, kuntiPrefab, wewePrefab;
    ItemSpawner spawner;

    private Vector3 exorcistSpawnpoint;

    private void Awake()
    {
        exorcistSpawnpoint = new Vector3(27, 10, 39);
        spawner = GetComponent<ItemSpawner>();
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

        foreach (ulong clientId in clientsCompleted)
        {
            SpawnPlayerForClient(clientId);
        }

        foreach (Controller player in FindObjectsByType<Controller>(FindObjectsSortMode.None))
        {
            player.EnableControllerClientRpc();
        }

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoaded;
        spawner.SpawnItems();
    }

    private void SpawnPlayerForClient(ulong clientId)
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

        //GameObject prefabToSpawn = (gender == "Female") ? femaleExorcistPrefab : maleExorcistPrefab;
        GameObject prefabToSpawn = (gender == "Female") ? kuntiPrefab : wewePrefab;  // force to be ghost for testing ghost

        GameObject playerInstance = Instantiate(prefabToSpawn, exorcistSpawnpoint, Quaternion.identity);
        NetworkObject netObj = playerInstance.GetComponent<NetworkObject>();

        netObj.SpawnAsPlayerObject(clientId);
    }
}
