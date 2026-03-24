using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Controller : NetworkBehaviour, IMover
{
    [SerializeField] public float BaseSpeed, JumpPower, SprintMultiplier, Acceleration, CrouchMultiplier;
    public Entity PlayerEntity { get; protected set; }
    protected EntityManager entityManager;

    protected UniversalMisc _misc;

    protected CharacterController charController;
    protected AnimatorManager animatorManager;

    public bool IsLevelLoaded { get; private set; } = false;

    protected Vector2 inputDirection, inputLook;
    protected Vector3 moveDirection, velocity;
    protected float y_velocity, currentSpeed;

    protected bool gravityEnabled;


    [ClientRpc]
    public void EnableControllerClientRpc()
    {
        Debug.Log("recevive Enable Controller");
        IsLevelLoaded = true;
        if (TryGetComponent<FallDamageHandler>(out var fallHandler))
        {
            fallHandler.ResetFallTracking();
        }
    }

    protected abstract void UpdateData();

    protected abstract void ReadData();

    protected abstract void UpdateAnimation();

    public abstract void MoveCharacter();
    
    protected void ApplyGravity()
    {
        if (charController.isGrounded && y_velocity < 0)
        {
            y_velocity = -1f;
        }
        else
        {
            y_velocity += Physics.gravity.y * Time.deltaTime;
        }

        moveDirection.y = y_velocity;
    }

    protected void RotateCharacter(Vector3 fwdDirection)
    {
        Quaternion after = Quaternion.LookRotation(fwdDirection);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            after,
            10f * Time.deltaTime
        );
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        inputDirection = ctx.ReadValue<Vector2>();
        SetMoving(inputDirection != Vector2.zero);
    }
    public void SetMoving(bool moving)
    {
        _misc.IsMoving = moving;
        UpdateData();
    }
}
