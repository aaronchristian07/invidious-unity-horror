using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class ExorcistInventory : NetworkBehaviour
{
    private NetworkVariable<Inventory> NetworkInventory = new NetworkVariable<Inventory>(
        default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server
    );
    protected Inventory inventory;
    public bool IsHoldingTorch;

    private EntityManager _entityManager;
    private Entity _entity;
    private Swimmer _swimmer;
    private Climber _climber;

    private ExorcistController _exoController;
    [SerializeField] public GameObject Torch;
    [SerializeField] Transform HandHoldItem;

    public Item GetHeldItemComponent()
    {
        try
        {
            return NetworkManager.SpawnManager.SpawnedObjects[inventory.Slot0].GetComponent<Item>();
        }
        catch
        {
            return null;
        }
    }

    public void SetEmptyHand()
    {
        inventory.Slot0 = 0;
        inventory.Occupied0 = false;
        UpdateStatesRpc(false);
    }

    void Awake()
    {
        _exoController = GetComponent<ExorcistController>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    public override void OnNetworkSpawn()
    {
        NetworkInventory.OnValueChanged += (oldInventory, newInventory) =>
        {
            inventory = newInventory;
        };
    }

    private void Start()
    {
        IsHoldingTorch = false;
    }

    private void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        ReadData();
    }

    private void InitializePlayerLink()
    {
        //var query = _entityManager.CreateEntityQuery(typeof(Swimmer));
        //var query1 = _entityManager.CreateEntityQuery(typeof(Climber));
        //if (query.CalculateEntityCount() > 0 || query.CalculateEntityCount() > 0)
        //{
        //    _entity = query.GetSingletonEntity();
        //}
        
        _entity = _exoController.PlayerEntity;
    }

    void ReadData()
    {
        _swimmer = default;
        _climber = default;

        if (_entityManager.HasComponent<Swimmer>(_entity))
        {
            _swimmer = _entityManager.GetComponentData<Swimmer>(_entity);
        }

        if (_entityManager.HasComponent<Climber>(_entity))
        {
            _climber = _entityManager.GetComponentData<Climber>(_entity);
        }
    }

    public bool HoldItem(ulong itemNetObjId)
    {
        if (!inventory.Occupied0 && !_swimmer.IsSwimming && !_climber.IsClimbing)
        {
            EditInventory(itemNetObjId, 0, true);
            return true;
        }
        return false;
    }

    public bool RemoveHeldItem()
    {
        if (inventory.Occupied0)
        {
            EditInventory(0, 0, false);
            return true;
        }
        return false;
    }

    public ulong GetHeldItem()
    {
        return inventory.Slot0;
    }
    
    public void SelectInventorySlot(int slotIndex)
    {
        bool selectedSlotOccupied;
        if (slotIndex == 1) selectedSlotOccupied = inventory.Occupied1;
        else selectedSlotOccupied = inventory.Occupied2;

        // take item from inventory
        if (!inventory.Occupied0)
        {
            if (!selectedSlotOccupied) return;

            ulong selectedItemNetObjId;
            if (slotIndex == 1) selectedItemNetObjId = inventory.Slot1;
            else selectedItemNetObjId = inventory.Slot2;

            bool success = HoldItem(selectedItemNetObjId);
            if (success)
            {
                EditInventory(0, slotIndex, false);

                NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[selectedItemNetObjId];
                Item itemInInventory = netObj.GetComponent<Item>();
                itemInInventory.OnTakenFromInventory();

                UpdateStatesRpc(true);
            }
        }

        // place item into inventory
        else
        {
            // if slot is occupied
            if (selectedSlotOccupied) return;

            ulong itemToKeepNetObjId = inventory.Slot0;
            Debug.Log("place " + itemToKeepNetObjId + " into " + slotIndex);
            
            EditInventory(itemToKeepNetObjId, slotIndex, true);
            
            bool success = RemoveHeldItem();
            if (success)
            {
                NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemToKeepNetObjId];
                Item heldItem = netObj.GetComponent<Item>();
                heldItem.OnKeptInInventory();
                UpdateStatesRpc(false);
            }
        }
    }

    public void EditInventory(ulong itemNetObjId, int slotIndex, bool occupied)
    {
        if (slotIndex == 0)
        {
            inventory.Slot0 = itemNetObjId;
            inventory.Occupied0 = occupied;
        }
            
        if (slotIndex == 1)
        {
            inventory.Slot1 = itemNetObjId;
            inventory.Occupied1 = occupied;
        }

        if (slotIndex == 2)
        {
            inventory.Slot2 = itemNetObjId;
            inventory.Occupied2 = occupied;
        }

        if (IsServer)
        {
            NetworkInventory.Value = inventory;
        }
        else
        {
            EditInventoryServerRpc(inventory);
        }
    }

    [ServerRpc]
    private void EditInventoryServerRpc(Inventory newInventory)
    {
        NetworkInventory.Value = newInventory;
    }

    public void HoldTorch()
    {
        if (inventory.Occupied0 && !_swimmer.IsSwimming && !_climber.IsClimbing) return;
        HoldTorchRpc();
    }

    [Rpc(SendTo.Everyone)]
    public void HoldTorchRpc()
    {
        Torch.gameObject.SetActive(true);
        IsHoldingTorch = true;
        inventory.Occupied0 = true;
    }

    public void RemoveTorch()
    {
        if (IsHoldingTorch)
        {
            RemoveTorchRpc();
        }
    }

    [Rpc(SendTo.Everyone)]
    public void RemoveTorchRpc()
    {
        Torch.gameObject.SetActive(false);
        IsHoldingTorch = false;
        inventory.Occupied0 = false;
    }

    public bool GetSlotOccupied(int slotIndex)
    {
        if (slotIndex == 0)
            return inventory.Occupied0;
        if (slotIndex == 1)
            return inventory.Occupied1;
        if (slotIndex == 2)
            return inventory.Occupied2;
        else return false;
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdateStatesRpc(bool value)
    {
        _exoController.SetHoldingItem(value);
    }

    private void printInventory()  // testing
    {
        Debug.Log(inventory.Slot0 + ", " + inventory.Slot1 + ", " + inventory.Slot2);
        Debug.Log(inventory.Occupied0 + ", " + inventory.Occupied1 + ", " + inventory.Occupied2);
    }

}
