using Unity.Netcode;
using UnityEngine;

public class KuntiAudio : NetworkBehaviour, IGhostAudio
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] AudioClip _screamSound, _tpSound, _atkSound;

    [Range(0, 1)][SerializeField] private float baseVolume = 0.5f;

    [ServerRpc]
    private void PlayScreamServerRpc(float volume)
    {
        PlayScreamRpc(volume);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayScreamRpc(float volume)
    {
        AudioClip clip = _screamSound;
        _audioSource.PlayOneShot(clip, volume);
    }

    public void PlayScream()
    {
        PlayScreamServerRpc(baseVolume);
    }

    [ServerRpc]
    private void PlayTeleportServerRpc(float volume)
    {
        PlayTeleportRpc(volume);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayTeleportRpc(float volume)
    {
        AudioClip clip = _tpSound;
        _audioSource.PlayOneShot(clip, volume);
    }

    public void PlayTeleport()
    {
        PlayTeleportServerRpc(baseVolume);
    }

    [ServerRpc]
    private void PlayAttackServerRpc(float volume)
    {
        PlayAttackRpc(volume);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayAttackRpc(float volume)
    {
        AudioClip clip = _atkSound;
        _audioSource.PlayOneShot(clip, volume);
    }
    public void PlayAttack()
    {
        throw new System.NotImplementedException();
    }
}
