using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : NetworkBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] float PICKUP_RANGE, RAY_RADIUS;
    [SerializeField] NetworkObject PlayerNetworkObject;

    private Exorcist exorcist;
    private Entity entity;
    private EntityManager entityManager;
    private ExorcistInventory inventory;
    private Camera cam;
    private RaycastHit hit;

    private void Start()
    {
        if (!IsOwner) return;

        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        entity = entityManager.CreateEntity(typeof(Exorcist));
        exorcist = entityManager.GetComponentData<Exorcist>(entity);
        cam = Camera.main;
        inventory = GetComponent<ExorcistInventory>();
    }

    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (ctx.started)
        {
            Debug.Log("triggered");
            if (Physics.SphereCast(cam.transform.position, RAY_RADIUS, cam.transform.forward, out hit, PICKUP_RANGE, pickupLayer))
            //if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, PICKUP_PICKUP_RANGE, pickupLayer))
            {

                Debug.Log("detected");
                //Item item = hit.collider.GetComponent<Item>();
                NetworkObject netObj = hit.collider.GetComponent<NetworkObject>();
                PickupItemServerRpc(netObj.NetworkObjectId);
            }
        }
    }

    [ServerRpc]
    public void PickupItemServerRpc(ulong netObjId)
    {   
        Debug.Log("rpc trigger");
        NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[netObjId];
        Item item = netObj.GetComponent<Item>();
        if (item != null)
        {
            bool success = inventory.HoldItem(item);
            if (success)
            {
                item.OnPickedUp(PlayerNetworkObject);
                exorcist.IsHoldingItem = true;
                exorcist.IsSprinting = false;
                entityManager.SetComponentData(entity, exorcist);
        }
                    
            Debug.Log("actual detection");
        }
    }

    public void ThrowItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (ctx.started)
        {
            Item item = inventory.GetHeldItem();
            Debug.Log("to throw " + item + inventory.Torch + (item == inventory.Torch));
            if (item != null && item != inventory.Torch)
            {
                if (item == inventory.Torch) Debug.Log("throw torch");
                else Debug.Log("throw item");
                inventory.RemoveHeldItem();
                item.OnThrown(PlayerNetworkObject);
                //exorcist.SetHoldingItem(false);
                exorcist.IsHoldingItem = false;
                entityManager.SetComponentData(entity, exorcist);
            }
        }
    }
}
