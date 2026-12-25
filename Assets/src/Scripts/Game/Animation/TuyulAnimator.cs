using UnityEngine;

public class TuyulAnimator : AnimatorManager
{   
    public struct TuyulAnimationStatesDto : IAnimationDto
    {
        public Vector2 inputDirection;
        public float speed;
        public bool isHolding;
    }

    public override void UpdateAnimations(IAnimationDto dto)
    {
        if (dto is TuyulAnimationStatesDto tuyulDto)
        {
            // movement
            animator.SetFloat("moveX", tuyulDto.inputDirection.x);
            animator.SetFloat("moveY", tuyulDto.inputDirection.y);

            float animatorSpeed;
            animatorSpeed = (tuyulDto.inputDirection == Vector2.zero) ? 0 : tuyulDto.speed;
            animator.SetFloat("speed", animatorSpeed);

            // states
            animator.SetBool("isHolding", tuyulDto.isHolding);
        }
    }
    public void PlayAttackAnimation() => animator.SetTrigger("triggerAttack");
}
