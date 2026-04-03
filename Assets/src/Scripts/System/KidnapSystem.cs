using Unity.Entities;
using UnityEngine;

public partial struct KidnapSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (wewe, cd) in
            SystemAPI.Query<RefRW<Wewe>, RefRW<GhostSkillCooldownComponent>>())
        {
            if (!wewe.ValueRO.IsHoldingExorcist) continue;

            wewe.ValueRW.TimeHeld += dt;
            Debug.Log("[kidnapsystem] time held: " + wewe.ValueRO.TimeHeld);

            if (wewe.ValueRO.TimeHeld >= wewe.ValueRO.MaxHoldDuration)
            {
                ReleaseExorcist(wewe, cd);
            }
        }
    }

    private void ReleaseExorcist(RefRW<Wewe> wewe, RefRW<GhostSkillCooldownComponent> cd)
    {
        ExorcistController exorcistController = wewe.ValueRW.HeldExorcist.Value;
        WeweController weweController = wewe.ValueRW.WeweController.Value;

        if (exorcistController != null)
        {
            wewe.ValueRW.PendingRelease = true;
            wewe.ValueRW.IsHoldingExorcist = false;
            wewe.ValueRW.TimeHeld = 0f;
            cd.ValueRW.SpecialTimer = cd.ValueRO.SpecialMax;
        }
    }
}