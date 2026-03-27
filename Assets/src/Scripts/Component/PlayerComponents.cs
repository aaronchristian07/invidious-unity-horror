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

public struct GhostSkillCooldownComponent : IComponentData
{
    public float ScreamTimer;
    public float ScreamMax;

    public float AppearTimer;
    public float AppearMax;

    public float TeleportTimer;
    public float TeleportMax;

    public float AttackTimer;
    public float AttackMax;

    public float SpecialTimer;
    public float SpecialMax;

    public bool CanAppear => AppearTimer <= 0;
    public bool CanScream => ScreamTimer <= 0;
    public bool CanTeleport => TeleportTimer <= 0;
    public bool CanAttack => AttackTimer <= 0;
    public bool CanSpecial => SpecialTimer <= 0;

    public float VisibilityDurationLeft;
    public bool IsCurrentlyVisible;
}
public struct RendererManagerReference : IComponentData
{
    public UnityObjectRef<RendererManager> RendererManager;

}
