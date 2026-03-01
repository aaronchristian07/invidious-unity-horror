using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public partial struct ClimbDetectionSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (exorcist, climber, climberTransform)
            in SystemAPI.Query<RefRW<Exorcist>, RefRW<Climber>, RefRO<LocalTransform>>())
        {
            bool nearLadder = false;
            //Debug.Log("about to quer climbables");
            foreach (var (climbable, climbableTransform)
                in SystemAPI.Query<RefRO<Climbable>, RefRO<LocalTransform>>())
            {
                Vector3 cbbTf = climbableTransform.ValueRO.Position;
                Vector3 cbrTf = climberTransform.ValueRO.Position;

                // if character y position is within the y range of the climbable's height
                //Debug.Log("height " + climbable.ValueRO.height);
                if (cbbTf.y <= cbrTf.y &&
                    cbrTf.y <= (cbbTf.y + climbable.ValueRO.height)
                    && GetHorizontalDistance(cbbTf, cbrTf) < 0.4f)
                {
                    nearLadder = true;
                    break;
                }
            }
            //Debug.Log("system " + nearLadder + " " + exorcist.ValueRO.IsHoldingItem);
            climber.ValueRW.isClimbing = nearLadder && !(exorcist.ValueRO.IsHoldingItem);
            //Debug.Log("system " + climber.ValueRW.isClimbing);
        }
    }

    private float GetHorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;
        float distance = Vector3.Distance(a, b);

        return distance;
    }
}
