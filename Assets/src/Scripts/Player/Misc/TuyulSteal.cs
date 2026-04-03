using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class TuyulSteal : NetworkBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] NetworkObject PlayerNetworkObject;

    [SerializeField] private TuyulController _tuyulController;

    private EntityManager _entityManager;
    private Entity _entity;
    private Tuyul _tuyul;
    private ExorcistInventory _inventory;

    [SerializeField] private List<Item> items;

    private void Awake()
    {
        _tuyulController = GetComponentInParent<TuyulController>();
        _inventory = GetComponentInParent<ExorcistInventory>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        if (_tuyulController == null) Debug.LogWarning("[tuyulinteraction] tuyul controller not found");

        items = new List<Item>();
    }

    void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        ReadData();
    }

    private void InitializePlayerLink()
    {
        //var query = _entityManager.CreateEntityQuery(
        //    typeof(UniversalMisc), typeof(Exorcist)
        //);
        //if (query.CalculateEntityCount() > 0)
        //{
        //    _entity = query.GetSingletonEntity();
        //}

        _entity = _tuyulController.PlayerEntity;
    }

    void ReadData()
    {
        if (_entity == Entity.Null || !_entityManager.Exists(_entity)) return;

        _tuyul = _entityManager.GetComponentData<Tuyul>(_entity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            if (item != null && !items.Contains(item))
            {
                items.Add(item);
                Debug.Log("[tuyulsteal] added item");
            }
        }
        //else
        //{
        //    Debug.Log("[tuyulsteal] item collided, but not an item");
        //}
        else if (other.TryGetComponent(out ExorcistController exorcist))
        {
            ExorcistInventory inventory = exorcist.GetComponent<ExorcistInventory>();
            if (inventory != null && exorcist.GetIsHoldingItem())
            {
                Item heldItem = inventory.GetHeldItemComponent();
                if (heldItem != null && !items.Contains(heldItem))
                {
                    items.Add(heldItem);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            if (item != null && items.Contains(item))
            {
                items.Remove(item);
                Debug.Log("[tuyulsteal] item left");
            }
        }
        else
        {
            Debug.Log("[tuyulsteal] objexct left, but not an item");
        }
    }
    
    public void PickupItem()
    {
        if (!IsOwner)
        {
            if (!IsOwner)
                Debug.Log("not owner cant pick up");
            return;
        }
        Debug.Log("[tuyulsteal] owner");
        if (items.Count > 0)
        {
            NetworkObject netObj = items[^1].GetComponent<NetworkObject>();
            PickupItemServerRpc(netObj.NetworkObjectId);
            Debug.Log("[tuyulsteal] detect");
        }
    }

    [ServerRpc]
    public void PickupItemServerRpc(ulong netObjId)
    {
        NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[netObjId];
        Item item = netObj.GetComponent<Item>();
        if (item != null && item.GetIsHeld())
        {
            Debug.Log("[tuyulsteal] attempt pick up " + item.gameObject.name);
            //bool success = _inventory.HoldItem(netObjId);
            //if (success)
            //{
            //    item.OnPickedUp(PlayerNetworkObject);
            //    UpdateStatesRpc(true);
            //    Debug.Log("[tuyulsteal] success pick up " + item.gameObject.name);
            //}
            
            item.OnPickedUp(PlayerNetworkObject);
            UpdateStatesRpc(true);
            Debug.Log("[tuyulsteal] success pick up " + item.gameObject.name);
        }
        else
        {
            Debug.Log("[tuyulsteal] failed to steal. item state " + item.GetIsHeld());
        }
    }

    //public void ThrowItem(InputAction.CallbackContext ctx)
    //{
    //    if (!IsOwner || !ctx.started)
    //    {
    //        if (!IsOwner)
    //            Debug.Log("Not owner. Can't throw");
    //        return;
    //    }
    //    ThrowItemServerRpc();
    //}

    public void ThrowItem() => ThrowItemServerRpc();

    [ServerRpc]
    private void ThrowItemServerRpc()
    {
        ulong itemNetObjId = _inventory.GetHeldItem();

        //if (itemNetObjId != 0 && itemNetObjId != _inventory.Torch.NetworkObjectId)
        if (itemNetObjId != 0 && !_inventory.IsHoldingTorch)
        {
            bool success = _inventory.RemoveHeldItem();
            Debug.Log("attempt throw " + itemNetObjId.ToString());

            if (success)
            {
                NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemNetObjId];
                Item item = netObj.GetComponent<Item>();
                Debug.Log("success throw " + item.gameObject.name + itemNetObjId.ToString());
                item.OnThrown();
                UpdateStatesRpc(false);
            }
        }
    }


    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdateStatesRpc(bool value)
    {
        _tuyulController.SetHoldingItem(value);
    }
}
