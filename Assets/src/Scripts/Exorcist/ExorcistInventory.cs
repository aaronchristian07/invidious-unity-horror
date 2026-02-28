using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInventory : NetworkBehaviour
{
    private List<Item> inventory;
    private ExorcistController controller;
    [SerializeField] public Item Torch;
    [SerializeField] Transform HandHoldItem;

    void Start()
    {
        if (!IsOwner) return;

        inventory = new List<Item> { null, null, null };
        controller = GetComponent<ExorcistController>();
        //Torch.OnPickedUp(HandHoldItem);
        //Torch.OnKeptInInventory();
    }

    public bool HoldItem(Item item)
    {
        if (inventory[0] == null)
        {
            inventory[0] = item;
            controller.SetHoldingItem(true);
            return true;
        }

        return false;
    }

    public void RemoveHeldItem()
    {
        if (inventory[0] != null)
        {
            if (inventory[0] == Torch) Torch.OnKeptInInventory();
            inventory[0] = null;
            controller.SetHoldingItem(false);
        }
    }

    public Item GetHeldItem()
    {
        return inventory[0];
    }
    
    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (!ctx.started || inventory[0] == Torch) return;

        int slotIndex = (int) ctx.ReadValue<float>();
        Debug.Log("slot index " + slotIndex);

        // take item from inventory
        if (inventory[0] == null)
        {
            if (inventory[slotIndex] == null) return;

            Item itemInInventory = inventory[slotIndex];
            HoldItem(itemInInventory);
            inventory[slotIndex] = null;
            itemInInventory.OnTakenFromInventory();
        }

        // place item into inventory
        else
        {   
            // if slot is occupied
            if (inventory[slotIndex] != null) return;

            Item heldItem = inventory[0];
            inventory[slotIndex] = heldItem;
            RemoveHeldItem();

            heldItem.OnKeptInInventory();
        }
    }

    public void ToggleTorch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (ctx.started)
        {
            //Debug.Log("toggle torch");
            //Debug.Log("inven0 " + inventory[0]);
            //Debug.Log("torch " + Torch);
            if (inventory[0] == Torch)
            {
                Debug.Log("remove torch");
                RemoveHeldItem();
            }
            else if (inventory[0] == null)
            {
                Debug.Log("hold torch");
                HoldItem(Torch);
                //Torch.OnPickedUp(HandHoldItem);
                Torch.OnTakenFromInventory();
            }
        }
    }
}
