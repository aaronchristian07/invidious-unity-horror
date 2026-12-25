using Unity.Netcode;
using UnityEngine;

public class Plate : NetworkBehaviour, IInteractable
{
    [SerializeField] private NetworkVariable<ulong> _heldItemNetObjId = new NetworkVariable<ulong>(ulong.MaxValue);

    public bool IsFilled => _heldItemNetObjId.Value != ulong.MaxValue;

    public Item GetHeldItem()
    {
        if (!IsFilled) return null;
        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(_heldItemNetObjId.Value, out NetworkObject netObj))
        {
            return netObj.GetComponent<Item>();
        }
        return null;
    }

    public void Interact(ExorcistController exorcist, ExorcistInventory inventory)
    {
        bool isHoldingItem = exorcist.IsHoldingItem;

        if (isHoldingItem && !IsFilled)
        {
            ulong heldItemId = inventory.GetHeldItem();

            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(heldItemId, out NetworkObject heldItemObj))
            {
                if (heldItemObj.GetComponent<Medkit>())
                {
                    Debug.LogWarning("[Plate] cannot place medkit");
                    return;
                }
                else
                {
                    PlaceItemServerRpc(heldItemId, exorcist.GetComponent<NetworkObject>().NetworkObjectId);
                }
            }
        }
        else if (!isHoldingItem && IsFilled)
        {
            TakeItemServerRpc(exorcist.GetComponent<NetworkObject>().NetworkObjectId);
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlaceItemServerRpc(ulong itemNetObjId, ulong exorcistNetObjId)
    {
        if (IsFilled) return;
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out NetworkObject itemNetObj)) return;

        Item item = itemNetObj.GetComponent<Item>();
        if (item == null) return;

        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(exorcistNetObjId, out NetworkObject exorcistNetObj))
        {
            ExorcistInventory inventory = exorcistNetObj.GetComponent<ExorcistInventory>();
            inventory.RemoveHeldItem();

            ExorcistController exorcist = exorcistNetObj.GetComponent<ExorcistController>();
            exorcist.SetHoldingItem(false);
        }

        _heldItemNetObjId.Value = itemNetObjId;
        Debug.Log("[plate] placed item. curr id: " + _heldItemNetObjId.Value + " " + IsFilled);

        itemNetObj.transform.SetParent(transform);
        itemNetObj.transform.localPosition = Vector3.zero + Vector3.up * 0.25f;
        itemNetObj.transform.localRotation = Quaternion.identity;
        
        item.SyncPhysics(true);
        item.SetIsHeldServerRpc(false);
        item.SetIsOnPlateServerRpc(true);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void TakeItemServerRpc(ulong exorcistNetObjId)
    {
        if (!IsFilled) return;
        ulong itemNetObjId = _heldItemNetObjId.Value;

        _heldItemNetObjId.Value = ulong.MaxValue;
        Debug.Log("[plate] taken item. curr id: " + _heldItemNetObjId.Value + " " + IsFilled);

        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(
            exorcistNetObjId, out NetworkObject exorcistNetObj))
        {
            ExorcistInventory inventory = exorcistNetObj.GetComponent<ExorcistInventory>();
            inventory.HoldItem(itemNetObjId);

            ExorcistController exorcist = exorcistNetObj.GetComponent<ExorcistController>();
            exorcist.SetHoldingItem(true);

            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out NetworkObject itemNetObj)) return;
            
            Item item = itemNetObj.GetComponent<Item>();
            item.OnPickedUp(exorcistNetObj);

            FindFirstObjectByType<RitualManager>().CheckPlates();
        }
    }
    public void DisturbItem()
    {
        //if (!IsServer || !IsFilled) return;
        Debug.Log($"[plate] received distrub req {_heldItemNetObjId.Value} {IsFilled}");
        if (!IsFilled) return;
        Debug.Log("[plate] sending server req");
        DisturbItemServerRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void DisturbItemServerRpc()
    {
        Debug.Log("[plate] server received distrub req");
        if (!IsFilled) return;
        ulong itemNetObjId = _heldItemNetObjId.Value;
        _heldItemNetObjId.Value = ulong.MaxValue;

        Debug.Log("[plate] is filled");
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out NetworkObject itemNetObj)) return;

        Debug.Log("[plate] found net obj of item");
        itemNetObj.transform.SetParent(null);
        Item item = itemNetObj.GetComponent<Item>();
        item.SyncPhysics(false);
        item.SetIsOnPlateServerRpc(false);

        Debug.Log("[Plate] sending on plate disturb");
        FindFirstObjectByType<RitualManager>().CheckPlates();
    }

}
