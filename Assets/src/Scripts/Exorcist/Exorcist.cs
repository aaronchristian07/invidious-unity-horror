using UnityEngine;

public class Exorcist : MonoBehaviour
{
    void Start()
    {
        IsCrouching = false;
        IsSprinting = false;
        IsHoldingItem = false;
    }

    public bool IsCrouching { get; private set; }
    public void SetCrouching(bool value)
    {
        IsCrouching = value;
    }
    public bool IsSprinting{ get; private set; }
    public void SetSprinting(bool value)
    {
        IsSprinting = value;
    }
    public bool IsHoldingItem { get; private set; }
    public void SetHoldingItem(bool value)
    {
        IsHoldingItem = value;
    }
}
