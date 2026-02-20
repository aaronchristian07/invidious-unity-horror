using UnityEngine;

public class Item : MonoBehaviour
{
    public void OnPickedUp(Transform HandHoldItem)
    {
        transform.SetParent(HandHoldItem);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        Debug.Log("picked up");
    }

}
