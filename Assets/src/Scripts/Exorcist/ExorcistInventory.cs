using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInventory : MonoBehaviour
{
    List<Item> inventory;

    private void Awake()
    {
        inventory = new List<Item> { null, null, null };
    }

    public bool HoldItem(Item item)
    {
        if (inventory[0] == null)
        {
            inventory[0] = item;
            return true;
        }

        return false;
    }

    public void RemoveHeldItem()
    {
        if (inventory[0] != null)
        {
            inventory[0] = null;
        }
    }

    public Item GetHeldItem()
    {
        return inventory[0];
    }

    //public void keep(GameObject item)
    //{
    //    if (inventory[1] == null)
    //    {
    //        inventory[0] = item;
    //    }
    //}
    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!ctx.started) return;

        int slotIndex = (int) ctx.ReadValue<float>();
        Debug.Log("slot index " + slotIndex);

        // take item from inventory
        if (inventory[0] == null)
        {
            if (inventory[slotIndex] == null) return;

            Item itemInInventory = inventory[slotIndex];
            inventory[0] = itemInInventory;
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
            inventory[0] = null;

            heldItem.OnKeptInInventory();
        }

        //inventory.StoreHeldItem(slotIndex);
    }

}
