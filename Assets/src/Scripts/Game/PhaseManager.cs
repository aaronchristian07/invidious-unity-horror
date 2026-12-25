using Unity.Netcode;
using UnityEngine;

public class PhaseManager : NetworkBehaviour
{
    //public static PhaseManager Instance { get; private set; }
    public enum GamePhase
    {
        Wandering,
        Disturbing,
        Hunting
    }

    private NetworkVariable<GamePhase> CurrentPhase = new NetworkVariable<GamePhase> { Value = GamePhase.Wandering };
    
    public GamePhase GetCurrentPhase() => CurrentPhase.Value;
    
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetCurrentPhaseServerRpc(GamePhase newPhase) => CurrentPhase.Value = newPhase;

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void IncrementCurrentPhaseServerRpc() => CurrentPhase.Value = (GamePhase)((int)CurrentPhase.Value + 1);


    private AudioSource _audioSource;
    private Clock _clock;
    
    private void Awake()
    {
        //if (Instance != null && Instance != this)
        //{
        //    Destroy(gameObject);
        //    return;
        //}
        //Instance = this;

        _audioSource = GetComponent<AudioSource>();
    }

    public override void OnNetworkSpawn()
    {
        CurrentPhase.OnValueChanged += (oldPhase, newPhase) => OnPhaseChange(oldPhase, newPhase);
    }

    public override void OnNetworkDespawn()
    {
        CurrentPhase.OnValueChanged -= OnPhaseChange;
    }

    private void Start()
    {
        _clock = FindFirstObjectByType<Clock>();
    }

    private void OnPhaseChange(GamePhase oldPhase, GamePhase newPhase)
    {
        if (IsServer)
        {
            PlayPhaseChangeSoundClientRpc();
            Debug.Log("[PhaseManager] DEMONLORD, current phase: " + CurrentPhase.Value.ToString() + " " + newPhase);
            
            GhostAIController[] ghostAIs = FindObjectsByType<GhostAIController>(FindObjectsSortMode.None);
            if (ghostAIs != null && ghostAIs.Length > 0)
            {
                for (int i = 0; i < ghostAIs.Length; i++)
                {
                    ghostAIs[i].SignalPhaseChange();
                }
            }
            else
            {
                Debug.Log($"[phasemanager] {ghostAIs == null} {ghostAIs.Length}");
            }
        }
    }

    [ClientRpc]
    private void PlayPhaseChangeSoundClientRpc()
    {
        _audioSource.Play();
    }
}
