using Unity.Entities;

public struct Exorcist : IComponentData
{
    public bool IsCrouching;
    public bool IsSprinting;
    public bool IsHoldingItem;
    public bool IsSwimming;
}
