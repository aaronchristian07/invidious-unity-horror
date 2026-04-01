using UnityEngine;

public class ExorcistAnimator : AnimatorManager
{
    private FallDamageHandler _fallDamageHandler;

    private bool _isFalling;
    private bool _jumped;

    public struct ExorcistAnimationStatesDto: IAnimationDto
    {
        public Vector2 inputDirection;
        public Vector3 velocity;
        public int health;
        public float speed;
        public bool isCrouching, isHoldingItem, isClimbing, isSwimming, isBeingHeld;
    }

    protected override void Awake()
    {
        base.Awake();
        _fallDamageHandler = GetComponent<FallDamageHandler>();
        _jumped = false;
    }

    public override void UpdateAnimations(IAnimationDto dto)
    {
        if (dto is ExorcistAnimationStatesDto exoDto)
        {
            // movement
            animator.SetFloat("moveX", exoDto.inputDirection.x);
            animator.SetFloat("moveY", exoDto.inputDirection.y);

            float animatorSpeed;
            animatorSpeed = (exoDto.inputDirection == Vector2.zero) ? 0 : exoDto.speed;
            animator.SetFloat("speed", animatorSpeed);

            float fallDistance = _fallDamageHandler.GetFallDistance();
            bool isGrounded = _fallDamageHandler.GetIsGrounded();
            _isFalling = fallDistance >= 1.5f && !isGrounded && !exoDto.isClimbing;
            animator.SetBool("isFalling", _isFalling);

            bool isJumping = exoDto.velocity.y > 0;
            HandleJump(isJumping);

            // states
            animator.SetBool("isCrouching", exoDto.isCrouching);
            animator.SetBool("isHoldingItem", exoDto.isHoldingItem);
            animator.SetBool("isClimbing", exoDto.isClimbing);
            animator.SetBool("isSwimming", exoDto.isSwimming && !exoDto.isClimbing);
            animator.SetBool("isBeingHeld", exoDto.isBeingHeld);

            // variant
            animator.SetInteger("health", exoDto.health);
        }
    }

    private void HandleJump(bool isJumping)
    {
        animator.SetBool("isJumping", isJumping);
        if (!_jumped) _jumped = true;

        if (_fallDamageHandler.GetIsGrounded())
        {
            _jumped = false;
        }
    }
}
