using UnityEngine;

public class KuntiAnimator : AnimatorManager
{   
    public struct KuntiAnimationStatesDto : IAnimationDto
    {
        public Vector2 inputDirection;
        public float speed;
        public bool isFlying;
    }

    public override void UpdateAnimations(IAnimationDto dto)
    {
        if (dto is KuntiAnimationStatesDto kuntiDto)
        {
            // movement
            animator.SetFloat("moveX", kuntiDto.inputDirection.x);
            animator.SetFloat("moveY", kuntiDto.inputDirection.y);

            float animatorSpeed;
            animatorSpeed = (kuntiDto.inputDirection == Vector2.zero) ? 0 : kuntiDto.speed;
            animator.SetFloat("speed", animatorSpeed);

            // states
            animator.SetBool("isFlying", kuntiDto.isFlying);
        }
    }

    public void PlayAttackAnimation() => animator.SetTrigger("triggerAttack");
}
