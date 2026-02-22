using Unity.Entities;
using UnityEngine;

public class ExorcistAuthoring : MonoBehaviour
{
    private class Baker : Baker<ExorcistAuthoring>
    {
        public override void Bake(ExorcistAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                IsHoldingItem = false,
                CanClimb = false
            });
        }
    }
}
