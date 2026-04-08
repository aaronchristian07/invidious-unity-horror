using Unity.Entities;
using UnityEngine;

public partial struct AIGhostSkillCooldownSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (cooldown, rMan) in
            SystemAPI.Query<RefRW<AIGhostSkillCooldownComponent>, RendererManagerReference>())
        {
            cooldown.ValueRW.ScreamTimer = Mathf.Max(0, cooldown.ValueRO.ScreamTimer - dt);
            cooldown.ValueRW.AppearTimer = Mathf.Max(0, cooldown.ValueRO.AppearTimer - dt);
            cooldown.ValueRW.TeleportTimer = Mathf.Max(0, cooldown.ValueRO.TeleportTimer - dt);
            cooldown.ValueRW.AttackTimer = Mathf.Max(0, cooldown.ValueRO.AttackTimer - dt);
            cooldown.ValueRW.SpecialTimer = Mathf.Max(0, cooldown.ValueRO.SpecialTimer - dt);
            cooldown.ValueRW.DisturbTimer = Mathf.Max(0, cooldown.ValueRO.DisturbTimer - dt);

            UpdateVisibility(ref cooldown.ValueRW, rMan, dt);
        }
    }

    private void UpdateVisibility(ref AIGhostSkillCooldownComponent cooldown, RendererManagerReference rMan, float dt)
    {
        float durationLeft = cooldown.VisibilityDurationLeft;

        if (durationLeft > 0)
        {
            Debug.Log("[cd system] appaer timer: " + durationLeft);
            durationLeft -= dt;

            if (durationLeft <= 0)
            {
                durationLeft = 0;
                cooldown.IsCurrentlyVisible = false;

                if (rMan.RendererManager.Value != null)
                {
                    Debug.Log("[cd system] disabling visibilty");
                    //rMan.RendererManager.Value.SetVisibilityFromSystem(false);
                    rMan.RendererManager.Value.SetVisibility(false);
                }
            }
        }

        cooldown.VisibilityDurationLeft = durationLeft;
    }
}
