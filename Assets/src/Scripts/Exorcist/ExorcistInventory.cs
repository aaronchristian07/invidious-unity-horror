using System.Collections.Generic;
using UnityEngine;

public class ExorcistInventory : MonoBehaviour
{
    List<Item> inventory = new List<Item> { null, null, null };

    //private void Awake()
    //{
    //    inventory = new List<Item> { null, null, null };
    //}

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
}
