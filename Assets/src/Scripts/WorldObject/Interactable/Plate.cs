using Unity.Netcode;
using UnityEngine;

public class Plate : NetworkBehaviour, IInteractable
{
    private NetworkVariable<ulong> _heldItemNetObjId = new NetworkVariable<ulong>(ulong.MaxValue);

    public bool IsFilled => _heldItemNetObjId.Value != ulong.MaxValue;

    public Item GetHeldItem()
    {
        if (!IsFilled) return null;
        if (NetworkManager.SpawnManager.SpawnedObjects
            .TryGetValue(_heldItemNetObjId.Value, out NetworkObject netObj))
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
            PlaceItemServerRpc(heldItemId, exorcist.GetComponent<NetworkObject>().NetworkObjectId);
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

        AttachItemClientRpc(itemNetObjId);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void TakeItemServerRpc(ulong exorcistNetObjId)
    {
        if (!IsFilled) return;
        ulong itemNetObjId = _heldItemNetObjId.Value;

        _heldItemNetObjId.Value = ulong.MaxValue;

        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(
            exorcistNetObjId, out NetworkObject exorcistNetObj))
        {
            ExorcistInventory inventory = exorcistNetObj.GetComponent<ExorcistInventory>();
            inventory.HoldItem(itemNetObjId);

            ExorcistController exorcist = exorcistNetObj.GetComponent<ExorcistController>();
            exorcist.SetHoldingItem(true);
        }

        AttachItemToExorcistClientRpc(itemNetObjId, exorcistNetObjId);
    }

    [ClientRpc]
    private void AttachItemClientRpc(ulong itemNetObjId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(
            itemNetObjId, out NetworkObject itemNetObj)) return;

        itemNetObj.transform.SetParent(transform);
        itemNetObj.transform.localPosition = Vector3.zero;
        itemNetObj.transform.localRotation = Quaternion.identity;

        Item item = itemNetObj.GetComponent<Item>();
        item.SyncPhysics(true);
    }

    [ClientRpc]
    private void AttachItemToExorcistClientRpc(ulong itemNetObjId, ulong exorcistNetObjId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out NetworkObject itemNetObj)) return;
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(exorcistNetObjId, out NetworkObject exorcistNetObj)) return;

        itemNetObj.transform.SetParent(exorcistNetObj.transform);
        itemNetObj.transform.localPosition = Vector3.zero;
        itemNetObj.transform.localRotation = Quaternion.identity;

        Item item = itemNetObj.GetComponent<Item>();
        item.SyncPhysics(true);
    }

    public void DisturbItem()
    {
        if (!IsServer || !IsFilled) return;
        DisturbItemServerRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void DisturbItemServerRpc()
    {
        if (!IsFilled) return;
        ulong itemNetObjId = _heldItemNetObjId.Value;
        _heldItemNetObjId.Value = ulong.MaxValue;
        DetachItemClientRpc(itemNetObjId);
    }

    [ClientRpc]
    private void DetachItemClientRpc(ulong itemNetObjId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(
            itemNetObjId, out NetworkObject itemNetObj)) return;

        itemNetObj.transform.SetParent(null);
        Item item = itemNetObj.GetComponent<Item>();
        item.SyncPhysics(false);
    }
}
