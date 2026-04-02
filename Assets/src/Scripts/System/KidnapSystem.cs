using Unity.Entities;
using UnityEngine;

public partial struct KidnapSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var wewe in
            SystemAPI.Query<RefRW<Wewe>>())
        {
            if (!wewe.ValueRO.IsHoldingExorcist) continue;

            wewe.ValueRW.TimeHeld += dt;

            if (wewe.ValueRO.TimeHeld >= wewe.ValueRO.MaxHoldDuration)
            {
                ReleaseExorcist(wewe);
            }
        }
    }

    private void ReleaseExorcist(RefRW<Wewe> wewe)
    {
        ExorcistController exorcistController = wewe.ValueRW.HeldExorcist.Value;
        WeweController weweController = wewe.ValueRW.WeweController.Value;

        if (exorcistController != null)
        {
            wewe.ValueRW.PendingRelease = true;
            wewe.ValueRW.IsHoldingExorcist = false;
            wewe.ValueRW.TimeHeld = 0f;
        }
    }
}