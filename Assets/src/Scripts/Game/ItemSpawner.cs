using Unity.Netcode;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] GameObject ItemPrefab;

    public enum BanishmentItem
    {
        bamboo,
        //kelorLeaf,
        //bananaLeaf,
        //ironChain,
        //salt,
        //garlic,
        //scissors,
        //fish,
        //needle,
        //marble,
        knife
    }


    private int numberOfItems;

    private void Start()
    {
        numberOfItems = Random.Range(5, 10);
    }

    public void SpawnItems()
    {
        Debug.Log("start spawm");
        for (int i = 0; i < numberOfItems; i++)
        {
            Vector3 randomSpawnPosition = new Vector3(Random.Range(6, 8), Random.Range(5, 7), Random.Range(49, 51));
            GameObject spawnedItemTransform = Instantiate(ItemPrefab, randomSpawnPosition, Quaternion.identity);
            spawnedItemTransform.GetComponent<NetworkObject>().Spawn(true);

            Debug.Log("spawned " + i);
        }
    }
}
