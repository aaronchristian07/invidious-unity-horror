using UnityEngine;
using Unity.Netcode;
using TMPro;

public class Clock : NetworkBehaviour
{
    private NetworkVariable<float> _totalInGameSeconds = new NetworkVariable<float>(
        82800f, // 11:00 PM (23 * 3600)
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private int _hours;
    private int _minutes;
    private bool _isMorning;
    private float _clockMultiplier;
    private const float fiveAM = 18000f;
    private bool _gameEndTriggered = false;
    private int _daysPassed = 0;

    [SerializeField] private TextMeshProUGUI clockText;

    public override void OnNetworkSpawn()
    {
        _clockMultiplier = 30f;
    }

    void Update()
    {
        if (IsServer)
        {
            _totalInGameSeconds.Value += Time.deltaTime * _clockMultiplier;

            if (_totalInGameSeconds.Value >= 86400f)
            {
                _totalInGameSeconds.Value = 0f;
                _daysPassed++;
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
}
