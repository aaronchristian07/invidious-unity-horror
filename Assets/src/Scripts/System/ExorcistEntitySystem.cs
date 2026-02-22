using Unity.Entities;
using Unity.Transforms;

public partial class ExorcistEntitySystem : SystemBase
{
    public Entity ExorcistEntity;
    EntityManager entityManager;

    protected override void OnCreate()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        ExorcistEntity = entityManager.CreateEntity(
            typeof(Exorcist),
            typeof(Climber),
            typeof(LocalTransform)
        );
        entityManager.SetComponentData(ExorcistEntity, new Exorcist {
            IsCrouching = false,
            IsSprinting = false,
            IsHoldingItem = false,
        });
        entityManager.SetComponentData(ExorcistEntity, new Climber { canClimb = false });
    }

        
    protected override void OnUpdate()
    {

    }
}
