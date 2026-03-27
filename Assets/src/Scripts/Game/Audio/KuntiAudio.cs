using UnityEngine;

public class KuntiAudio : AudioManager, IGhostAudio
{
    [SerializeField] AudioClip _screamSound;

    protected override void Update()
    {
        return;
    }

    public override void HandleSounds(ISoundDto dto)
    {
        throw new System.NotImplementedException();
    }

    protected override void InitializePlayerLink()
    {
        throw new System.NotImplementedException();
    }

    protected override void ReadData()
    {
        throw new System.NotImplementedException();
    }

    public void PlayScream()
    {
        SetClipToBePlayed(_screamSound);
        PlaySoundServerRpc(baseVolume);
    }
}
