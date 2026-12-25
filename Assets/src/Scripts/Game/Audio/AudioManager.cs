using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public abstract class AudioManager : NetworkBehaviour
{
    public interface ISoundDto { }

    [SerializeField] protected AudioSource _audioSource;

    private AudioClip _clipToBePlayed;

    protected Entity _playerEntity;
    protected EntityManager _entityManager;
    
    protected bool _isInitialized;

    [Range(0, 1)][SerializeField] protected float baseVolume = 0.5f;

    protected virtual void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        _isInitialized = false;
    }

    protected virtual void Update()
    {
        if (_playerEntity == Entity.Null || !_isInitialized)
        {
            InitializePlayerLink();
            if (_playerEntity == Entity.Null) return;
        }

        ReadData();
    }

    protected abstract void InitializePlayerLink();

    protected abstract void ReadData();

    public abstract void HandleSounds(ISoundDto dto);

    [ServerRpc]
    protected void PlaySoundServerRpc(float volume)
    {
        PlaySoundRpc(volume);
    }

    [Rpc(SendTo.Everyone)]
    protected void PlaySoundRpc(float volume)
    {
        _audioSource.PlayOneShot(_clipToBePlayed, volume);
    }

    public void SetClipToBePlayed(AudioClip clip) => _clipToBePlayed = clip;
}
