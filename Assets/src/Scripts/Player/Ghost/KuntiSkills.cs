using UnityEngine;
using UnityEngine.InputSystem;

public class KuntiSkills : GhostSkills
{
    private CharacterController _cc;
    private bool _wasFlying;

    protected override void Awake()
    {
        base.Awake();
        try
        {
            ghostController = GetComponent<KuntiController>();
            _entity = ghostController.PlayerEntity;
        }
        catch
        {
            Debug.LogWarning("KuntiController Component was not found");
        }

        try
        {
            ghostAudio = GetComponent<KuntiAudio>();
        }
        catch
        {
            Debug.LogWarning("KuntiAudio Component was not found");
        }

        _cc = GetComponent<CharacterController>();

        _wasFlying = false;
    }

    protected override void InitializePlayerLink()
    {
        _entity = ghostController.PlayerEntity;
    }

    protected override void Update()
    {
        base.Update();
        HandleFlying();
    }

    public override void UseSpecial(InputAction.CallbackContext ctx)
    {
        if (ghostController is KuntiController kuntiController)
        {
            Debug.Log("is kunti");
            if (!IsOwner || !_cd.CanSpecial)
            {
                if (!IsOwner) Debug.LogWarning("not owner");
                if (!_cd.CanSpecial) Debug.LogWarning("on cooldown");
                kuntiController.SetInputY(0);
                return;
            }

            if (ctx.performed)
            {
                Debug.Log("fly listened started");
                if (!kuntiController.GetFlying())
                {
                    Debug.Log("Was not flying");
                    kuntiController.SetStartedFlying(true);
                    float targetHeight = transform.position.y + kuntiController.FlyHeight;
                    kuntiController.SetTargetHeight(targetHeight);
                    kuntiController.SetFirstTargetHeight(targetHeight);
                    kuntiController.SetFlying(true);
                }
                else
                {
                    Debug.Log("Was Flying");
                    kuntiController.SetFlying(false);
                    kuntiController.SetInputY(0);
                }
            }
            else
            {
                Debug.LogWarning("not ctx performed");
            }
        }
        else
        {
            Debug.LogWarning("not kunti");
        }
    }

    // cooldown only starts when Kunti is grounded
    private void HandleFlying()
    {
        if (ghostController is KuntiController kuntiController)
        {
            if (IsGrounded && _wasFlying)
            {
                kuntiController.SetFlying(false);
                _cd.SpecialTimer = _cd.SpecialMax;
                UpdateData();
                return;
            }

            _wasFlying = !IsGrounded;
        }
    }

    private bool IsGrounded => _cc.isGrounded;
}
