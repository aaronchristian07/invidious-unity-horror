using Unity.Netcode;
using UnityEngine;

public class AnimatorManager : NetworkBehaviour
{
    private Animator _animator;
    private FallDamageHandler _fallDamageHandler;

    [SerializeField] private bool _isFalling;
    [SerializeField] private Vector3 _velocity;

    private bool _jumped;

    public struct ExorcistAnimationStatesDto
    {
        public Vector2 inputDirection;
        public Vector3 velocity;
        public int health;
        public float speed;
        public bool isCrouching, isHoldingItem, isClimbing, isSwimming;
    }
    
    public override void OnNetworkSpawn()
    {
        _animator = GetComponent<Animator>();
        _fallDamageHandler  = GetComponent<FallDamageHandler>();
        _jumped = false;
    }

    public void UpdateAnimations(ExorcistAnimationStatesDto dto)
    {
        // movement
        _animator.SetFloat("moveX", dto.inputDirection.x);
        _animator.SetFloat("moveY", dto.inputDirection.y);

        float animatorSpeed;
        animatorSpeed = (dto.inputDirection == Vector2.zero) ? 0 : dto.speed;
        _animator.SetFloat("speed", animatorSpeed);
        
        float fallDistance = _fallDamageHandler.GetFallDistance();
        bool isGrounded = _fallDamageHandler.GetIsGrounded();
        _isFalling = fallDistance >= 1.5f && !isGrounded && !dto.isClimbing;
        _animator.SetBool("isFalling", _isFalling);

        _velocity = dto.velocity;
        bool isJumping = dto.velocity.y > 0;
        HandleJump(isJumping);

        // states
        _animator.SetBool("isCrouching", dto.isCrouching);
        _animator.SetBool("isHoldingItem", dto.isHoldingItem);
        _animator.SetBool("isClimbing", dto.isClimbing);
        _animator.SetBool("isSwimming", dto.isSwimming);

        // variant
        _animator.SetInteger("health", dto.health);
    }

    private void HandleJump(bool isJumping)
    {
        if (!_jumped)
        {
            _animator.SetBool("isJumping", isJumping);
            _jumped = true;
        }
        else
        {
            _animator.SetBool("isJumping", isJumping);
        }

        if (_fallDamageHandler.GetIsGrounded())
        {
            _jumped = false;
        }
    }
}
