using Unity.Cinemachine;
using Unity.Entities;
using Unity.Netcode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : NetworkBehaviour
{
    [SerializeField] public float BaseSpeed, JumpPower, SprintMultiplier, Acceleration, CrouchMultiplier, SwimmingMultiplier;
    [SerializeField] private CinemachineCamera cam;
    private Exorcist exorcist;
    private Climber climber;
    public Entity entity { get; private set; }
    private EntityManager entityManager;

    private CharacterController charController;
    //private Camera cam;
    private Animator animator;

    private Vector2 inputDirection;
    private Vector3 moveDirection, velocity;
    private float y_velocity, currentSpeed;

    private bool isCrouching, isSprinting, isSwimming, isHoldingItem;
    private LocalTransform localTransform;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            cam.gameObject.SetActive(false);
            enabled = false;
            var input = GetComponent<PlayerInput>();
            if (input != null)
            {
                input.enabled = false;
            }
        }
        else
        {
            enabled = true;
            var input = GetComponent<PlayerInput>();
            if (input != null)
            {
                input.enabled = true;
            }
            cam.gameObject.SetActive(true);
            charController = gameObject.GetComponent<CharacterController>();
            animator = GetComponent<Animator>();

            var world = World.DefaultGameObjectInjectionWorld;

            entityManager = world.EntityManager;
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
                isClimbing = false
            });

            exorcist = entityManager.GetComponentData<Exorcist>(entity);
            climber = entityManager.GetComponentData<Climber>(entity);
            localTransform = entityManager.GetComponentData<LocalTransform>(entity);
        }
    }

    void Update()
    {
        if (!IsOwner) return;

        ReadData();
        UpdateAnimation();
        MoveCharacter();

        UpdateData();
        entityManager.SetComponentData(entity, exorcist);
        entityManager.SetComponentData(entity, localTransform);
    }

    private void UpdateData()
    {
        exorcist.IsCrouching = isCrouching;
        exorcist.IsSprinting = isSprinting;
        exorcist.IsSwimming = isSwimming;
        exorcist.IsHoldingItem = isHoldingItem;
        localTransform.Position = transform.position;
    }

    private void ReadData()
    {
        exorcist = entityManager.GetComponentData<Exorcist>(entity);
        climber = entityManager.GetComponentData<Climber>(entity);
    }

    private void UpdateAnimation()
    {   
        animator.SetFloat("moveX", inputDirection.x);
        animator.SetFloat("moveY", inputDirection.y);

        float animatorSpeed;
        if (exorcist.IsSprinting) animatorSpeed = 1;
        else if (inputDirection == Vector2.zero) animatorSpeed = 0;
        else animatorSpeed = 0.5f;
        animator.SetFloat("animatorSpeed", animatorSpeed);  // idle || walk || sprint
    }

    void MoveCharacter()
    {
        // obtain move direction
        Vector3 fwdDirection = cam.transform.forward;
        Vector3 rightDirection = cam.transform.right;
        fwdDirection.y = 0;
        rightDirection.y = 0;
        fwdDirection.Normalize();
        rightDirection.Normalize();

        RotateCharacter(fwdDirection);
        
        if (!climber.isClimbing)
        {
            ApplyGravity();

            // calculate speed
            float targetSpeed = BaseSpeed;
            if (isSprinting)
            {
                targetSpeed = BaseSpeed * SprintMultiplier;
            }
            else if (isCrouching)
            {
                targetSpeed = BaseSpeed * CrouchMultiplier;
            }
            else if (isSwimming)
            {
                targetSpeed = BaseSpeed * SwimmingMultiplier;
            }
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Acceleration * Time.deltaTime);

            // move
            moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
            velocity = moveDirection * currentSpeed;
        }
        else if (climber.isClimbing)
        {
            isSprinting = false;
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

    void ApplyGravity()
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

    void RotateCharacter(Vector3 fwdDirection)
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
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (exorcist.IsSwimming || exorcist.IsCrouching) return;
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
        if (exorcist.IsHoldingItem || exorcist.IsCrouching) return;

        isSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded
        );
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        isCrouching = (
            (ctx.started || ctx.performed)
            && !isSprinting
        );
    }

    public void SetSwimming(bool value)
    {
        isSwimming = value;
    }

    public void SetHoldingItem(bool value)
    {
        isHoldingItem = value;
    }
}
