using Unity.Netcode;
using UnityEngine;

public class Item : NetworkBehaviour, INetworkSerializeByMemcpy
{
    Rigidbody rb;
    BoxCollider _collider;

    private void Start()
    {   
        rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
    }

    public void OnPickedUp(NetworkObject player)
    {
        transform.SetParent(player.transform);
        Vector3 relativePosition = new Vector3(0.214f, 0.674f, 0.165f);
        transform.localPosition = relativePosition;
        transform.localRotation = Quaternion.identity;

        rb.isKinematic = true;
        rb.useGravity = false;
        _collider.enabled = false;
    }

    public void OnThrown(NetworkObject player)
    {
        transform.SetParent(null);
        Debug.Log(player.transform.position);
        //transform.position += player.transform.position;
        rb.isKinematic = false;
        rb.useGravity = true;
        _collider.enabled = true;
    }

    public void OnKeptInInventory()
    {
        gameObject.SetActive(false);
    }

    public void OnTakenFromInventory()
    {
        gameObject.SetActive(true);
    }
}
