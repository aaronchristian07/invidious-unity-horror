using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class Paper : NetworkBehaviour, IInteractable
{
    [SerializeField] private float autoCloseDistance = 5f;

    private Transform _localPlayerTransform;
    private bool _isUIOpen = false;
    
    private NetworkVariable<int> _itemIndex = new NetworkVariable<int>(-1);
    private NetworkVariable<int> _ghostIndex = new NetworkVariable<int>(-1);
    
    private ItemSpawner spawner;
    private GameManager gameManager;
    private ClueManager clueManager;
    
    public void SetPaperIndex(int itemIndex, int ghostIndex)
    {
        if (IsServer)
        {
            _itemIndex.Value = itemIndex;
            _ghostIndex.Value = ghostIndex;
        }
    }

    private void Awake()
    {
        spawner = FindFirstObjectByType<ItemSpawner>();
        if (spawner == null) Debug.LogWarning("[Paper] spawner null on awake");

        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null) Debug.LogWarning("[Paper] gameManager null on awake");

        clueManager = FindFirstObjectByType<ClueManager>();
        if (clueManager == null) Debug.LogWarning("[Paper] clueManager null on awake");
    }

    private void Update()
    {
        if (_isUIOpen && _localPlayerTransform != null)
        {
            float dist = Vector3.Distance(transform.position, _localPlayerTransform.position);
            if (dist > autoCloseDistance)
            {
                _isUIOpen = false;
                clueManager.TogglePaper(false);
            }
        }
    }
    
    public void TogglePaper()
    {
        _isUIOpen = !_isUIOpen;

        clueManager.TogglePaper(_isUIOpen);

        if (_isUIOpen)
        {
            DisplayRitualInfo();
            _localPlayerTransform = NetworkManager.Singleton.LocalClient.PlayerObject.transform;
        }
    }

    private void DisplayRitualInfo()
    {
        int itemId = _itemIndex.Value;
        int ghostId = _ghostIndex.Value;

        if (ghostId < 0 || itemId < 0)
        {
            clueManager.ShowClueInfo("Blank Paper", "The ink has faded...");
            return;
        }

        List<string> itemNames = new List<string>(spawner.BanishmentItems.Keys);
        List<string> ghostNames = new List<string>(gameManager.GhostAliases.Keys);

        if (itemId < itemNames.Count && ghostId < ghostNames.Count)
        {
            string ghostName = ghostNames[ghostId];
            string ghostAlias = gameManager.GhostAliases[ghostName];

            string itemName = itemNames[itemId];
            string itemDescription = spawner.BanishmentItems[itemName];

            clueManager.ShowClueInfo(ghostAlias, itemDescription);

            Debug.Log($"[RitualPaper] Displaying clue for: {ghostAlias} {itemName}");
        }
    }
}
