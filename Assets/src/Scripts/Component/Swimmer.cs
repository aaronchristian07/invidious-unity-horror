using Unity.Entities;

public struct Swimmer : IComponentData
{
    public float SwimmingSpeedMultiplier;
    public float Breath;
    public float MaxBreath;
    public bool IsSwimming;
    public float BreathlessTime;
    public int WaterVolumeCount;
}
