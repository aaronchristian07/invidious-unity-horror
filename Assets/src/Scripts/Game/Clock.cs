using UnityEngine;
using Unity.Netcode;
using TMPro;
using static PhaseManager;
using UnityEngine.UI;

public class Clock : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI clockText;
    [SerializeField] private GameObject lastMinuteContainer;
    [SerializeField] private Slider lastMinuteSlider;
    
    private NetworkVariable<float> _totalInGameSeconds = new NetworkVariable<float>(
        82800f, // 11:00 PM (23 * 3600)
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private PhaseManager phaseManager;

    private int _hours;
    private int _minutes;
    private bool _isMorning;
    private float _clockMultiplier;
    private const float fiveAM = 18000f;
    private bool _gameEndTriggered = false;
    private int _daysPassed = 0;

    private GamePhase CurrentPhase()
    {
        if (phaseManager == null)
        {
            Debug.LogWarning("[GhostAI] phase man null on get");
            return GamePhase.Wandering;
        }
        else
        {
            return phaseManager.GetCurrentPhase();
        }

    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetTimeServerRpc(float value, int days)
    {
        _totalInGameSeconds.Value = value;
        _daysPassed = 1;
    }

    public override void OnNetworkSpawn()
    {
        _clockMultiplier = 30f;
        lastMinuteSlider.maxValue = 60f;
        phaseManager = FindFirstObjectByType<PhaseManager>();
    }

    void Update()
    {
        if (IsServer)
        {
            if (_totalInGameSeconds.Value <= fiveAM && _daysPassed >= 1 ||
                _daysPassed == 0) _totalInGameSeconds.Value += Time.deltaTime * _clockMultiplier;

            if (_totalInGameSeconds.Value >= 86400f)
            {
                _totalInGameSeconds.Value = 0f;
                _daysPassed++;
            }

            if (_totalInGameSeconds.Value >= 3600f && (int)CurrentPhase() < 1 && _daysPassed >= 1)
            {
                phaseManager.IncrementCurrentPhaseServerRpc();
            }
            
            if (_totalInGameSeconds.Value >= 10800f && (int)CurrentPhase() < 2 && _daysPassed >= 1)
            {
                phaseManager.IncrementCurrentPhaseServerRpc();
            }
            
            if (_totalInGameSeconds.Value >= 16200f && _daysPassed >= 1)
            {
                if (!lastMinuteContainer.activeSelf) lastMinuteContainer.SetActive(true);
                lastMinuteSlider.value = _totalInGameSeconds.Value - 16200f;
            }

            if (_totalInGameSeconds.Value >= fiveAM && _daysPassed >= 1 && !_gameEndTriggered)
            {
                _gameEndTriggered = true;
                FindFirstObjectByType<RitualManager>().OnGameTimeExpired();
            }
        }

        CalculateDisplayTime();
        UpdateUI();
    }

    private void CalculateDisplayTime()
    {
        float totalSeconds = _totalInGameSeconds.Value;

        _hours = Mathf.FloorToInt(totalSeconds / 3600f);
        _minutes = Mathf.FloorToInt((totalSeconds % 3600f) / 60f);

        if (_hours >= 12)
        {
            _isMorning = false;
        }
        else
        {
            _isMorning = true;
        }
    }

    private void UpdateUI()
    {
        if (clockText == null) return;

        int displayHour = _hours % 12;
        if (displayHour == 0) displayHour = 12;

        string suffix = _isMorning ? "AM" : "PM";
        clockText.text = string.Format("{0:00}:{1:00} {2}", displayHour, _minutes, suffix);
    }

    // cheat
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void AdvanceTimePhaseServerRpc()
    {
        if (CurrentPhase() == GamePhase.Wandering)
        {
            _totalInGameSeconds.Value = 3600f;
            _daysPassed = 1;
        }
        else if (CurrentPhase() == GamePhase.Disturbing)
        {
            _totalInGameSeconds.Value = 10800f;
            _daysPassed = 1;
        }
    }
}
