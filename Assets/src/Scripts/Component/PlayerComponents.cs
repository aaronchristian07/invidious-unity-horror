using Unity.Entities;
using Unity.Netcode;

public struct UniversalMisc : IComponentData
{
    public int Health;
    public int MaxHealth;
    public bool IsMoving;
}

public struct Climber : IComponentData
{
    public bool IsClimbing;
}

public struct Swimmer : IComponentData
{
    public float SwimmingSpeedMultiplier;
    public float Breath;
    public float MaxBreath;
    public bool IsSwimming;
    public float BreathlessTime;
    public int WaterVolumeCount;
}

public struct Flier : IComponentData
{
    public bool IsFlying;
}
public struct Exorcist : IComponentData, INetworkSerializeByMemcpy
{
    public bool IsCrouching;
    public bool IsSprinting;
    public bool IsHoldingItem;
}
