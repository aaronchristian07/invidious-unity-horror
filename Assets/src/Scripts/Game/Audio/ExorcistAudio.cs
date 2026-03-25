using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class ExorcistAudio : NetworkBehaviour
{
    public struct ExorcistSoundStatesDto
    {
        public Vector2 inputDirection;
        public bool isGrounded, isSprinting, isCrouching, isSwimming;
    }

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] walkSounds;
    [SerializeField] private AudioClip[] swimSounds;
    [SerializeField] private AudioClip[] hurtSounds;

    private AudioClip _clipToBePlayed;

    private Entity _playerEntity;
    private EntityManager _entityManager;
    private ExorcistSoundStatesDto _ss;
    private UniversalMisc _misc;

    private ExorcistController _exoController;

    private float footstepTimer, swimTimer;
    private float baseStepSpeed = 0.5f;
    private int currHealth;

    private bool _isInitialized;

    [Range(0, 1)][SerializeField] private float baseVolume = 0.5f;

    [Range(0, 1)][SerializeField] private float walkVolume = 0.5f;
    [Range(0, 1)][SerializeField] private float runVolume = 1.0f;
    [Range(0, 1)][SerializeField] private float crouchVolume = 0.2f;

    private void Awake()
    {
        _exoController = GetComponent<ExorcistController>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        _isInitialized = false;
    }

    private void Update()
    {
        if (_playerEntity == Entity.Null || !_isInitialized)
        {
            InitializePlayerLink();
            if (_playerEntity == Entity.Null) return;
        }

        ReadData();
    }

    private void InitializePlayerLink()
    {
        _playerEntity = _exoController.PlayerEntity;
    }

    private void ReadData()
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

    public void HandleSounds(ExorcistSoundStatesDto dto)
    {
        _ss = dto;
        float dt = Time.deltaTime;

        HandleFootsteps(dt);
        HandleSwimming(dt);
        HandleHealthChange();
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

        _clipToBePlayed = walkSounds[Random.Range(0, walkSounds.Length)];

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

        _clipToBePlayed = swimSounds[Random.Range(0, swimSounds.Length)];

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
        _clipToBePlayed = hurtSounds[Random.Range(0, hurtSounds.Length)];

        PlaySoundServerRpc(volume);
    }

    private void PlayHeal()
    {
        if (!IsOwner) return;
    }

    [ServerRpc]
    private void PlaySoundServerRpc(float volume)
    {
        PlaySoundRpc(volume); 
    }

    [Rpc(SendTo.Everyone)]
    private void PlaySoundRpc(float volume)
    {
        _audioSource.PlayOneShot(_clipToBePlayed, volume);
    }
}
