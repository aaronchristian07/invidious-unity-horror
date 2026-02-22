using Unity.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : MonoBehaviour
{
    [SerializeField] public float BASE_SPEED, JUMP_POWER, SPRINT_MULTIPLIER, ACCELERATION, CROUCH_MULTIPLIER;
    private Exorcist exorcist;
    private CharacterController charController;
    private Camera cam;
    private Entity entity;
    private EntityManager entityManager;

    private Vector2 inputDirection;
    private Vector3 moveDirection, horizontalVelocity, velocity;

    private float y_velocity;
    private float currentSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charController = gameObject.GetComponent<CharacterController>();
        cam = Camera.main;
        //exorcist = GetComponent<ExorcistComponent>();
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        entity = entityManager.CreateEntity(typeof(Exorcist));
        exorcist = entityManager.GetComponentData<Exorcist>(entity);
    }

    // Update is called once per frame
    void Update()
    {
        MoveCharacter();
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

        moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;

        ApplyGravity();
        RotateCharacter(fwdDirection);

        // calculate speed
        float targetSpeed = BASE_SPEED;
        if (exorcist.IsSprinting)
        {
            targetSpeed = BASE_SPEED * SPRINT_MULTIPLIER;
        }
        if (exorcist.IsCrouching)
        {
            targetSpeed = BASE_SPEED * CROUCH_MULTIPLIER;
        }
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, ACCELERATION * Time.deltaTime);

        // move
        horizontalVelocity = moveDirection * currentSpeed;
        velocity = horizontalVelocity;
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
            y_velocity += Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * JUMP_POWER);
            moveDirection.y = y_velocity;
        }
    }

    public void Sprint(InputAction.CallbackContext ctx)
    {
        if (exorcist.IsHoldingItem) return;

        //exorcist.SetSprinting(
        exorcist.IsSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded &&
            !exorcist.IsCrouching
        );
        entityManager.SetComponentData(entity, exorcist);
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        //exorcist.SetCrouching(
        exorcist.IsCrouching = (
            (ctx.started || ctx.performed)
            && !exorcist.IsSprinting
        );
        entityManager.SetComponentData(entity, exorcist);
    }
}
