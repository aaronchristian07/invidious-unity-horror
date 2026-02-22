using Unity.Entities;

public struct Exorcist : IComponentData
{
    public bool IsCrouching;
    public bool IsSprinting;
    public bool IsHoldingItem;
    public bool CanClimb;
}


//using UnityEngine;

//public class Exorcist : MonoBehaviour
//{
//    void Start()
//    {
//        IsCrouching = false;
//        IsSprinting = false;
//        IsHoldingItem = false;
//        CanClimb = false;
//    }

//    public bool IsCrouching { get; private set; }
//    public void SetCrouching(bool value)
//    {
//        IsCrouching = value;
//    }
//    public bool IsSprinting{ get; private set; }
//    public void SetSprinting(bool value)
//    {
//        IsSprinting = value;
//    }
//    public bool IsHoldingItem { get; private set; }
//    public void SetHoldingItem(bool value)
//    {
//        IsHoldingItem = value;
//    }

//    public bool CanClimb { get; private set; }
//    public void SetCanClimb (bool value)
//    {
//        CanClimb = value;
//    }
//}
