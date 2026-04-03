using Unity.Entities;
using UnityEngine;

public partial struct StealSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var tuyul in
            SystemAPI.Query<RefRW<Tuyul>>())
        {
            if (!tuyul.ValueRO.IsHoldingItem) continue;

            tuyul.ValueRW.TimeHeld += dt;

            if (tuyul.ValueRO.TimeHeld >= tuyul.ValueRO.MaxHoldDuration)
            {
                ReleaseItem(tuyul);
            }
        }
    }

    private void ReleaseItem(RefRW<Tuyul> tuyul)
    {
        Item item = tuyul.ValueRW.HeldItem.Value;
        TuyulController tuyulController = tuyul.ValueRW.TuyulController.Value;

        if (item != null)
        {
            tuyul.ValueRW.PendingRelease = true;
            tuyul.ValueRW.IsHoldingItem = false;
            tuyul.ValueRW.TimeHeld = 0f;
        }
    }
}
