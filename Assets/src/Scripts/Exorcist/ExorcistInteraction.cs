using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : NetworkBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] float PICKUP_RANGE, RAY_RADIUS;
    [SerializeField] NetworkObject PlayerNetworkObject;

    private ExorcistInventory inventory;
    [SerializeField] private CinemachineCamera cam;
    //private ExorcistController controller;
    private RaycastHit hit;

    void Start()
    {
        inventory = GetComponent<ExorcistInventory>();
        //controller = GetComponent<ExorcistController>();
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
            bool success = inventory.HoldItem(netObjId);
            if (success)
            {
                item.OnPickedUp(PlayerNetworkObject);
                //controller.SetHoldingItem(true);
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
        ulong itemNetObjId = inventory.GetHeldItem();

        if (itemNetObjId != 0 && itemNetObjId != inventory.Torch.NetworkObjectId)
        {
            inventory.RemoveHeldItem();


            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemNetObjId];
            Item item = netObj.GetComponent<Item>();
            item.OnThrown(PlayerNetworkObject);
            //controller.SetHoldingItem(false);
        }
    }
}
