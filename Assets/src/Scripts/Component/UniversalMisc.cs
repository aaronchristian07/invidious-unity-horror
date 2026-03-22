using Unity.Entities;

public struct UniversalMisc : IComponentData
{
    public int Health;
    public int MaxHealth;
    public bool IsMoving;
}
