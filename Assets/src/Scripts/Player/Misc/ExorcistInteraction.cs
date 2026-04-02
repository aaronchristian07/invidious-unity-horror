using Unity.Cinemachine;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : NetworkBehaviour
{
    [SerializeField] LayerMask pickupLayer;
    [SerializeField] private float PICKUP_RANGE, RAY_RADIUS;
    [SerializeField] NetworkObject PlayerNetworkObject;

    private ExorcistController _exoController;

    private EntityManager _entityManager;
    private Entity _entity;
    //private UniversalMisc _misc;
    private Exorcist _exorcist;

    private ExorcistInventory _inventory;
    [SerializeField] private CinemachineCamera cam;
    private RaycastHit hit;

    private void Awake()
    {
        _exoController = GetComponent<ExorcistController>();
        _inventory = GetComponent<ExorcistInventory>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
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

        _entity = _exoController.PlayerEntity;
    }

    void ReadData()
    {
        if (_entity == Entity.Null || !_entityManager.Exists(_entity)) return;

        //_misc = _entityManager.GetComponentData<UniversalMisc>(_entity);
        _exorcist = _entityManager.GetComponentData<Exorcist>(_entity);
    }

    private int Health => _exoController.GetHealth;

    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || Health <= 1 || _exorcist.IsBeingHeld)
        {
            if (!IsOwner)
                Debug.Log("not owner cant pick up");
            return;
        }
        if (ctx.started)
        {
            if (Physics.SphereCast(cam.transform.position, RAY_RADIUS, cam.transform.forward, out hit, PICKUP_RANGE, pickupLayer))
            {
                NetworkObject netObj = hit.collider.GetComponent<NetworkObject>();
                PickupItemServerRpc(netObj.NetworkObjectId);
                Debug.Log("detect");
            }
        }
    }

    [ServerRpc]
    public void PickupItemServerRpc(ulong netObjId)
    {
        NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[netObjId];
        Item item = netObj.GetComponent<Item>();
        if (item != null)
        {
            //Debug.Log(_inventory.ToString());
            Debug.Log("attempt pick up " + item.gameObject.name);
            bool success = _inventory.HoldItem(netObjId);
            if (success)
            {
                item.OnPickedUp(PlayerNetworkObject);
                UpdateStatesRpc(true);
                Debug.Log("success pick up " + item.gameObject.name);
            }

            Debug.Log("actual detection");
        }
    }

    public void ThrowItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || !ctx.started || _exorcist.IsBeingHeld)
        {
            if (!IsOwner)
                Debug.Log("Not owner. Can't throw");
            return;
        }
        ThrowItemServerRpc();
    }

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
                item.OnThrown(PlayerNetworkObject);
                UpdateStatesRpc(false);
            }
        }
    }

    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (!ctx.started || _inventory.IsHoldingTorch) return;

        int slotIndex = (int)ctx.ReadValue<float>();
        _inventory.SelectInventorySlot(slotIndex);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdateStatesRpc(bool value)
    {
        _exoController.SetHoldingItem(value);
    }
}
