using Unity.Entities;
using UnityEngine;

public class ExorcistAuthoring : MonoBehaviour
{
    private class Baker : Baker<ExorcistAuthoring>
    {
        [SerializeField]
        private float health;
        private float speed;
        //private float health = 100f;
        //private float speed = 5f;

        public override void Bake(ExorcistAuthoring authoring)
        {
            Debug.Log("Exorcist authored");

            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                //IsHoldingItem = false,
            });
        }
    }
}
