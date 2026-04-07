using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private List<GameObject> itemPrefabs;
    [SerializeField] public List<GameObject> Spawnpoints;
    [SerializeField] private GameObject paperPrefab, medkitPrefab;

    private float spawnRadius = 10f;
    private int maxAttemptPerItem = 20;
    private int numberOfItems, variants;

    //public List<string> ItemNames = new List<string>
    //{
    //    "Salt", "Bamboo", "Iron Chain", "Needle", "Garlic", "Mirror",
    //    "Lidi Broom", "Scissors", "Nails", "Marble", "Knife", "Fish",
    //    "Banana Leaf", "Kelor Leaf"
    //};

    public Dictionary<string, string> banishmentItems = new Dictionary<string, string>()
    {
        { "Bamboo", "The hollow green shoot traps the spirit." },
        { "Banana Leaf", "A large leaf that can cover it." },
        { "Fish", "Something that reminds it of the sea." },
        { "Garlic", "The pungent smell drives it away." },
        { "Iron Chain", "Cold iron chains bears its rage." },
        { "Kelor Leaf", "A bitter leaf that repels it." },
        { "Knife", "A sharp blade to fend it off." },
        { "Lidi Broom", "A broom of sticks sweeps the spirit away." },
        { "Marble", "Shiny orbs that distract the spirit." },
        { "Mirror", "It fears its own reflection." },
        { "Nails", "Nails to bind the spirit to the earth." },
        { "Needle", "It's scared of pointy items." },
        { "Salt", "White grains from the sea it burns." },
        { "Scissors", "Their rags it cuts." },
    };

    //public override void OnNetworkSpawn()
    //{
    //    if (!IsServer) return;

    //    numberOfItems = Random.Range(5, 11);  // 5-10
    //    Debug.Log("Spawn:" + numberOfItems);
    //}

    LobbySettings lobbySettings;

    private const int paperCount = 9;
    private const int medkitCount = 4;

    List<string> realItemNames;
    List<string> keyList;
    RitualManager ritualManager;

    private void Awake()
    {
        lobbySettings = FindFirstObjectByType<LobbySettings>();
        ritualManager = FindFirstObjectByType<RitualManager>();

        realItemNames = new List<string>();
        keyList = new List<string>(banishmentItems.Keys);
    }

    
    private int ghostCount => lobbySettings.GetGhostCount();

    public void SpawnItems()
    {
        if (!IsServer) return;

        Debug.Log($"[Spawner] Starting SpawnItems. GhostCount: {ghostCount}, PaperCount: {paperCount}");

        variants = Random.Range(4, 7) + ghostCount;
        numberOfItems = variants + Random.Range(1 * ghostCount, variants);

        Debug.Log($"[Spawner] Calculated Variants: {variants}, Total Items to Spawn: {numberOfItems}");

        List<int> banishmentItemIndexes = GenerateRandomUniqueList(0, 13, variants);
        Debug.Log($"[Spawner] Banishment Indices (Pool): {string.Join(", ", banishmentItemIndexes)}");

        List<int> realBanishmentItemIndexes = GenerateRandomUniqueList(banishmentItemIndexes, 3 * ghostCount);
        Debug.Log($"[Spawner] Real Banishment Indices (Ritual): {string.Join(", ", realBanishmentItemIndexes)}");
        
        foreach (int index in realBanishmentItemIndexes)
        {
            realItemNames.Add(keyList[index]);
        }
        ritualManager.SetRequiredItems(realItemNames);

        for (int i = 0; i < numberOfItems; i++)
        {
            Vector3 randomNavPoint = GetRandomPointOnNavMesh();

            if (randomNavPoint != Vector3.zero)
            {
                GameObject prefabToSpawn;
                int chosenIndex;

                if (i < variants)
                {
                    chosenIndex = banishmentItemIndexes[i];
                    prefabToSpawn = itemPrefabs[chosenIndex];
                }
                else
                {
                    chosenIndex = banishmentItemIndexes[Random.Range(0, variants)];
                    prefabToSpawn = itemPrefabs[chosenIndex];
                }

                Debug.Log($"[Spawner] Spawning Item {i}: Index {chosenIndex} (Prefab: {prefabToSpawn.name})");

                GameObject spawnedItem = Instantiate(prefabToSpawn, randomNavPoint + Vector3.up * 0.4f, Quaternion.identity);

                NetworkObject netObj = spawnedItem.GetComponent<NetworkObject>();
                if (netObj != null)
                {
                    netObj.Spawn(true);
                }
                else
                {
                    Debug.LogError($"[Spawner] CRITICAL: Item Prefab {prefabToSpawn.name} is missing a NetworkObject!");
                }
            }
            else
            {
                Debug.LogWarning($"[Spawner] Item {i} failed to find a NavMesh point.");
            }
        }

        Debug.Log($"[Spawner] Starting Paper Spawning. Expecting {paperCount} papers.");

        for (int i = 0; i < paperCount; i++)
        {
            Vector3 randomNavPoint = GetRandomPointOnNavMesh();
            if (randomNavPoint != Vector3.zero)
            {
                GameObject paperObject = Instantiate(paperPrefab, randomNavPoint + Vector3.up * 0.4f, Quaternion.identity);
                NetworkObject netObj = paperObject.GetComponent<NetworkObject>();

                if (netObj != null)
                {
                    netObj.Spawn(true);
                    Paper paperComponent = netObj.GetComponent<Paper>();

                    if (paperComponent != null)
                    {
                        int ritualListSize = realBanishmentItemIndexes.Count;
                        int assignedIndex = realBanishmentItemIndexes[i % ritualListSize];

                        Debug.Log($"[Spawner] Paper {i} assigned Ritual Index: {assignedIndex} (Modulo result: {i % ritualListSize})");
                        paperComponent.SetPaperIndex(assignedIndex);
                    }
                    else
                    {
                        Debug.LogError("[Spawner] Paper Prefab is missing the 'Paper' script component!");
                    }
                }
                else
                {
                    Debug.LogError("[Spawner] Paper Prefab is missing a NetworkObject!");
                }
            }
            else
            {
                Debug.LogWarning($"[Spawner] Paper {i} failed to find a NavMesh point.");
            }
        }

        Debug.Log("[Spawner] SpawnItems process completed successfully.");

        for (int i = 0; i < medkitCount; i++)
        {
            Vector3 randomNavPoint = GetRandomPointOnNavMesh();

            if (randomNavPoint != Vector3.zero)
            {
                GameObject spawnedItem = Instantiate(medkitPrefab, randomNavPoint + Vector3.up * 0.4f, Quaternion.identity);

                NetworkObject netObj = spawnedItem.GetComponent<NetworkObject>();
                if (netObj != null)
                {
                    netObj.Spawn(true);
                }
                else
                {
                    Debug.LogError($"[Spawner] CRITICAL: Item Prefab {medkitPrefab.name} is missing a NetworkObject!");
                }
            }
            else
            {
                Debug.LogWarning($"[Spawner] Medkit {i} failed to find a NavMesh point.");
            }
        }
    }

    private Vector3 GetRandomPointOnNavMesh()
    {
        GameObject sp = Spawnpoints[Random.Range(0, Spawnpoints.Count)];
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

    public Vector3 GetRandomPointOnNavMesh(float spawnRadius, int maxAttempt)
    {
        GameObject sp = Spawnpoints[Random.Range(0, Spawnpoints.Count)];
        for (int i = 0; i < maxAttempt; i++)
        {
            Vector3 randomPoint = sp.transform.position + Random.insideUnitSphere * spawnRadius;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }

        Debug.LogWarning("cant find navmesh location - public itemSpawner");
        return Vector3.zero;
    }

    private List<int> GenerateRandomUniqueList(int lb, int ub, int count) {
        List<int> generatedList = new List<int>();
        while (generatedList.Count < count)
        {
            int random = Random.Range(lb, ub + 1);
            if (generatedList.Count == 0 || !generatedList.Contains(random))
                generatedList.Add(random);
        }
        return generatedList;
    }

    private List<int> GenerateRandomUniqueList(List<int> list, int count) {
        List<int> generatedList = new List<int>();
        int len = list.Count;
        while (generatedList.Count < count)
        {
            int random = list[Random.Range(0, len)];
            if (generatedList.Count == 0 || !generatedList.Contains(random))
                generatedList.Add(random);
        }
        return generatedList;
    }
}