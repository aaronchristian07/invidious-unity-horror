using Unity.Cinemachine;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : Controller, IExtraMovable, IHoldable
{
    //[SerializeField] public float BaseSpeed, JumpPower, SprintMultiplier, Acceleration, CrouchMultiplier, SwimmingMultiplier;
    [SerializeField] private CinemachineCamera firstPersonCamera, thirdPersonCamera;
    private Exorcist _exorcist;
    private Climber _climber;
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
                typeof(Exorcist),
                typeof(Climber),
                typeof(LocalTransform)
            );
            entityManager.SetComponentData(entity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                IsHoldingItem = false,
                IsSwimming = false
            });
            entityManager.SetComponentData(entity, new Climber
            {
                isClimbing = true
            });

            _climber = entityManager.GetComponentData<Climber>(entity);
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

    //[ClientRpc]
    //public new void EnableControllerClientRpc()
    //{
    //    enabled = true;
    //}


    void Update()
    {
        if (!IsOwner || !enabled) return;

        ReadData();
        if (_climber.isClimbing) SetSwimming(false);
        UpdateAnimation();
        MoveCharacter();

        //UpdateData()
        //entityManager.SetComponentData(entity, exorcistStates.Value);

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
        //Exorcist newStates = exorcistStates.Value;
        
        //newStates.IsSprinting = isSprinting;
        //newStates.IsCrouching = isCrouching;
        //newStates.IsHoldingItem = isHoldingItem;
        //newStates.IsSwimming = isSwimming;
        
        //exorcistStates.Value = newStates;
        //exorcist = newStates;

        localTransform.Position = transform.position;
    }

    protected override void ReadData()
    {
        //exorcist = entityManager.GetComponentData<Exorcist>(entity);
        //exorcistStates.Value = exorcist;
        _climber = entityManager.GetComponentData<Climber>(entity);
    }

    protected override void UpdateAnimation()
    {   
        animator.SetFloat("moveX", inputDirection.x);
        animator.SetFloat("moveY", inputDirection.y);
        animator.SetBool("isSwimming", _exorcist.IsSwimming);
        animator.SetBool("isClimbing", _climber.isClimbing);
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

        if (_exorcist.IsSwimming || _climber.isClimbing) gravityEnabled = false;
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
            else if (_exorcist.IsSwimming)
            {
                targetSpeed = BaseSpeed * SwimmingMultiplier;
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

    //void ApplyGravity()
    //{
    //    Debug.Log("gravity");
    //    if (charController.isGrounded && y_velocity < 0)
    //    {
    //        y_velocity = -1f;
    //    }
    //    else
    //    {
    //        y_velocity += Physics.gravity.y * Time.deltaTime;
    //    }

    //    moveDirection.y = y_velocity;
    //}

    //void RotateCharacter(Vector3 fwdDirection)
    //{
    //    Quaternion after = Quaternion.LookRotation(fwdDirection);
    //    transform.rotation = Quaternion.Slerp(
    //        transform.rotation,
    //        after,
    //        10f * Time.deltaTime
    //    );
    //}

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

    //protected void Move(InputAction.CallbackContext ctx)
    //{
    //    inputDirection = ctx.ReadValue<Vector2>();
    //}

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (_exorcist.IsSwimming || _exorcist.IsCrouching) return;
        if (charController.isGrounded && ctx.started)
        {
            // v2 = u2 - 2gh
            Debug.Log("IsSwimming " + _exorcist.IsSwimming);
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
        SetSprinting( isSprinting );
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        bool isCrouching = (
            (ctx.started || ctx.performed) &&
            !_exorcist.IsSprinting &&
            !_exorcist.IsSwimming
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
    }

    public void SetCrouching(bool value)
    {
        _exorcist.IsCrouching= value;
    }

    public void SetSwimming(bool value)
    {
        _exorcist.IsSwimming = value;
    }

    public void SetHoldingItem(bool value)
    {
        _exorcist.IsHoldingItem = value;
    }
}
