using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class Item : NetworkBehaviour
{
    private NetworkVariable<bool> isHeld = new NetworkVariable<bool>();
    private NetworkVariable<bool> isOnPlate = new NetworkVariable<bool>();

    [SerializeField] public string ItemName;

    Rigidbody _rb;
    BoxCollider _collider;

    private Vector3 relativePosition;
    private bool _isInWater;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            isHeld.Value = false;
            isOnPlate.Value = false;
        }
    }

    private void Start()
    {
        relativePosition = new Vector3(0.214f, 0.674f, 0.165f);
    }

    public bool IsHeld => isHeld.Value;
    public bool IsOnPlate => isOnPlate.Value;

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetIsHeldServerRpc(bool value)
    {
        if (!IsServer) return;
        isHeld.Value = value;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetIsOnPlateServerRpc(bool value)
    {
        if (!IsServer) return;
        isOnPlate.Value = value;
    }

    public void OnPickedUp(NetworkObject parentNetObj)
    {
        transform.SetParent(parentNetObj.transform);
        transform.localPosition = relativePosition;
        transform.localRotation = Quaternion.identity;

        //isHeld.Value = true;
        SetIsHeldServerRpc(true);
        SetIsOnPlateServerRpc(false);

        SyncPhysics(true);
    }

    public void OnThrown()
    {
        transform.SetParent(null);

        //isHeld.Value = false;
        SetIsHeldServerRpc(false);
        SetIsOnPlateServerRpc(false);

        SyncPhysics(false);
    }

    public virtual void OnKeptInInventory()
    {
        SetVisibility(false);
    }

    public virtual void OnTakenFromInventory()
    {
        SetVisibility(true);
    }

    public void SetVisibility(bool isVisible)
    {
        UpdateVisibilityRpc(isVisible);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    protected virtual void UpdateVisibilityRpc(bool isVisible)
    {
        gameObject.SetActive(isVisible);
    }

    public void SyncPhysics(bool isHeld)
    {
        UpdatePhysicsRpc(isHeld);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdatePhysicsRpc(bool isHeld)
    {
        Debug.Log($"[item] Updating physics: kinematic:{isHeld}, gravity:{!isHeld}, collider:{!isHeld}");
        _rb.isKinematic = isHeld;
        _rb.useGravity = !isHeld;
        _collider.enabled = !isHeld;
    }
    private void CheckForWater()
    {
        if (_isInWater)
        {
            TeleportToSafety();
        }
    }

    public void TeleportToSafety()
    {
        float searchRadius = 20f;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, searchRadius, NavMesh.AllAreas))
        {
            transform.position = hit.position + Vector3.up * 1.5f;
            Debug.Log("ghost tp to land");
        }
    }
}