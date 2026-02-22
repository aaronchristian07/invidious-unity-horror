using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public partial struct ClimbDetectionSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (climber, climberTransform)
            in SystemAPI.Query<RefRW<Climber>, RefRO<LocalTransform>>())
        {
            //Debug.Log("climber: " + climber + " -- tsfrm: " + climberTransform);
            bool nearLadder = false;

            foreach (var (climbable, climbableTransform)
                in SystemAPI.Query<RefRO<Climbable>, RefRO<LocalTransform>>())
            {
                float distance = Vector3.Distance(climbableTransform.ValueRO.Position, climberTransform.ValueRO.Position);
                //Debug.Log("climbable: " + climbableTransform.ValueRO.Position);
                //Debug.Log("climber: " + climberTransform.ValueRO.Position);
                //Debug.Log("distance " + distance);
                if (distance < 1f)
                {
                    nearLadder = true;
                    break;
                }
            }

            climber.ValueRW.canClimb = nearLadder;
            Debug.Log("near ladder " + nearLadder);
        }
    }
}
