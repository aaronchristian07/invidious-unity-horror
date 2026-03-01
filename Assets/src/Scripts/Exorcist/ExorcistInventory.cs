using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInventory : NetworkBehaviour
{
    private NetworkVariable<Inventory> NetworkInventory = new NetworkVariable<Inventory>(
        default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server
    );
    private Inventory inventory;

    private ExorcistController controller;
    [SerializeField] public Item Torch;
    [SerializeField] Transform HandHoldItem;

    public struct Inventory : INetworkSerializeByMemcpy
    {
        public ulong Slot0;
        public ulong Slot1;
        public ulong Slot2;

        public bool Occupied0;
        public bool Occupied1;
        public bool Occupied2;
    }

    public override void OnNetworkSpawn()
    {
        NetworkInventory.OnValueChanged += (oldInventory, newInventory) =>
        {
            inventory = newInventory;
        };

        controller = GetComponent<ExorcistController>();
    }

    void Start()
    {
        Debug.Log(Torch.NetworkObjectId);
    }

    public bool HoldItem(ulong itemNetObjId)
    {
        if (!inventory.Occupied0)
        {
            EditInventory(itemNetObjId, 0, true);
            controller.SetStates(holdingItem: true);
            Debug.Log("hold true");
            return true;
        }

        Debug.Log("hold false");
        return false;
    }

    public void RemoveHeldItem()
    {
        if (inventory.Occupied0)
        {
            Debug.Log("remove item");

            if (isHoldingTorch()) Torch.OnKeptInInventory();
            EditInventory(0, 0, false);
            controller.SetStates(holdingItem: false);
        }
    }

    public ulong GetHeldItem()
    {
        return inventory.Slot0;
    }
    
    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (!inventory.Occupied0) Debug.Log("select inventory[0] empty");
        if (!ctx.started || isHoldingTorch()) return;

        int slotIndex = (int) ctx.ReadValue<float>();
        Debug.Log("slot index " + slotIndex);

        bool selectedSlotOccupied;
        if (slotIndex == 1) selectedSlotOccupied = inventory.Occupied1;
        else selectedSlotOccupied = inventory.Occupied2;


        // take item from inventory
        if (!inventory.Occupied0)
        {
            if (!selectedSlotOccupied) return;
            Debug.Log("store in " + slotIndex);

            ulong selectedItemNetObjId;
            if (slotIndex == 1) selectedItemNetObjId = inventory.Slot1;
            else selectedItemNetObjId = inventory.Slot2;

            HoldItem(selectedItemNetObjId);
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
            if (isHoldingTorch())
            {
                Debug.Log("remove torch");
                RemoveHeldItem();
            }
            else if (!inventory.Occupied0)
            {
                Debug.Log("hold torch");
                HoldItem(Torch.NetworkObjectId);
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

        Debug.Log("edit inventory  " + itemNetObjId + " " + slotIndex);

        if (IsServer)
        {
            NetworkInventory.Value = inventory;
        }
        else
        {
            EditInventoryServerRpc(inventory);
        }

        printInventory();
    }

    [ServerRpc]
    private void EditInventoryServerRpc(Inventory newInventory)
    {
        NetworkInventory.Value = newInventory;
    }

    private void printInventory()  // testing
    {
        Debug.Log(inventory.Slot0 + ", " + inventory.Slot1 + ", " + inventory.Slot2);
        Debug.Log(inventory.Occupied0 + ", " + inventory.Occupied1 + ", " + inventory.Occupied2);
    }

    private bool isHoldingTorch()
    {
        return inventory.Slot0 == Torch.NetworkObjectId && inventory.Occupied0;
    }
}
