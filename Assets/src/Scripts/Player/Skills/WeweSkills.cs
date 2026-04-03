using UnityEngine;
using UnityEngine.InputSystem;

public class WeweSkills : GhostSkills
{
    private PickupExorcistHandler _pickupHandler;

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
    
    public override void UseSpecial(InputAction.CallbackContext ctx)
    {
        if (ghostController is WeweController weweController)
        {
            Debug.Log("is wewe");
            if (!IsOwner || !_cd.CanSpecial)
            {
                if (!IsOwner) Debug.LogWarning("not owner");
                if (!_cd.CanSpecial) Debug.LogWarning("on cooldown");
                return;
            }

            if (ctx.started)
            {
                Wewe wewe = _entityManager.GetComponentData<Wewe>(_entity);
                Debug.Log("Special triggered");
                if (_pickupHandler != null && !wewe.IsHoldingExorcist)
                    _pickupHandler.ExecutePickup();
                else
                    Debug.LogWarning("Pickup handler null");
            }
            else
            {
                Debug.LogWarning("not ctx started");
            }
        }
        else
        {
            Debug.LogWarning("not wewe");
        }
    }
}
