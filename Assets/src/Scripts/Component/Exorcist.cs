using Unity.Entities;
using Unity.Netcode;

public struct Exorcist : IComponentData, INetworkSerializeByMemcpy
{
    public bool IsCrouching;
    public bool IsSprinting;
    public bool IsHoldingItem;
    public bool IsSwimming;
}
