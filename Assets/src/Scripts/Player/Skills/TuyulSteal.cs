using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class TuyulSteal : NetworkBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] NetworkObject PlayerNetworkObject;

    [SerializeField] private TuyulController _tuyulController;
    private ExorcistInventory _inventory;

    private EntityManager _entityManager;
    private Entity _playerEntity;
    //private Tuyul _tuyul;
    
    [SerializeField] private List<ExorcistController> exorcists;
    [SerializeField] private List<Item> items;
    private ulong _heldItemNetObjId;

    public bool CanTakeItem => items.Count > 0;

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
        if (_playerEntity == Entity.Null)
        {
            InitializePlayerLink();
            if (_playerEntity == Entity.Null) return;
        }
    }

    private void InitializePlayerLink()
    {
        _playerEntity = _tuyulController.PlayerEntity;
    }


    //void ReadData()
    //{
    //    if (_entity == Entity.Null || !_entityManager.Exists(_entity)) return;

    //    _tuyul = _entityManager.GetComponentData<Tuyul>(_entity);
    //}

    private void OnTriggerEnter(Collider other)
    {
        //if (other.TryGetComponent(out Item item))
        //{
        //    if (item != null && !items.Contains(item))
        //    {
        //        items.Add(item);
        //        Debug.Log("[tuyulsteal] added item");
        //    }
        //}
        if (other.TryGetComponent(out ExorcistController exorcist))
        {
            ExorcistInventory inventory = exorcist.GetComponent<ExorcistInventory>();
            if (inventory != null && exorcist.IsHoldingItem)
            {
                Item item = inventory.GetHeldItemComponent();
                if (item != null && !items.Contains(item))
                {
                    exorcists.Add(exorcist);
                    items.Add(item);

                    Debug.Log("[tuyulsteal] added indexes at: " + exorcists.IndexOf(exorcist) + " & " + items.IndexOf(item));
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //if (other.TryGetComponent(out Item item))
        //{
        //    if (item != null && items.Contains(item))
        //    {
        //        int index = items.IndexOf(item);
        //        Debug.Log("[tuyulsteal] item index: " + index);
        //        exorcists.RemoveAt(index);
        //        items.Remove(item);
        //        Debug.Log("[tuyulsteal] item left");
        //    }
        //}
        //else
        //{
        //    Debug.Log("[tuyulsteal] objexct left, but not an item");
        //}
        if (other.TryGetComponent(out ExorcistController exorcist))
        {
            if (exorcist != null && exorcists.Contains(exorcist))
            {
                int index = exorcists.IndexOf(exorcist);
                Debug.Log("[tuyulsteal] exorcist index: " + index);
                if (index < items.Count &&  items[index] != null && index >= 0)
                    items.RemoveAt(index);

                Debug.Log("[tuyulsteal] removed at index " + index);
                Debug.Log("[tuyulsteal] item left");
            }
        }
        else
        {
            Debug.Log("[tuyulsteal] objexct left, but not an exoricst");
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

        Tuyul tuyul = _entityManager.GetComponentData<Tuyul>(_playerEntity);
        if (items.Count > 0 && !tuyul.IsHoldingItem)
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
        if (item != null && item.IsHeld)
        {
            Debug.Log("[tuyulsteal] attempt pick up " + item.gameObject.name);
            //bool success = _inventory.HoldItem(netObjId);
            //if (success)
            //{
            //    item.OnPickedUp(PlayerNetworkObject);
            //    UpdateStatesRpc(true);
            //    Debug.Log("[tuyulsteal] success pick up " + item.gameObject.name);
            //}
            
            _heldItemNetObjId = netObjId;
            item.OnPickedUp(PlayerNetworkObject);
            UpdateStatesRpc(true);

            //_tuyulController.SetHoldingItem(true);
            //Tuyul tuyul = _entityManager.GetComponentData<Tuyul>(_playerEntity);
            //tuyul.IsHoldingItem = true;
            //tuyul.TimeHeld = 0f;
            //_entityManager.SetComponentData(_playerEntity, tuyul);

            int index = items.IndexOf(item);

            if (index < items.Count && items[index] != null && index >= 0)
            {
                ExorcistController exorcist = exorcists[index];
                exorcist.SetHoldingItemServerRpc(false);
                if (exorcist.TryGetComponent(out ExorcistInventory inventory))
                    inventory.RemoveHeldItem();
            }
            Debug.Log("[tuyulsteal] pickup at index: " + index);

            Debug.Log("[tuyulsteal] success pick up " + item.gameObject.name);
        }
        else
        {
            Debug.Log("[tuyulsteal] failed to steal. item state " + item.IsHeld);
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

    //[ServerRpc]
    //private void ThrowItemServerRpc()
    //{
    //    ulong itemNetObjId = _inventory.GetHeldItem();

    //    //if (itemNetObjId != 0 && itemNetObjId != _inventory.Torch.NetworkObjectId)
    //    if (itemNetObjId != 0 && !_inventory.IsHoldingTorch)
    //    {
    //        bool success = _inventory.RemoveHeldItem();
    //        Debug.Log("attempt throw " + itemNetObjId.ToString());

    //        if (success)
    //        {
    //            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemNetObjId];
    //            Item item = netObj.GetComponent<Item>();
    //            Debug.Log("success throw " + item.gameObject.name + itemNetObjId.ToString());
    //            item.OnThrown();
    //            //UpdateStatesRpc(false);
    //            _tuyulController.SetHoldingItem(false);
    //        }
    //    }
    //}
    [ServerRpc]
    private void ThrowItemServerRpc()
    {
        if (_heldItemNetObjId != 0)
        {
            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[_heldItemNetObjId];
            Item item = netObj.GetComponent<Item>();
        
            item.OnThrown();
        
            UpdateStatesRpc(false);
            _heldItemNetObjId = 0;
            
            Debug.Log("[tuyulsteal] success throw " + item.gameObject.name);
        }
    }


    //[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    //[ClientRpc]
    [Rpc(SendTo.Owner)]
    private void UpdateStatesRpc(bool value)
    {
        //_tuyulController.SetHoldingItem(value);
        if (IsOwner)
        {
            Debug.Log("[tuyulsteal] owner setcomponentdata");
            _tuyulController.SetHoldingItem(true);
            Tuyul tuyul = _entityManager.GetComponentData<Tuyul>(_playerEntity);
            tuyul.IsHoldingItem = true;
            tuyul.TimeHeld = 0f;
            _entityManager.SetComponentData(_playerEntity, tuyul);
        }
    }
}
