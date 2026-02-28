using Unity.Cinemachine;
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
    [SerializeField] private CinemachineCamera cam;
    private RaycastHit hit;

    void Start()
    {
        inventory = GetComponent<ExorcistInventory>();
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        entity = entityManager.CreateEntity(typeof(Exorcist));

        if (!IsOwner) return;
        exorcist = entityManager.GetComponentData<Exorcist>(entity);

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
            Debug.Log("item: " + item.ToString());
            Debug.Log(inventory.ToString());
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
        if (!IsOwner || !ctx.started) return;

        ThrowItemServerRpc();
    }

    [ServerRpc]
    private void ThrowItemServerRpc()
    {
        Item item = inventory.GetHeldItem();

        if (item != null && item != inventory.Torch)
        {
            inventory.RemoveHeldItem();
            item.OnThrown(PlayerNetworkObject);
            exorcist.IsHoldingItem = false;
            entityManager.SetComponentData(entity, exorcist);
        }
    }
}
