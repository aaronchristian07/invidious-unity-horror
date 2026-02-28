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
    public NetworkVariable<Exorcist> exorcistStates = new NetworkVariable<Exorcist>(
        default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server
    );
    private Climber climber;
    public Entity entity { get; private set; }
    private EntityManager entityManager;

    private CharacterController charController;
    //private Camera cam;
    private Animator animator;

    private Vector2 inputDirection;
    private Vector3 moveDirection, velocity;
    private float y_velocity, currentSpeed;

    //private bool isCrouching, isSprinting, isSwimming, isHoldingItem;
    private LocalTransform localTransform;

    public override void OnNetworkSpawn()
    {
        var input = GetComponent<PlayerInput>();
        var world = World.DefaultGameObjectInjectionWorld;
        entityManager = world.EntityManager;

        exorcistStates.OnValueChanged += (oldState, newState) =>
        {
            exorcist = newState;
            entityManager.SetComponentData(entity, exorcist);
        };
        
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
                isClimbing = false
            });

            climber = entityManager.GetComponentData<Climber>(entity);
            localTransform = entityManager.GetComponentData<LocalTransform>(entity);
        }

        if (IsOwner)
        {
            enabled = true;

            if (input != null)
            {
                input.enabled = true;

            }

            cam.gameObject.SetActive(true);
            charController = gameObject.GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
        }

        else
        {
            enabled = false;

            if (input != null)
            {
                input.enabled = false;
            }

            cam.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!IsOwner) return;

        ReadData();
        UpdateAnimation();
        MoveCharacter();

        //UpdateData()
        //entityManager.SetComponentData(entity, exorcistStates.Value);

        localTransform.Position = transform.position;
        entityManager.SetComponentData(entity, localTransform);
    }

    private void UpdateData()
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

    private void ReadData()
    {
        //exorcist = entityManager.GetComponentData<Exorcist>(entity);
        //exorcistStates.Value = exorcist;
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
            if (exorcist.IsSprinting)
            {
                Debug.Log("sprinting");
                targetSpeed = BaseSpeed * SprintMultiplier;
            }
            else if (exorcist.IsCrouching)
            {
                Debug.Log("crouching");
                targetSpeed = BaseSpeed * CrouchMultiplier;
            }
            else if (exorcist.IsSwimming)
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
            Debug.Log("climbing");
            SetStates(sprinting: false);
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

        bool isSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded &&
            !exorcist.IsCrouching &&
            !exorcist.IsHoldingItem
        );
        SetStates(sprinting: isSprinting);
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        bool isCrouching = (
            (ctx.started || ctx.performed) &&
            !exorcist.IsSprinting
        );
        SetStates(crouching: isCrouching);
    }

    public void SetSwimming(bool value)
    {
        bool isSwimming = value;
        SetStates(swimming: isSwimming);
    }

    public void SetHoldingItem(bool value)
    {
        bool isHoldingItem = value;
        Debug.Log("controller holding item " + isHoldingItem);
        SetStates(holdingItem: isHoldingItem);
    }

    public void SetStates(bool? sprinting = null, bool? crouching = null, bool? swimming = null, bool? holdingItem = null)
    {
        if (sprinting != null) exorcist.IsSprinting = (bool)sprinting;
        if (crouching != null) exorcist.IsCrouching = (bool)crouching;
        if (swimming != null) exorcist.IsSwimming = (bool)swimming;
        if (holdingItem != null) exorcist.IsHoldingItem = (bool)holdingItem;

        if (exorcist.IsHoldingItem) exorcist.IsSprinting = false;

        if (IsServer)
        {
            exorcistStates.Value = exorcist;
            Debug.Log("admin");
        }
        else
        {
            UpdateStatesServerRpc();
            Debug.Log("client");
        }
    }

    [ServerRpc]
    private void UpdateStatesServerRpc()
    {
        exorcistStates.Value = exorcist;
    }
}
