using UnityEngine;
using UnityEngine.InputSystem;

public class TuyulSkills : GhostSkills
{
    private TuyulSteal _tuyulSteal;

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

            if (ctx.started)
            {
                Debug.Log("Special triggered");
                if (_tuyulSteal != null)
                    _tuyulSteal.PickupItem();
                else
                    Debug.LogWarning("Pickup handler null");
            }
        }
    }
}
