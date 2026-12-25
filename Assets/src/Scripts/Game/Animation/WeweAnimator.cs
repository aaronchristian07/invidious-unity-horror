using UnityEngine;

public class WeweAnimator : AnimatorManager
{   
    public struct WeweAnimationStatesDto : IAnimationDto
    {
        public Vector2 inputDirection;
        public float speed;
        public bool isHolding;
    }

    public override void UpdateAnimations(IAnimationDto dto)
    {
        if (dto is WeweAnimationStatesDto weweDto)
        {
            // movement
            animator.SetFloat("moveX", weweDto.inputDirection.x);
            animator.SetFloat("moveY", weweDto.inputDirection.y);

            float animatorSpeed;
            animatorSpeed = (weweDto.inputDirection == Vector2.zero) ? 0 : weweDto.speed;
            animator.SetFloat("speed", animatorSpeed);

            // states
            animator.SetBool("isHolding", weweDto.isHolding);
        }
    }

    public void PlayAttackAnimation() => animator.SetTrigger("triggerAttack");
}
