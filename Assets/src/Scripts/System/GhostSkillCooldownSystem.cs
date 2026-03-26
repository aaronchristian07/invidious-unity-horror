using Unity.Entities;
using UnityEngine;

public partial struct GhostSkillCooldownSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var cooldown in SystemAPI.Query<RefRW<GhostSkillCooldownComponent>>())
        {
            cooldown.ValueRW.ScreamTimer = Mathf.Max(0, cooldown.ValueRO.ScreamTimer - dt);

            cooldown.ValueRW.AppearTimer = Mathf.Max(0, cooldown.ValueRO.AppearTimer - dt);
            if (cooldown.ValueRO.VisibilityDurationLeft > 0)
            {
                cooldown.ValueRW.VisibilityDurationLeft -= dt;
                if (cooldown.ValueRW.VisibilityDurationLeft <= 0)
                {
                    cooldown.ValueRW.IsCurrentlyVisible = false;
                    // rendeder mananager
                }
            }
            
            cooldown.ValueRW.TeleportTimer = Mathf.Max(0, cooldown.ValueRO.TeleportTimer - dt);
            cooldown.ValueRW.AttackTimer = Mathf.Max(0, cooldown.ValueRO.AttackTimer - dt);
            cooldown.ValueRW.SpecialTimer = Mathf.Max(0, cooldown.ValueRO.SpecialTimer - dt);
        }
    }
}
