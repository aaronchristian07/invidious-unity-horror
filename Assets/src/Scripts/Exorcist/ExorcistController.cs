using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : MonoBehaviour
{
    [SerializeField] public float BaseSpeed, JumpPower, SprintMultiplier, Acceleration, CrouchMultiplier;
    private Exorcist exorcist;
    private Climber climber;
    private Entity entity;
    private EntityManager entityManager;

    private CharacterController charController;
    private Camera cam;

    private Vector2 inputDirection;
    private Vector3 moveDirection, velocity;
    private float y_velocity, currentSpeed;

    private bool isCrouching, isSprinting;
    private LocalTransform localTransform;

    void Start()
    {
        charController = gameObject.GetComponent<CharacterController>();
        cam = Camera.main;
        var world = World.DefaultGameObjectInjectionWorld;
        var system = world.GetExistingSystemManaged<ExorcistEntitySystem>();
        entityManager = world.EntityManager;
        entity = system.ExorcistEntity;
        exorcist = entityManager.GetComponentData<Exorcist>(entity);
        climber = entityManager.GetComponentData<Climber>(entity);
        localTransform = entityManager.GetComponentData<LocalTransform>(entity);
    }

    void Update()
    {
        ReadData();
        MoveCharacter();

        UpdateData();
        entityManager.SetComponentData(entity, exorcist);
        entityManager.SetComponentData(entity, localTransform);

    }

    private void UpdateData()
    {
        exorcist.IsCrouching = isCrouching;
        exorcist.IsSprinting = isSprinting;
        localTransform.Position = transform.position;
    }

    private void ReadData()
    {
        climber = entityManager.GetComponentData<Climber>(entity);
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

        if (climber.canClimb == false)
        {
            ApplyGravity();

            // calculate speed
            float targetSpeed = BaseSpeed;
            if (isSprinting)
            {
                targetSpeed = BaseSpeed * SprintMultiplier;
            }
            if (isCrouching)
            {
                targetSpeed = BaseSpeed * CrouchMultiplier;
            }
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Acceleration * Time.deltaTime);

            // move
            moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
            velocity = moveDirection * currentSpeed;
        }
        else
        {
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
        if (charController.isGrounded && ctx.started)
        {
            // v2 = u2 - 2gh
            y_velocity += Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * JumpPower);
            moveDirection.y = y_velocity;
        }
    }

    public void Sprint(InputAction.CallbackContext ctx)
    {
        if (exorcist.IsHoldingItem) return;

        isSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded &&
            !isCrouching
        );
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        isCrouching = (
            (ctx.started || ctx.performed)
            && !isSprinting
        );
    }
}
