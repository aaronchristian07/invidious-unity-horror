using UnityEngine;
using UnityEngine.InputSystem;

public class TuyulSkills : GhostSkills
{
    private PickupExorcistHandler _pickupHandler;

    protected override void Awake()
    {
        base.Awake();

        ghostController = GetComponent<TuyulController>();
        _entity = ghostController.PlayerEntity;
        
        _pickupHandler = GetComponentInChildren<PickupExorcistHandler>();
        if (_pickupHandler == null)
        {
            Debug.LogWarning("pickuphandler not found");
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
                if (_pickupHandler != null)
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
            Debug.LogWarning("not tuyul");
        }
    }
}
