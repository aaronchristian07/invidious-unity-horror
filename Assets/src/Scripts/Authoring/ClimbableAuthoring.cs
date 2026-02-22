using Unity.Entities;
using UnityEngine;

public class ClimbableAuthoring : MonoBehaviour
{
    public float climbSpeed = 3f;
    private class Baker : Baker<ClimbableAuthoring>
    {
        public override void Bake(ClimbableAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Climbable
            {
                climbSpeed = authoring.climbSpeed
            });
            Debug.Log("authored climbable");
        }
    }
}
