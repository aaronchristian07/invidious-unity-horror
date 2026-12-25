using UnityEngine;
using UnityEngine.InputSystem;
using static PhaseManager;

public class WeweSkills : GhostSkills
{
    private PickupExorcistHandler _pickupHandler;
    private WeweAnimator _weweAnimator;

    protected override void Awake()
    {
        base.Awake();

        ghostController = GetComponent<WeweController>();
        _entity = ghostController.PlayerEntity;
        
        _pickupHandler = GetComponentInChildren<PickupExorcistHandler>();
        if (_pickupHandler == null)
        {
            Debug.LogWarning("pickuphandler not found");
        }

        attackMultiplier *= 2;
    }

    protected override void InitializePlayerLink()
    {
        _entity = ghostController.PlayerEntity;
    }

    protected override void TriggerAttackAnimation()
    {
        _weweAnimator.PlayAttackAnimation();
    }

    public override void UseSpecial(InputAction.CallbackContext ctx)
    {
        if (ghostController is WeweController weweController)
        {
            Debug.Log("is wewe");
            if (!IsOwner || !_cd.CanSpecial)
            {
                if (!IsOwner) Debug.LogWarning("[weweskills] not owner");
                if (!_cd.CanSpecial) Debug.LogWarning("[weweskills] on cooldown");
                return;
            }

            if (ctx.started && phaseManager.GetCurrentPhase() != GamePhase.Wandering)
            {
                Wewe wewe = _entityManager.GetComponentData<Wewe>(_entity);
                Debug.Log("[weweskills] Special triggered");
                if (_pickupHandler != null && !wewe.IsHoldingExorcist)
                    _pickupHandler.ExecutePickup();
                else
                    Debug.LogWarning("[weweskills] Pickup handler null");
            }
            else
            {
                Debug.LogWarning("[weweskills] not ctx started");
            }
        }
    }
}
