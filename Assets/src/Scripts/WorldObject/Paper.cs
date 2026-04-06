using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class Paper : NetworkBehaviour, IInteractable
{
    [SerializeField] private float autoCloseDistance = 5f;

    private Transform _localPlayerTransform;
    private bool _isUIOpen = false;
    
    private NetworkVariable<int> _itemIndex = new NetworkVariable<int>(-1);
    private ItemSpawner spawner;
    public void SetPaperIndex(int index)
    {
        if (IsServer) _itemIndex.Value = index;
    }
    
    private void Awake()
    {
        spawner = FindFirstObjectByType<ItemSpawner>();
        if (spawner == null) Debug.LogWarning("[Paper] spawner null on awake");
    }

    private void Update()
    {
        if (_isUIOpen && _localPlayerTransform != null)
        {
            float dist = Vector3.Distance(transform.position, _localPlayerTransform.position);
            if (dist > autoCloseDistance)
            {
                _isUIOpen = false;
                ClueManager.Instance.TogglePaper(false);
            }
        }
    }
    
    public void TogglePaper()
    {
        _isUIOpen = !_isUIOpen;

        ClueManager.Instance.TogglePaper(_isUIOpen);

        if (_isUIOpen)
        {
            DisplayRitualInfo();
            _localPlayerTransform = NetworkManager.Singleton.LocalClient.PlayerObject.transform;
        }
    }

    private void DisplayRitualInfo()
    {
        int id = _itemIndex.Value;
        if (id < 0)
        {
            ClueManager.Instance.ShowClueInfo("Blank Paper", "The ink has faded...");
            return;
        }

        List<string> itemNames = new List<string>(spawner.banishmentItems.Keys);

        if (id < itemNames.Count)
        {
            string itemName = itemNames[id];
            string itemDescription = spawner.banishmentItems[itemName];

            ClueManager.Instance.ShowClueInfo(itemName, itemDescription);

            Debug.Log($"[RitualPaper] Displaying clue for: {itemName}");
        }
    }
}
