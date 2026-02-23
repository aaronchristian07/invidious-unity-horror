using Unity.Entities;
using UnityEngine;

public class ClimbableAuthoring : MonoBehaviour
{
    private class Baker : Baker<ClimbableAuthoring>
    {
        private float height;
        private BoxCollider _collider;
        public override void Bake(ClimbableAuthoring authoring)
        {
            Debug.Log("climbable authored");
            _collider = authoring.GetComponent<BoxCollider>();
            height = _collider.bounds.size.y;

            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Climbable
            {
                height = height
            });
        }
    }
}
