using Unity.Cinemachine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : Controller, IExtraMover, IClimber, IHolder, ISwimmer
{
    [SerializeField] private CinemachineCamera firstPersonCamera, thirdPersonCamera;
    private ExorcistInventory _inventory;
    private ExorcistAudio _exoAudio;
    
    private Exorcist _exorcist;
    private Climber _climber;
    private Swimmer _swimmer;
    private LocalTransform localTransform;

    private Vector2 firstPersonCameraRotation, playerTargetRotation;
    private float lookSenstivity, lookLimit;

    void Awake()
    {
        charController = gameObject.GetComponent<CharacterController>();
        animatorManager = GetComponent<AnimatorManager>();
        _inventory = GetComponent<ExorcistInventory>();
        _exoAudio = GetComponent<ExorcistAudio>();
    }

    public override void OnNetworkSpawn()
    {
        Vector3 spawnPos = new Vector3(26f, 10f, 38f);
        transform.position = spawnPos;

        if (charController != null) charController.enabled = false;

        var input = GetComponent<PlayerInput>();
        var world = World.DefaultGameObjectInjectionWorld;
        entityManager = world.EntityManager;

        if (IsOwner || IsServer)
        {
            PlayerEntity = entityManager.CreateEntity(
                typeof(UniversalMisc),
                typeof(Exorcist),
                typeof(Climber),
                typeof(Swimmer),
                typeof(LocalTransform)
            );
            entityManager.SetComponentData(PlayerEntity, new LocalTransform
                {
                    Position = new float3(spawnPos.x, spawnPos.y, spawnPos.z),
                    Rotation = quaternion.identity,
                    Scale = 1f
                }
            );
            entityManager.SetComponentData(PlayerEntity, new UniversalMisc
            {
                Health = 3,
                MaxHealth = 3,
                IsMoving = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                IsHoldingItem = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Climber
            {
                IsClimbing = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Swimmer
            {
                SwimmingSpeedMultiplier = 0.8f,
                Breath = 50f,
                MaxBreath = 50f,
                IsSwimming = false,
                BreathlessTime = 0f,
                WaterVolumeCount = 0,
            });

            ReadData();
        }

        if (charController != null) charController.enabled = true;
        firstPersonCamera.gameObject.SetActive(false);
        
        if (IsOwner)
        {
            if (input != null) input.enabled = true;

            thirdPersonCamera.gameObject.SetActive(true);
            lookSenstivity = 0.1f;
            lookLimit = 89f;
            firstPersonCameraRotation = playerTargetRotation = Vector2.zero;
            gravityEnabled = false;
        }

        else
        {
            if (input != null) input.enabled = false;

            thirdPersonCamera.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!IsOwner || !IsLevelLoaded || charController == null) return;

        ReadData();
        MoveCharacter();
        HandleSound();
        UpdateAnimation();

        localTransform.Position = new float3(
            transform.position.x,
            transform.position.y,
            transform.position.z
        );
        localTransform.Rotation = transform.rotation;
        localTransform.Scale = 1f;
        entityManager.SetComponentData(PlayerEntity, localTransform);
    }

    private void LateUpdate()
    {
        if (!IsOwner || !IsLevelLoaded || charController == null) return;
        UpdateFirstPersonCamera();
    }
    private void HandleSound()
    {
        _exoAudio.HandleSounds(
            new ExorcistAudio.ExorcistSoundStatesDto
            {
                inputDirection = inputDirection,
                isGrounded = charController.isGrounded,
                isSprinting = _exorcist.IsSprinting,
                isCrouching = _exorcist.IsCrouching,
                isSwimming = _swimmer.IsSwimming,
            }
        );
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

    protected override void UpdateData()
    {
        entityManager.SetComponentData(PlayerEntity, _misc);
        entityManager.SetComponentData(PlayerEntity, _exorcist);
        entityManager.SetComponentData(PlayerEntity, _climber);
        entityManager.SetComponentData(PlayerEntity, _swimmer);
        //localTransform.Position = transform.position;
        //entityManager.SetComponentData(PlayerEntity, localTransform);
    }

    protected override void ReadData()
    {
        _misc = entityManager.GetComponentData<UniversalMisc>(PlayerEntity);
        _climber = entityManager.GetComponentData<Climber>(PlayerEntity);
        _swimmer = entityManager.GetComponentData<Swimmer>(PlayerEntity);
    }

    protected override void UpdateAnimation()
    {
        animatorManager.UpdateAnimations(
            new AnimatorManager.ExorcistAnimationStatesDto
            {
                inputDirection = inputDirection,
                velocity = velocity,
                health = _misc.Health,
                speed = currentSpeed,
                isCrouching = _exorcist.IsCrouching,
                isHoldingItem = _exorcist.IsHoldingItem,
                isClimbing = _climber.IsClimbing,
                isSwimming = _swimmer.IsSwimming,
            }
        );
    }

    public override void MoveCharacter()
    {
        if (!IsLevelLoaded)
        {
            velocity = Vector3.zero;
            return;
        }

        // obtain move direction
        Vector3 fwdDirection, rightDirection;

        if (isThirdPerson)
        {
            fwdDirection = thirdPersonCamera.transform.forward;
            rightDirection = thirdPersonCamera.transform.right;
        }
        else
        {
            fwdDirection = firstPersonCamera.transform.forward;
            rightDirection = firstPersonCamera.transform.right;
        }

        fwdDirection.y = rightDirection.y = 0;
        fwdDirection.Normalize();
        rightDirection.Normalize();

        RotateCharacter(fwdDirection);

        if (_swimmer.IsSwimming || _climber.IsClimbing) gravityEnabled = false;
        else gravityEnabled = true;

        if (gravityEnabled) ApplyGravity();

        if (!_climber.IsClimbing)
        {
            // calculate speed
            float targetSpeed = BaseSpeed;
            if (_misc.Health <= 2) targetSpeed *= 0.6f;
            if (_exorcist.IsSprinting)
            {
                targetSpeed *= SprintMultiplier;
            }
            else if (_exorcist.IsCrouching)
            {
                targetSpeed *= CrouchMultiplier;
            }
            else if (_swimmer.IsSwimming)
            {
                targetSpeed *= _swimmer.SwimmingSpeedMultiplier;
            }
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Acceleration * Time.deltaTime);

            // move
            moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
            velocity = moveDirection * currentSpeed;
        }
        else if (_climber.IsClimbing)
        {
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

    private bool isThirdPerson => thirdPersonCamera.gameObject.activeSelf;

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _swimmer.IsSwimming || _exorcist.IsCrouching) return;
        if (charController.isGrounded && ctx.started)
        {
            // v2 = u2 - 2gh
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
            inputDirection != Vector2.zero &&
            !_exorcist.IsCrouching &&
            !_exorcist.IsHoldingItem &&
            _misc.Health > 2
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
    public void ToggleTorch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (ctx.started)
        {
            if (_inventory.IsHoldingTorch)
            {
                Debug.Log("remove torch");
                _inventory.RemoveTorch();
                SetHoldingItem(false);
            }
            else if (!_inventory.GetSlotOccupied(0) && !_swimmer.IsSwimming && !_climber.IsClimbing)
            {
                Debug.Log("hold torch");
                _inventory.HoldTorch();
                SetHoldingItem(true);
            }
        }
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

    public void ApplyDamageFromFall(int amount)
    {
        _misc.Health -= amount;
        _misc.Health = Mathf.Max(0, _misc.Health);
        UpdateData();
    }
}
