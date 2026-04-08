using UnityEngine;
using UnityEngine.InputSystem;
using static PhaseManager;

public class TuyulSkills : GhostSkills
{
    private TuyulSteal _tuyulSteal;
    private TuyulAnimator _tuyulAnimator;

    protected override void Awake()
    {
        base.Awake();

        ghostController = GetComponent<TuyulController>();
        _entity = ghostController.PlayerEntity;
        
        _tuyulSteal = GetComponentInChildren<TuyulSteal>();
        if (_tuyulSteal == null)
        {
            Debug.LogWarning("tuyulsteal not found");
        }
    }

    protected override void InitializePlayerLink()
    {
        _entity = ghostController.PlayerEntity;
    }
    protected override void TriggerAttackAnimation()
    {
        _tuyulAnimator.PlayAttackAnimation();
    }

    public override void UseSpecial(InputAction.CallbackContext ctx)
    {
        if (ghostController is TuyulController tuyulController)
        {
            Debug.Log("is tuyul");
            if (!IsOwner || !_cd.CanSpecial)
            {
                if (!IsOwner) Debug.LogWarning("not owner");
                if (!_cd.CanSpecial) Debug.LogWarning("on cooldown");
                return;
            }

            if (ctx.started && phaseManager.GetCurrentPhase() != GamePhase.Wandering)
            {
                Debug.Log("Special triggered");
                Tuyul tuyul = _entityManager.GetComponentData <Tuyul>(_entity);
                if (_tuyulSteal != null && !tuyul.IsHoldingItem)
                    _tuyulSteal.PickupItem();
                else
                    Debug.LogWarning("Pickup handler null");
            }
        }
    }
}
