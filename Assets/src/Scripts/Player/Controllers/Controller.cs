using Unity.Cinemachine;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Controller : NetworkBehaviour, IMover
{
    [SerializeField] protected float BaseSpeed = 5f, Acceleration = 20f;
    [SerializeField] protected CinemachineCamera firstPersonCamera, thirdPersonCamera;
    public Entity PlayerEntity { get; protected set; }
    protected EntityManager entityManager;

    protected UniversalMisc _misc;
    private ShowControls _sc;

    protected CharacterController charController;
    protected ExorcistAnimator exorcistAnimator;
    protected PlayerInput input;

    public bool IsLevelLoaded { get; private set; } = false;

    protected Vector2 inputDirection, inputLook;
    protected Vector3 moveDirection, velocity;
    protected float y_velocity, currentSpeed;

    protected float dt;

    protected Vector2 firstPersonCameraRotation, playerTargetRotation;
    protected float lookSenstivity, lookLimit;

    protected bool gravityEnabled;
    protected bool isThirdPerson => thirdPersonCamera.gameObject.activeSelf;
    
    protected virtual void Awake()
    {
        charController = gameObject.GetComponent<CharacterController>();

        var world = World.DefaultGameObjectInjectionWorld;
        entityManager = world.EntityManager;
    }

    protected virtual void Update()
    {
        if (!IsOwner || !IsLevelLoaded || charController == null) return;

        dt = Time.deltaTime;

        ReadData();
        MoveCharacter();
        HandleSounds();
        UpdateAnimation();
    }

    protected virtual void LateUpdate()
    {
        if (!IsOwner || !IsLevelLoaded || charController == null) return;
        UpdateFirstPersonCamera();
    }

    [ClientRpc]
    public void EnableControllerClientRpc()
    {
        IsLevelLoaded = true;
        //if (TryGetComponent<FallDamageHandler>(out var fallHandler))
        //{
        //    fallHandler.ResetFallTracking();
        //}
    }

    protected abstract void UpdateData();

    protected abstract void ReadData();

    protected abstract void UpdateAnimation();

    public abstract void MoveCharacter();

    protected abstract void HandleSounds();
    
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
    public void ToggleCamera(InputAction.CallbackContext ctx)
    {
        if (ctx.started && IsOwner)
        {
            if (isThirdPerson)
            {
                thirdPersonCamera.gameObject.SetActive(false);
                firstPersonCamera.gameObject.SetActive(true);
            }
            else
            {
                thirdPersonCamera.gameObject.SetActive(true);
                firstPersonCamera.gameObject.SetActive(false);
            }
        }
    }
    public void OnLook(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        inputLook = ctx.ReadValue<Vector2>();
    }
    private void UpdateFirstPersonCamera()
    {
        if (firstPersonCamera == null || isThirdPerson) return;

        firstPersonCameraRotation.x += inputLook.x * lookSenstivity;
        firstPersonCameraRotation.y = Mathf.Clamp(firstPersonCameraRotation.y - inputLook.y * lookSenstivity, -lookLimit, lookLimit);

        playerTargetRotation.x += inputLook.x * lookSenstivity;
        transform.rotation = Quaternion.Euler(0f, playerTargetRotation.x, 0f);

        firstPersonCamera.transform.rotation = Quaternion.Euler(firstPersonCameraRotation.y, firstPersonCameraRotation.x, 0f);
    }

    public void SetEnabledCharacterController(bool value)
    {
        Debug.Log("set char con to " + value);
        charController.enabled = value;
    }

    public void SetEnabledPlayerInput(bool value)
    {
        if (input != null)
        {
            Debug.Log("set player input to " + value);
            input.enabled = value;
        }
        else Debug.LogWarning("Input null");
    }

    public void ToggleRequestShowControls(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            _sc.RequestShowControls = !_sc.RequestShowControls;
            entityManager.SetComponentData(PlayerEntity, _sc);
        }
    }
}
