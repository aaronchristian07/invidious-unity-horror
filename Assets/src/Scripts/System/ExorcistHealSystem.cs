using Unity.Entities;
using UnityEngine;

public partial struct ExorcistHealSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var healer in SystemAPI.Query<RefRW<Healer>>())
        {
            Debug.Log($"[ECS] Healing: {healer.ValueRO.IsHealing}. HasMedkit: {healer.ValueRO.HasMedkit}");
            
            if (healer.ValueRO.IsHealing && healer.ValueRO.HasMedkit)
            {
                healer.ValueRW.HealTimer += deltaTime;
                Debug.Log("[healSystem] heal timer: " + healer.ValueRO.HealTimer);
                if (healer.ValueRO.HealTimer >= 4.0f)
                {
                    if (healer.ValueRO.ExorcistToHeal.Value != null)
                    {
                        healer.ValueRO.ExorcistToHeal.Value.ApplyHealServerRpc();
                        healer.ValueRO.OriginExorcist.Value.RequestDestroyMedktit();
                    }

                    healer.ValueRW.HealTimer = 0;
                }
            }
            else
            {
                if (healer.ValueRO.HealTimer > 0)
                {
                    healer.ValueRW.HealTimer = 0;
                }
            }
        }
    }
}