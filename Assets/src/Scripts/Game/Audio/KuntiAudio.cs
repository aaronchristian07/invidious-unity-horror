using Unity.Netcode;
using UnityEngine;

public class KuntiAudio : NetworkBehaviour, IGhostAudio
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] AudioClip _screamSound;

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
}
