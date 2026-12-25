using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerUsernameSync : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI ingameUsernameLabel;

    public NetworkVariable<FixedString32Bytes> PlayerName = new(
        "ALEEN", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        PlayerName.OnValueChanged += (oldVal, newVal) => UpdateNameDisplay(newVal);

        RefreshUsername();
        UpdateNameDisplay(PlayerName.Value);
    }

    private void UpdateNameDisplay(FixedString32Bytes name)
    {
        ingameUsernameLabel.text = name.ToString();
    }

    private void RefreshUsername()
    {
        if (IsOwner && GlobalPlayerData.Instance != null)
        {
            PlayerName.Value = GlobalPlayerData.Instance.LocalUsername;
            UpdateNameDisplay(PlayerName.Value);
        }
    }
}
