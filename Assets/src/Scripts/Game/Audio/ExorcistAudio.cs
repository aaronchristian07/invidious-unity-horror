using Unity.Netcode;
using UnityEngine;

public class ExorcistAudio : NetworkBehaviour
{
    public struct ExorcistSoundStatesDto
    {
        public Vector2 inputDirection;
        public bool isGrounded, isSprinting, isCrouching, isClimbing, isSwimming;
    }

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] walkSounds;

    private ExorcistSoundStatesDto _ss;
    private float footstepTimer;
    private float baseStepSpeed = 0.5f;

    [Range(0, 1)][SerializeField] private float walkVolume = 0.5f;
    [Range(0, 1)][SerializeField] private float runVolume = 1.0f;
    [Range(0, 1)][SerializeField] private float crouchVolume = 0.2f;

    public void PlayFootstep(bool isSprinting, bool isCrouching)
    {
        if (!IsOwner) return;

        float volume = walkVolume;
        if (isSprinting) volume = runVolume;
        else if (isCrouching) volume = crouchVolume;

        PlayFootstepServerRpc(volume);
    }

    [ServerRpc]
    private void PlayFootstepServerRpc(float volume)
    {
        PlayFootstepRpc(volume);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayFootstepRpc(float volume)
    {
        AudioClip clip = walkSounds[Random.Range(0, walkSounds.Length)];
        _audioSource.PlayOneShot(clip, volume);
    }

    public void HandleSounds(ExorcistSoundStatesDto dto)
    {
        _ss = dto;
        HandleFootsteps();
    }

    private void HandleFootsteps()
    {
        if (!_ss.isGrounded || _ss.inputDirection == Vector2.zero) return;
        
        float interval = baseStepSpeed;
        if (_ss.isSprinting) interval *= 0.6f;
        else if (_ss.isCrouching) interval *= 1.4f;

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0)
        {
            PlayFootstep(_ss.isSprinting, _ss.isCrouching);
            footstepTimer = interval;
        }
    }
}
