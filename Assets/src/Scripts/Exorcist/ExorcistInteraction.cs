using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : MonoBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] float PICKUP_RANGE, RAY_RADIUS;
    [SerializeField] Transform HandHoldItem;

    Exorcist exorcist;
    ExorcistInventory inventory;
    Camera cam;
    RaycastHit hit;

    private void Start()
    {
        //currentItem = null;
        exorcist = GetComponent<Exorcist>();
        cam = Camera.main;
        inventory = GetComponent<ExorcistInventory>();
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    Debug.Log("found item");
    //    Item item = other.GetComponent<Item>();
    //    if (item != null)
    //    {
    //        currentItem = item;
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    Debug.Log("left item");
    //    Item item = other.GetComponent<Item>();
    //    if (item != null && item == currentItem)
    //    {
    //        currentItem = null;
    //    }
    //}

    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
            Debug.Log("triggered");
            if (Physics.SphereCast(cam.transform.position, RAY_RADIUS, cam.transform.forward, out hit, PICKUP_RANGE, pickupLayer))
            //if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, PICKUP_RANGE, pickupLayer))
            {
                Debug.Log("detected");
                Item item = hit.collider.GetComponent<Item>();
                Debug.Log("item " + item);
                if (item != null)
                {
                    //currentItem = item;
                    bool success = inventory.HoldItem(item);
                    if (success)
                    {
                        item.OnPickedUp(HandHoldItem);
                        exorcist.SetHoldingItem(true);
                        exorcist.SetSprinting(false);
                    }
                    
                    Debug.Log("actual detection");
                }
            }
        }
    public void ThrowItem(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            Item item = inventory.GetHeldItem();
            inventory.RemoveHeldItem();
            if (item != null)
            {
                item.OnThrown();
                exorcist.SetHoldingItem(false);
            }
        }
    }

    

}
