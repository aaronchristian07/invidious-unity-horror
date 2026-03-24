using Unity.Netcode;
using UnityEngine;
public class Item : NetworkBehaviour
{
    Rigidbody _rb;
    BoxCollider _collider;
    private Vector3 relativePosition;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
    }

    private void Start()
    {
        relativePosition = new Vector3(0.214f, 0.674f, 0.165f);
    }

    public void OnPickedUp(NetworkObject player)
    {
        transform.SetParent(player.transform);
        transform.localPosition = relativePosition;
        transform.localRotation = Quaternion.identity;

        SyncPhysics(true);
    }

    public void OnThrown(NetworkObject player)
    {
        transform.SetParent(null);
        Debug.Log(player.transform.position);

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