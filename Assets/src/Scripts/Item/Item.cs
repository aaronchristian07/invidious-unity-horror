using Unity.Netcode;
using UnityEngine;

public class Item : NetworkBehaviour
{
    private NetworkVariable<bool> isHeld = new NetworkVariable<bool>();

    Rigidbody _rb;
    BoxCollider _collider;

    private Vector3 relativePosition;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
    }

    public override void OnNetworkSpawn()
    {
        isHeld.Value = false;
    }

    private void Start()
    {
        relativePosition = new Vector3(0.214f, 0.674f, 0.165f);
    }

    public bool GetIsHeld() => isHeld.Value;

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetIsHeldServerRpc(bool value)
    {
        if (!IsServer) return;
        isHeld.Value = value;
    }

    public void OnPickedUp(NetworkObject player)
    {
        transform.SetParent(player.transform);
        transform.localPosition = relativePosition;
        transform.localRotation = Quaternion.identity;

        isHeld.Value = true;

        SyncPhysics(true);
    }

    public void OnThrown(NetworkObject player)
    {
        transform.SetParent(null);
        Debug.Log(player.transform.position);

        isHeld.Value = false;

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
        _rb.isKinematic = isHeld;
        _rb.useGravity = !isHeld;
        _collider.enabled = !isHeld;
    }
}