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
    private UniversalMisc _misc;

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
        _misc = _entityManager.GetComponentData<UniversalMisc>(_entity);
    }

    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _misc.Health <= 1) return;
        if (ctx.started)
        {
            if (Physics.SphereCast(cam.transform.position, RAY_RADIUS, cam.transform.forward, out hit, PICKUP_RANGE, pickupLayer))
            {
                NetworkObject netObj = hit.collider.GetComponent<NetworkObject>();
                PickupItemServerRpc(netObj.NetworkObjectId);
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
            Debug.Log(_inventory.ToString());
            bool success = _inventory.HoldItem(netObjId);
            if (success)
            {
                item.OnPickedUp(PlayerNetworkObject);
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
        ulong itemNetObjId = _inventory.GetHeldItem();

        if (itemNetObjId != 0 && itemNetObjId != _inventory.Torch.NetworkObjectId)
        {
            _inventory.RemoveHeldItem();

            NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemNetObjId];
            Item item = netObj.GetComponent<Item>();
            item.OnThrown(PlayerNetworkObject);
        }
    }
}
