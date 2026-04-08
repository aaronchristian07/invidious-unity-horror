using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class RitualManager : NetworkBehaviour
{
    private NetworkVariable<bool> _ritualActive = new NetworkVariable<bool>(false);
    private NetworkVariable<float> _ritualTimer = new NetworkVariable<float>(0f);
    private NetworkVariable<bool> _ritualComplete = new NetworkVariable<bool>(false);

    [SerializeField] private float ritualDuration = 120f;
    [SerializeField] private List<Plate> plates = new List<Plate>();
    [SerializeField] private GameObject ritualProgressContainer, endGamePopup;
    [SerializeField] private Slider ritualProgressSlider;
    [SerializeField] private TextMeshProUGUI resultLabel;

    private List<string> _requiredItemNames = new List<string>();
    private Clock _clock;
    private const float GameEndTime = 18000f;

    private float _checkInterval = 1f;
    private float _checkTimer = 0f;

    public bool RitualActive => _ritualActive.Value;

    public override void OnNetworkSpawn()
    {
        _clock = FindFirstObjectByType<Clock>();

        _ritualActive.OnValueChanged += OnRitualActiveChanged;
    }

    public override void OnNetworkDespawn()
    {
        _ritualActive.OnValueChanged -= OnRitualActiveChanged;
    }

    private void Start()
    {
        if (ritualProgressSlider != null)
            ritualProgressSlider.maxValue = ritualDuration;
    }

    public void SetRequiredItems(List<string> requiredItemNames)
    {
        if (!IsServer) return;
        _requiredItemNames = requiredItemNames;
        Debug.Log("[RitualManager] Required items set: " + string.Join(", ", _requiredItemNames));
    }

    private void Update()
    {
        if (!IsServer) return;

        Debug.Log("[ritual] update - active: " + _ritualActive.Value);
        if (_ritualActive.Value && !_ritualComplete.Value)
        {
            _ritualTimer.Value += Time.deltaTime;
            BroadcastRitualDurationClientRpc(_ritualTimer.Value);

            if (_ritualTimer.Value >= ritualDuration)
            {
                OnRitualSuccess();
                return;
            }
        }

        _checkTimer += Time.deltaTime;
        if (_checkTimer >= _checkInterval)
        {
            _checkTimer -= _checkInterval;
            CheckPlates();
        }
    }

    [ClientRpc]
    private void BroadcastRitualDurationClientRpc(float value)
    {
        ritualProgressSlider.value = value;
    }


    public void CheckPlates()
    {
        //if (_ritualActive.Value || _ritualActive.Value) return; 
        if (_ritualComplete.Value) return;
        if (_requiredItemNames.Count == 0) return;

        List<string> itemsOnPlates = new List<string>();
        foreach (Plate plate in plates)
        {
            if (!plate.IsFilled) continue;
            Item item = plate.GetHeldItem();
            if (item != null)
            {
                itemsOnPlates.Add(item.ItemName);
                Debug.Log("[ritual] added: " + item.ItemName);
            }
        }

        Debug.Log("[RitualManager] Items on plates: " + string.Join(", ", itemsOnPlates));

        bool allPresent = true;
        foreach (string required in _requiredItemNames)
        {
            if (!itemsOnPlates.Contains(required))
            {
                allPresent = false;
                Debug.Log("[Ritual] not all items present");
                if (_ritualActive.Value) OnPlateDisturbed();
                break;
            }
        }

        if (allPresent && !_ritualActive.Value)
        {
            Debug.Log("[RitualManager] starting ritual");
            StartRitual();
        }
    }

    private void StartRitual()
    {
        if (!IsServer) return;

        _ritualActive.Value = true;
        PlayRitualSoundClientRpc();
    }

    private void OnRitualSuccess()
    {
        _ritualActive.Value = false;
        _ritualComplete.Value = true;
        Debug.Log("[RitualManager] ritual complete. eexorcists win");
        GameEndClientRpc(true);
    }

    public void OnGameTimeExpired()
    {
        if (!IsServer || _ritualComplete.Value) return;
        _ritualActive.Value = false;
        Debug.Log("[RitualManager] time expired. ghosts win.");
        GameEndClientRpc(false);
        BroadcastRitualResultClientRpc(false);
    }

    private void OnPlateDisturbed()
    {
        Debug.Log("[ritual] received disturb");
        if (!IsServer) return;
        Debug.Log("[ritual] server handling disturb");
        if (_ritualActive.Value)
        {
            _ritualActive.Value = false;
            //_ritualTimer.Value = 0f;
            Debug.Log("[RitualManager] ritual disrupted");
        }
    }

    private void OnRitualActiveChanged(bool previous, bool current)
    {
        if (ritualProgressContainer == null) return;
        if (current) ritualProgressContainer.SetActive(current);
        Debug.Log("[RitualManager] Ritual active: " + current);
    }

    public float GetRitualProgress()
    {
        if (ritualDuration <= 0) return 0f;
        return _ritualTimer.Value / ritualDuration;
    }

    public bool IsRitualActive => _ritualActive.Value;
    public bool IsRitualComplete => _ritualComplete.Value;

    [ClientRpc]
    private void PlayRitualSoundClientRpc()
    {
        Debug.Log("[RitualManager] playing sound");
        // play ritual audio
    }


    [ClientRpc]
    private void GameEndClientRpc(bool exorcistsWin)
    {
        Debug.Log("[RitualManager] game ended. exorcists win: " + exorcistsWin);
        endGamePopup.SetActive(true);
        BroadcastRitualResultClientRpc(true);

        if (StartGame.IsSingleplayer)
        {
            GlobalPlayerData.Instance.AddSingleMatch();
            GlobalPlayerData.Instance.AddExp(1 / GlobalPlayerData.Instance.Level);
        }
        else
        {
            GlobalPlayerData.Instance.AddMultiMatch();
            GlobalPlayerData.Instance.AddExp(1 / GlobalPlayerData.Instance.Level);
        }
    }

    [ClientRpc]
    private void BroadcastRitualResultClientRpc(bool result)
    {
        if (result)
            resultLabel.text = SuccessText();
        else
            resultLabel.text = FailedText();
    }

    private string SuccessText()
    {
        var sb = new StringBuilder();
        //sb.Append("<color=green>Success</green>");
        sb.Append("<color=green>Success");

        return sb.ToString();
    }

    private string FailedText()
    {
        var sb = new StringBuilder();
        //sb.Append("<color=red>Failed</red>");
        sb.Append("<color=red>Failed");

        return sb.ToString();
    }
}