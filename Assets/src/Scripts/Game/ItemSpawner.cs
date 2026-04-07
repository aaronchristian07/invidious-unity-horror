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

    public Dictionary<string, string> BanishmentItems = new Dictionary<string, string>()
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

    private List<string> realItemNames, keyList;
    private RitualManager ritualManager;
    private GameManager gameManager;

    private void Awake()
    {
        lobbySettings = FindFirstObjectByType<LobbySettings>();
        ritualManager = FindFirstObjectByType<RitualManager>();
        gameManager = FindFirstObjectByType<GameManager>();

        realItemNames = new List<string>();
        keyList = new List<string>(BanishmentItems.Keys);
    }
    
    //private int ghostCount => lobbySettings.GetGhostCount();
    private int ghostCount => gameManager.GhostIndexes.Count;

    public void SpawnItems()
    {
        if (!IsServer) return;

        variants = Random.Range(4, 7) + ghostCount;
        numberOfItems = variants + Random.Range(1 * ghostCount, variants);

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


                GameObject spawnedItem = Instantiate(prefabToSpawn, randomNavPoint + Vector3.up * 0.4f, Quaternion.identity);

                NetworkObject netObj = spawnedItem.GetComponent<NetworkObject>();
                if (netObj != null)
                {
                    netObj.Spawn(true);
                }
                else
                {
                    Debug.LogError($"[Spawner] {prefabToSpawn.name} missing NetworkObject");
                }
            }
            else
            {
                Debug.LogWarning($"[Spawner] Item {i} failed to find a NavMesh point.");
            }
        }

        for (int i = 0; i < ghostCount; i++)
        {
            Debug.Log($"[spawner] ghost index {i+1}/{ghostCount}: {gameManager.GhostIndexes[i]}");
        }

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

                        int selectedItemIndex = i % ritualListSize;
                        int assignedIndex = realBanishmentItemIndexes[selectedItemIndex];

                        int selectedGhostIndex = (selectedItemIndex <= 2) ? 0 : 1;
                        int ghostIndex = gameManager.GhostIndexes[selectedGhostIndex];

                        Debug.Log($"[Spawner] Paper {i} assigned Ritual Index: {assignedIndex} {ghostIndex}");
                        paperComponent.SetPaperIndex(assignedIndex, ghostIndex);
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

    public void SpawnRequiredItems()
    {
        GameObject ritualSite = GameObject.FindGameObjectWithTag("Ritual");
        for (int i = 0; i < realItemNames.Count; i++)
        {
            string itemKey = realItemNames[i];
            int itemIndex = keyList.IndexOf(itemKey);

            // spawn
            if (ritualSite != null)
            {
                Vector3 alternativeSpawn = new Vector3(
                    Random.Range(4.5f, 5.5f),
                    4.5f,
                    Random.Range(52.5f, 53.5f)
                );
                //GameObject spawnedItem = Instantiate(itemPrefabs[itemIndex], ritualSite.transform.position + Vector3.up * 0.4f, Quaternion.identity);
                GameObject spawnedItem = Instantiate(itemPrefabs[itemIndex], alternativeSpawn + Vector3.up * 0.4f, Quaternion.identity);
                NetworkObject netObj = spawnedItem.GetComponent<NetworkObject>();
                if (netObj != null)
                {
                    netObj.Spawn(true);
                    Debug.Log($"[Spawner] {itemPrefabs[itemIndex].name} spawned by cheat");
                }
            }
            else
            {
                Debug.LogWarning("[spawner] could not find ritual site");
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