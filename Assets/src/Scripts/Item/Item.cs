using UnityEngine;

public class Item : MonoBehaviour
{
    public void OnPickedUp(Transform HandHoldItem)
    {
        transform.SetParent(HandHoldItem);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void OnThrown()
    {
        transform.SetParent(null);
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
