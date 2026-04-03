using Unity.Entities;
using UnityEngine;

public partial struct StealSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (tuyul, cd) in
            SystemAPI.Query<RefRW<Tuyul>, RefRW<GhostSkillCooldownComponent>>())
        {
            if (!tuyul.ValueRO.IsHoldingItem) continue;

            tuyul.ValueRW.TimeHeld += dt;
            Debug.Log("[stealsystem] time held: " + tuyul.ValueRO.TimeHeld);

            if (tuyul.ValueRO.TimeHeld >= tuyul.ValueRO.MaxHoldDuration)
            {
                ReleaseItem(tuyul, cd);
            }
        }
    }

    private void ReleaseItem(RefRW<Tuyul> tuyul, RefRW<GhostSkillCooldownComponent> cd)
    {
        //Item item = tuyul.ValueRW.HeldItem.Value;
        TuyulController tuyulController = tuyul.ValueRW.TuyulController.Value;

        //if (item != null)
        //{
        //    tuyul.ValueRW.PendingRelease = true;
        //    tuyul.ValueRW.IsHoldingItem = false;
        //    tuyul.ValueRW.TimeHeld = 0f;
        //}
        tuyul.ValueRW.PendingRelease = true;
        tuyul.ValueRW.IsHoldingItem = false;
        tuyul.ValueRW.TimeHeld = 0f;
        cd.ValueRW.SpecialTimer = cd.ValueRO.SpecialMax;
    }
}
