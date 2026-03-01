using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    ItemSpawner spawner;

    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoaded;
        spawner = GetComponent<ItemSpawner>();
        Debug.Log("spawner spawn");
    }

    private void OnSceneLoaded(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        Debug.Log("load scene");
        foreach (ExorcistController player in FindObjectsByType<ExorcistController>(FindObjectsSortMode.None))
        {
            //if (IsServer) player.EnableController();
            //else player.EnableControllerClientRpc();
            player.EnableControllerClientRpc();
        }
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoaded;

        spawner.SpawnItems();
    }
}
