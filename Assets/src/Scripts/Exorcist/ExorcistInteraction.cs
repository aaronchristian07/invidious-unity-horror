using Unity.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : MonoBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] float PICKUP_RANGE, RAY_RADIUS;
    [SerializeField] Transform HandHoldItem;

    Exorcist exorcist;
    Entity entity;
    EntityManager entityManager;
    ExorcistInventory inventory;
    Camera cam;
    RaycastHit hit;

    private void Start()
    {
        //currentItem = null;
        //exorcist = GetComponent<ExorcistComponent>();
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        entity = entityManager.CreateEntity(typeof(Exorcist));
        exorcist = entityManager.GetComponentData<Exorcist>(entity);
        cam = Camera.main;
        inventory = GetComponent<ExorcistInventory>();
    }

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
                        //exorcist.SetHoldingItem(true);
                        //exorcist.SetSprinting(false);
                        exorcist.IsHoldingItem = true;
                        exorcist.IsSprinting = false;
                        entityManager.SetComponentData(entity, exorcist);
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
                //exorcist.SetHoldingItem(false);
                exorcist.IsHoldingItem = false;
                entityManager.SetComponentData(entity, exorcist);
            }
        }
    }

    

}
