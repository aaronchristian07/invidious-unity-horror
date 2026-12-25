using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class ExorcistAudio : NetworkBehaviour
{
    public struct ExorcistSoundStatesDto : ISoundDto
    {
        public Vector2 inputDirection;
        public bool isGrounded, isSprinting, isCrouching, isSwimming;
    }

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] walkSounds, swimSounds, hurtSounds, heartbeatSounds;
    private AudioClip _clipToBePlayed;

    [Range(0, 1)][SerializeField] private float walkVolume = 0.5f;
    [Range(0, 1)][SerializeField] private float runVolume = 1.0f;
    [Range(0, 1)][SerializeField] private float crouchVolume = 0.2f;

    private Entity _playerEntity;
    private EntityManager _entityManager;
    private UniversalMisc _misc;

    private ExorcistSoundStatesDto _ss;

    private ExorcistController _exoController;

    private float footstepTimer, swimTimer, heartbeatTimer;
    private float heartbeatInterval = 1.2f;

    private float baseStepSpeed = 0.5f;
    private int currHealth;
    [SerializeField] private bool isNearGhost = false;

    private bool _isInitialized;

    [Range(0, 1)][SerializeField] private float baseVolume = 0.5f;

    [Rpc(SendTo.Owner)]
    public void SetNearGhostRpc(bool value) => isNearGhost = value;

    private void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        _isInitialized = false;
        footstepTimer = swimTimer = heartbeatTimer = 0;

        _exoController = GetComponent<ExorcistController>();
    }

    private void Update()
    {
        if (_playerEntity == Entity.Null || !_isInitialized)
        {
            InitializePlayerLink();
            if (_playerEntity == Entity.Null) return;
        }

        ReadData();
        HandleNearGhost();
    }

    private int Health => _exoController.GetHealth;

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
                currHealth = Health;
                _isInitialized = true;
            }
        }
    }

    public void HandleSounds(ISoundDto dto)
    {
        if (dto is ExorcistSoundStatesDto exoDto)
        {
            _ss = exoDto;
            float dt = Time.deltaTime;

            HandleFootsteps(dt);
            HandleSwimming(dt);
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

        PlaySwimmingServerRpc(volume);
    }

    [ServerRpc]
    private void PlaySwimmingServerRpc(float volume)
    {
        PlaySwimmingRpc(volume);
    }


    [Rpc(SendTo.Everyone)]
    private void PlaySwimmingRpc(float volume)
    {
        AudioClip clip = swimSounds[Random.Range(0, swimSounds.Length)];
        _audioSource.PlayOneShot(clip, volume);
    }

    public void PlayHurt()
    {
        PlayHurtServerRpc(baseVolume);
    }

    public void PlayHeal()
    {
        PlayHealServerRpc(baseVolume);
    }


    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlayHurtServerRpc(float volume)
    {
        PlayHurtRpc(volume);
    }


    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void PlayHealServerRpc(float volume)
    {
        PlayHealRpc(volume);
    }


    [Rpc(SendTo.Everyone)]
    private void PlayHurtRpc(float volume)
    {
        AudioClip clip = hurtSounds[Random.Range(0, hurtSounds.Length)];
        _audioSource.PlayOneShot(clip, volume);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayHealRpc(float volume)
    {
        //AudioClip clip = healSounds[Random.Range(0, healSounds.Length)];
        //_audioSource.PlayOneShot(clip, volume);
    }

    private void HandleNearGhost()
    {
        if (isNearGhost)
        {
            heartbeatTimer -= Time.deltaTime;
            if (heartbeatTimer <= 0)
            {
                AudioClip clip = heartbeatSounds[Random.Range(0, heartbeatSounds.Length)];
                if (clip == null)
                {
                    Debug.LogWarning("[exorcistAudio] heartbeat sound null");
                    return;
                }
                Debug.Log("[exorcistaudio] play heartbeat");
                _audioSource.PlayOneShot(clip, baseVolume);
                heartbeatTimer += heartbeatInterval;
            }
        }
    }
}
