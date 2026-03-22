using Unity.Cinemachine;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : Controller, IExtraMover, IClimber, IHolder, ISwimmer
{
    //[SerializeField] public float BaseSpeed, JumpPower, SprintMultiplier, Acceleration, CrouchMultiplier, SwimmingMultiplier;
    [SerializeField] private CinemachineCamera firstPersonCamera, thirdPersonCamera;
    private Exorcist _exorcist;
    //private UniversalMisc _misc;
    [SerializeField] private Climber _climber;
    [SerializeField] private Swimmer _swimmer;
    //public Entity entity { get; private set; }
    //private EntityManager entityManager;

    //private CharacterController charController;
    //private Animator animator;

    //private Vector2 inputDirection, inputLook, firstPersonCameraRotation, playerTargetRotation;
    private Vector2 firstPersonCameraRotation, playerTargetRotation;
    //private Vector3 moveDirection, velocity;
    //private float y_velocity, currentSpeed, lookSenstivity, lookLimit;
    private float lookSenstivity, lookLimit;

    //private bool gravityEnabled;
    private LocalTransform localTransform;

    public override void OnNetworkSpawn()
    {
        var input = GetComponent<PlayerInput>();
        var world = World.DefaultGameObjectInjectionWorld;
        entityManager = world.EntityManager;
        transform.position = new Vector3(27, 11, 39);  // hard code for spawnpoint

        if (IsOwner || IsServer)
        {
            entity = entityManager.CreateEntity(
                typeof(UniversalMisc),
                typeof(Exorcist),
                typeof(Climber),
                typeof(Swimmer),
                typeof(LocalTransform)
            );
            entityManager.SetComponentData(entity, new UniversalMisc
            {
                Health = 3,
                MaxHealth = 3,
                IsMoving = false,
            });
            entityManager.SetComponentData(entity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                IsHoldingItem = false,
            });
            entityManager.SetComponentData(entity, new Climber
            {
                isClimbing = false,
            });
            entityManager.SetComponentData(entity, new Swimmer
            {
                SwimmingSpeedMultiplier = 0.7f,
                Breath = 50f,
                MaxBreath = 50f,
                IsSwimming = false,
                BreathlessTime = 0f,
                WaterVolumeCount = 0,
            });

            //_climber = entityManager.GetComponentData<Climber>(entity);
            //_swimmer = entityManager.GetComponentData<Swimmer>(entity);
            ReadData();
            localTransform = entityManager.GetComponentData<LocalTransform>(entity);
        }

        firstPersonCamera.gameObject.SetActive(false);

        enabled = false;

        if (IsOwner)
        {
            if (input != null)
            {
                input.enabled = true;

            }

            thirdPersonCamera.gameObject.SetActive(true);
            charController = gameObject.GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
            lookSenstivity = 0.1f;
            lookLimit = 89f;
            firstPersonCameraRotation = playerTargetRotation = Vector2.zero;

            gravityEnabled = false;
        }

        else
        {

            if (input != null)
            {
                input.enabled = false;
            }

            thirdPersonCamera.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!IsOwner || !enabled) return;

        ReadData();
        MoveCharacter();
        UpdateAnimation();


        localTransform.Position = transform.position;
        entityManager.SetComponentData(entity, localTransform);
    }

    private void LateUpdate()
    {
        if (!IsOwner || !enabled) return;
        UpdateFirstPersonCamera();
    }

    private void UpdateFirstPersonCamera()
    {
        if (firstPersonCamera == null || isThirdPerson()) return;

        firstPersonCameraRotation.x += inputLook.x * lookSenstivity;
        firstPersonCameraRotation.y = Mathf.Clamp(firstPersonCameraRotation.y - inputLook.y * lookSenstivity, -lookLimit, lookLimit);

        playerTargetRotation.x += inputLook.x * lookSenstivity;
        transform.rotation = Quaternion.Euler(0f, playerTargetRotation.x, 0f);

        firstPersonCamera.transform.rotation = Quaternion.Euler(firstPersonCameraRotation.y, firstPersonCameraRotation.x, 0f);
    }

    protected override void UpdateData()
    {
        entityManager.SetComponentData(entity, _misc);
        entityManager.SetComponentData(entity, _climber);
        entityManager.SetComponentData(entity, _swimmer);
        localTransform.Position = transform.position;
        entityManager.SetComponentData(entity, localTransform);
    }

    protected override void ReadData()
    {
        _misc = entityManager.GetComponentData<UniversalMisc>(entity);
        _climber = entityManager.GetComponentData<Climber>(entity);
        _swimmer = entityManager.GetComponentData<Swimmer>(entity);

        Debug.Log("read climbing is " + _climber.isClimbing);
        Debug.Log("read swimming is " + _swimmer.IsSwimming);
    }

    protected override void UpdateAnimation()
    {
        animator.SetFloat("moveX", inputDirection.x);
        animator.SetFloat("moveY", inputDirection.y);
        animator.SetBool("isClimbing", _climber.isClimbing);
        animator.SetBool("isSwimming", _swimmer.IsSwimming);
        if (_climber.isClimbing)
        {
            animator.SetBool("isSwimming", false);
        }

        float animatorSpeed;
        if (_exorcist.IsSprinting) animatorSpeed = 1;
        else if (inputDirection == Vector2.zero) animatorSpeed = 0;
        else animatorSpeed = 0.5f;
        animator.SetFloat("animatorSpeed", animatorSpeed);  // idle || walk || sprint
    }

    public override void MoveCharacter()
    {
        // obtain move direction
        Vector3 fwdDirection;
        Vector3 rightDirection;

        if (isThirdPerson())
        {
            fwdDirection = thirdPersonCamera.transform.forward;
            rightDirection = thirdPersonCamera.transform.right;
        }
        else
        {
            fwdDirection = firstPersonCamera.transform.forward;
            rightDirection = firstPersonCamera.transform.right;
        }

        fwdDirection.y = 0;
        rightDirection.y = 0;
        fwdDirection.Normalize();
        rightDirection.Normalize();

        RotateCharacter(fwdDirection);

        if (_swimmer.IsSwimming || _climber.isClimbing) gravityEnabled = false;
        else gravityEnabled = true;

        if (gravityEnabled) ApplyGravity();

        if (!_climber.isClimbing)
        {

            // calculate speed
            float targetSpeed = BaseSpeed;
            if (_exorcist.IsSprinting)
            {
                Debug.Log("sprinting");
                targetSpeed = BaseSpeed * SprintMultiplier;
            }
            else if (_exorcist.IsCrouching)
            {
                Debug.Log("crouching");
                targetSpeed = BaseSpeed * CrouchMultiplier;
            }
            else if (_swimmer.IsSwimming)
            {
                targetSpeed = BaseSpeed * _swimmer.SwimmingSpeedMultiplier;
            }
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Acceleration * Time.deltaTime);

            // move
            moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
            velocity = moveDirection * currentSpeed;
        }
        else if (_climber.isClimbing)
        {
            Debug.Log("climbing");
            SetSprinting(false);
            if (inputDirection.y != 0)
            {
                velocity = Vector3.zero;
                if (inputDirection.y > 0)
                {
                    y_velocity = BaseSpeed / 2;
                }
                else
                {
                    y_velocity = -(BaseSpeed / 2);
                    if (charController.isGrounded)
                    {
                        moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
                        velocity = moveDirection * BaseSpeed;
                    }
                }
            }
            else
            {
                moveDirection = rightDirection * inputDirection.x;
                velocity = moveDirection * BaseSpeed;
                y_velocity = 0;
            }
        }

        velocity.y = y_velocity;

        charController.Move(velocity * Time.deltaTime);
    }
    public void ToggleCamera(InputAction.CallbackContext ctx)
    {
        if (ctx.started && IsOwner)
        {
            Debug.Log("toggle camera");

            if (isThirdPerson())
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

    private bool isThirdPerson()
    {
        return thirdPersonCamera.gameObject.activeSelf;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _swimmer.IsSwimming || _exorcist.IsCrouching) return;
        if (charController.isGrounded && ctx.started)
        {
            // v2 = u2 - 2gh
            Debug.Log("IsSwimming " + _swimmer.IsSwimming);
            y_velocity += Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * JumpPower);
            moveDirection.y = y_velocity;
        }
    }

    public void Sprint(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        bool isSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded &&
            !_exorcist.IsCrouching &&
            !_exorcist.IsHoldingItem
        );
        SetSprinting(isSprinting);
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        bool isCrouching = (
            (ctx.started || ctx.performed) &&
            !_exorcist.IsSprinting &&
            !_swimmer.IsSwimming
        );
        SetCrouching(isCrouching);
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        inputLook = ctx.ReadValue<Vector2>();
    }

    public void SetSprinting(bool value)
    {
        _exorcist.IsSprinting = value;
        UpdateData();
    }

    public void SetCrouching(bool value)
    {
        _exorcist.IsCrouching = value;
        UpdateData();
    }

    public void SetSwimming(bool value)
    {
        if (value) _swimmer.WaterVolumeCount++;
        else _swimmer.WaterVolumeCount--;
        _swimmer.WaterVolumeCount = Mathf.Max(0, _swimmer.WaterVolumeCount);

        _swimmer.IsSwimming = _swimmer.WaterVolumeCount > 0;
        Debug.Log("set swimming to " + value);

        UpdateData();
    }

    public void SetHoldingItem(bool value)
    {
        _exorcist.IsHoldingItem = value;
        UpdateData();
    }

    public void Swim(InputAction.CallbackContext ctx)
    {
        throw new System.NotImplementedException();
    }

    public void Climb(InputAction.CallbackContext ctx)
    {
        throw new System.NotImplementedException();
    }

}
