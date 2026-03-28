using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private List<GameObject> itemPrefabs;
    [SerializeField] private List<GameObject> spawnpoints;

    private float spawnRadius = 10f;
    private int maxAttemptPerItem = 20;
    private int numberOfItems;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        numberOfItems = Random.Range(5, 11);  // 5-10
        Debug.Log("Spawn:" + numberOfItems);
    }

    public void SpawnItems()
    {
        if (!IsServer) return;

        for (int i = 0; i < numberOfItems; i++)
        {
            GameObject randSpawnpoint = spawnpoints[Random.Range(0, spawnpoints.Count)];

            Vector3 randomNavPoint = GetRandomPointOnNavMesh(randSpawnpoint);

            if (randomNavPoint != Vector3.zero)
            {
                GameObject prefabToSpawn = itemPrefabs[Random.Range(0, itemPrefabs.Count)];
                
                GameObject spawnedItem = Instantiate(prefabToSpawn, randomNavPoint + Vector3.up * 0.4f, Quaternion.identity);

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

    private Vector3 GetRandomPointOnNavMesh(GameObject sp)
    {
        for (int i = 0; i < maxAttemptPerItem; i++)
        {
            Vector3 randomPoint = sp.transform.position + Random.insideUnitSphere * spawnRadius;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }

        Debug.LogWarning("cant find navmesh location - itemSpawner");
        return Vector3.zero;
    }
}