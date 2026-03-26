using Unity.Netcode;
using UnityEngine;

public abstract class AnimatorManager : NetworkBehaviour
{
    public interface IAnimationDto { }

    protected Animator animator;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public abstract void UpdateAnimations(IAnimationDto dto);
}
