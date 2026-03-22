using Unity.Entities;
using UnityEngine;

public partial struct BreathSystem : ISystem
{
    private const float DrownDamagePerSecond = 10f;
    private const float BreathDrain = 15f;
    private const float RegenTime = 5f;

    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (swimmer, misc) in
            SystemAPI.Query<RefRW<Swimmer>, RefRW<UniversalMisc>>())
        {
            HandleBreath(swimmer, misc, deltaTime);
            HandleDrowning(swimmer, misc, deltaTime);
        }
    }

    private void HandleBreath(RefRW<Swimmer> swimmer, RefRW<UniversalMisc> misc, float dt)
    {
        if (swimmer.ValueRO.IsSwimming && misc.ValueRO.IsMoving)
        {
            if (swimmer.ValueRW.Breath > 0f)
            {
                swimmer.ValueRW.Breath -= BreathDrain * dt;
                Debug.Log("deduct breath " + BreathDrain * dt);

                if (swimmer.ValueRW.Breath <= 0f)
                {
                    swimmer.ValueRW.Breath = 0f;
                }
            }
        }
        else if (!misc.ValueRO.IsMoving)
        {
            if (swimmer.ValueRW.Breath < swimmer.ValueRW.MaxBreath)
            {
                float regenRate = swimmer.ValueRO.MaxBreath / RegenTime;
                swimmer.ValueRW.Breath += regenRate * dt;
                Debug.Log("regen breath " + regenRate * dt);

                if (swimmer.ValueRW.Breath >= swimmer.ValueRW.MaxBreath)
                {
                    swimmer.ValueRW.Breath = swimmer.ValueRW.MaxBreath;
                }
            }
        }

        swimmer.ValueRW.Breath = Mathf.Clamp(swimmer.ValueRW.Breath, 0, swimmer.ValueRO.MaxBreath);
    }

    private void HandleDrowning(RefRW<Swimmer> swimmer, RefRW<UniversalMisc> misc, float dt)
    {
        if (swimmer.ValueRO.Breath <= 0)
        {
            misc.ValueRW.Health -= DrownDamagePerSecond * dt;
            Debug.Log("deduct health " + DrownDamagePerSecond * dt);
        }

        misc.ValueRW.Health = Mathf.Clamp(misc.ValueRW.Health, 0, misc.ValueRO.MaxHealth);
    }
}
