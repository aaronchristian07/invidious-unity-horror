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
                Debug.Log("acual eight " + climbable.ValueRO.height);
                Vector3 cbbTf = climbableTransform.ValueRO.Position;
                Vector3 cbrTf = climberTransform.ValueRO.Position;
                if (cbbTf.y <= cbrTf.y &&
                    cbrTf.y <= (cbbTf.y + climbable.ValueRO.height)
                    && GetHorizontalDistance(cbbTf, cbrTf) < 0.8f)
                {
                    nearLadder = true;
                    break;
                }
            }

            climber.ValueRW.canClimb = nearLadder;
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
