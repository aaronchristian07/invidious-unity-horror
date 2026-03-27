using UnityEngine;

public class ExorcistAudio : AudioManager
{
    public struct ExorcistSoundStatesDto: ISoundDto
    {
        public Vector2 inputDirection;
        public bool isGrounded, isSprinting, isCrouching, isSwimming;
    }

    [SerializeField] private AudioClip[] walkSounds, swimSounds, hurtSounds;

    private ExorcistSoundStatesDto _ss;
    private UniversalMisc _misc;

    private ExorcistController _exoController;

    private float footstepTimer, swimTimer;
    private float baseStepSpeed = 0.5f;
    private int currHealth;

    [Range(0, 1)][SerializeField] private float walkVolume = 0.5f;
    [Range(0, 1)][SerializeField] private float runVolume = 1.0f;
    [Range(0, 1)][SerializeField] private float crouchVolume = 0.2f;

    protected override void Awake()
    {
        base.Awake();
        _exoController = GetComponent<ExorcistController>();
    }

    protected override void InitializePlayerLink()
    {
        _playerEntity = _exoController.PlayerEntity;
    }

    protected override void ReadData()
    {
        _misc = default;

        if (_entityManager.HasComponent<UniversalMisc>(_playerEntity))
        {
            _misc = _entityManager.GetComponentData<UniversalMisc>(_playerEntity);

            if (!_isInitialized)
            {
                currHealth = _misc.Health;
                _isInitialized = true;
            }
        }
    }
    
    public override void HandleSounds(ISoundDto dto)
    {
        if (dto is ExorcistSoundStatesDto exoDto)
        {
            _ss = exoDto;
            float dt = Time.deltaTime;

            HandleFootsteps(dt);
            HandleSwimming(dt);
            HandleHealthChange();
        }
        else
            Debug.LogWarning("AudioManager child received a variant of the ISoundDto that is invalid");
    }

    private void HandleFootsteps(float dt)
    {
        if (!_ss.isGrounded || _ss.inputDirection == Vector2.zero) return;
        
        float interval = baseStepSpeed;
        if (_ss.isSprinting) interval *= 0.6f;
        else if (_ss.isCrouching) interval *= 1.4f;

        footstepTimer -= dt;

        if (footstepTimer <= 0)
        {
            PlayFootstep(_ss.isSprinting, _ss.isCrouching);
            footstepTimer = interval;
        }
    }

    public void PlayFootstep(bool isSprinting, bool isCrouching)
    {
        if (!IsOwner) return;

        float volume = walkVolume;
        if (isSprinting) volume = runVolume;
        else if (isCrouching) volume = crouchVolume;

        SetClipToBePlayed(walkSounds[Random.Range(0, walkSounds.Length)]);

        PlaySoundServerRpc(volume);
    }

    private void HandleSwimming(float dt)
    {
        if (!_ss.isSwimming) return;

        bool isIdle = _ss.inputDirection == Vector2.zero;

        float interval = baseStepSpeed * 1.2f;
        if (_ss.isSprinting) interval *= 0.6f;
        else if (isIdle) interval *= 2f;

        swimTimer -= dt;
        
        if (swimTimer <= 0)
        {
            PlaySwimming(_ss.isSprinting, isIdle);
            swimTimer = interval;
        }
    }

    public void PlaySwimming(bool isSprinting, bool isIdle)
    {
        if (!IsOwner) return;

        float volume = walkVolume;
        if (isSprinting) volume = runVolume;
        else if (isIdle) volume = crouchVolume;

        SetClipToBePlayed(swimSounds[Random.Range(0, swimSounds.Length)]);

        PlaySoundServerRpc(volume);
    }

    private void HandleHealthChange()
    {
        if (_misc.Health != currHealth)
        {
            if (_misc.Health < currHealth)
                PlayHurt();
            else
                PlayHeal();
            
            currHealth = _misc.Health;
        }
    }

    private void PlayHurt()
    {
        if (!IsOwner) return;

        float volume = baseVolume;
        SetClipToBePlayed(hurtSounds[Random.Range(0, hurtSounds.Length)]);

        PlaySoundServerRpc(volume);
    }

    private void PlayHeal()
    {
        if (!IsOwner) return;
    }
}
