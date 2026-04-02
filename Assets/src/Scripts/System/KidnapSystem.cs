using Unity.Entities;
using Unity.Netcode;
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
            //exorcistController.SetBeingHeldServerRpc(false);
            //exorcistController.SetEnabledCharacterControllerServerRpc(true);
            //exorcistController.SetEnabledPlayerInputServerRpc(true);

            wewe.ValueRW.PendingRelease = true;
            wewe.ValueRW.IsHoldingExorcist = false;
            wewe.ValueRW.TimeHeld = 0f;
            //ulong exorcistNetObjId = exorcistController.GetComponent<NetworkObject>().NetworkObjectId;
            //weweController.DetachExorcistServerRpc(exorcistNetObjId);
        }

        //if (weweController != null)
        //{
        //    weweController.SetHoldingItem(false);
        //}

        //wewe.IsHoldingExorcist = false;
        //wewe.TimeHeld = 0f;
        //wewe.HeldExorcist = default;
        //wewe.WeweController = default;
    }
}