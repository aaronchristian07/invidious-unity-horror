using UnityEngine;

public class Item : MonoBehaviour
{
    Rigidbody rb;
    BoxCollider collider;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<BoxCollider>();
    }

    public void OnPickedUp(Transform HandHoldItem)
    {
        transform.SetParent(HandHoldItem);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        rb.isKinematic = true;
        rb.useGravity = false;
        collider.enabled = false;
    }

    public void OnThrown()
    {
        transform.SetParent(null);
        rb.isKinematic = false;
        rb.useGravity = true;
        collider.enabled = true;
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
