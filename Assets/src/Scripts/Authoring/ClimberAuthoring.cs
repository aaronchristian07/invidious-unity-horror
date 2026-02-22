using Unity.Entities;
using UnityEngine;

public class ClimberAuthoring : MonoBehaviour
{
    private class Baker : Baker<ClimberAuthoring>
    {
        public override void Bake(ClimberAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new Climber
            {
                canClimb = false
            });
            Debug.Log("authored climber");
        }
    }
}
