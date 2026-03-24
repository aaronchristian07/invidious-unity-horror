using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private List<GameObject> itemPrefabs;

    private int numberOfItems;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        numberOfItems = Random.Range(5, 11);  // 5-10
        Debug.Log("Spawn:" + numberOfItems);
        //SpawnItems();
    }

    public void SpawnItems()
    {
        if (!IsServer) return;

        for (int i = 0; i < numberOfItems; i++)
        {
            GameObject prefabToSpawn = itemPrefabs[Random.Range(0, itemPrefabs.Count)];

            Vector3 randomSpawnPosition = new Vector3(
                Random.Range(6f, 8f),
                Random.Range(5f, 7f),
                Random.Range(49f, 51f)
            );

            GameObject spawnedItem = Instantiate(prefabToSpawn, randomSpawnPosition, Quaternion.identity);
            
            NetworkObject netObj = spawnedItem.GetComponent<NetworkObject>();
            if (netObj != null)
            {
                netObj.Spawn(true);
            }
            else
            {
                Debug.LogError("no net obj");
            }
        }
    }
}