using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInventory : NetworkBehaviour
{
    private NetworkVariable<Inventory> NetworkInventory = new NetworkVariable<Inventory>(
        default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server
    );
    private Inventory inventory;
    
    private EntityManager _entityManager;
    private Entity _entity;
    private Swimmer _swimmer;
    private Climber _climber;

    private ExorcistController _exoController;
    [SerializeField] public Item Torch;
    [SerializeField] Transform HandHoldItem;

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
            _exoController.SetHoldingItem(true);
            return true;
        }

        return false;
    }

    public void RemoveHeldItem()
    {
        if (inventory.Occupied0)
        {
            if (IsHoldingTorch) Torch.OnKeptInInventory();
            EditInventory(0, 0, false);
            _exoController.SetHoldingItem(false);
        }
    }

    public ulong GetHeldItem()
    {
        return inventory.Slot0;
    }
    
    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (!ctx.started || IsHoldingTorch) return;

        int slotIndex = (int) ctx.ReadValue<float>();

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
            EditInventory(0, slotIndex, false);

            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[selectedItemNetObjId];
            Item itemInInventory = netObj.GetComponent<Item>();
            itemInInventory.OnTakenFromInventory();
        }

        // place item into inventory
        else
        {
            // if slot is occupied
            if (selectedSlotOccupied) return;

            ulong itemToKeepNetObjId = inventory.Slot0;
            Debug.Log("place " + itemToKeepNetObjId + " into " + slotIndex);
            
            EditInventory(itemToKeepNetObjId, slotIndex, true);
            RemoveHeldItem();

            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemToKeepNetObjId];
            Item heldItem = netObj.GetComponent<Item>();
            heldItem.OnKeptInInventory();
        }
    }

    public void ToggleTorch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (ctx.started)
        {
            if (IsHoldingTorch)
            {
                Debug.Log("remove torch");
                RemoveHeldItem();
            }
            else if (!inventory.Occupied0)
            {
                Debug.Log("hold torch");
                bool success = HoldItem(Torch.NetworkObjectId);
                if (!success) return;
                Torch.OnTakenFromInventory();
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

    private bool IsHoldingTorch => inventory.Slot0 == Torch.NetworkObjectId && inventory.Occupied0;

    private void printInventory()  // testing
    {
        Debug.Log(inventory.Slot0 + ", " + inventory.Slot1 + ", " + inventory.Slot2);
        Debug.Log(inventory.Occupied0 + ", " + inventory.Occupied1 + ", " + inventory.Occupied2);
    }

}
