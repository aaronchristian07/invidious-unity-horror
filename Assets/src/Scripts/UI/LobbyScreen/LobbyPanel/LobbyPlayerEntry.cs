using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private Button kickButton;

    private string playerId;
    private LobbyManager lobbyManager;

    private void Awake()
    {
        lobbyManager = GetComponent<LobbyManager>();
    }

    public void Setup(string name, string id, bool isHost, LobbyManager manager)
    {
        playerNameText.text = name;
        playerId = id;
        lobbyManager = manager;
        kickButton.gameObject.SetActive(isHost && id != Unity.Services.Authentication.AuthenticationService.Instance.PlayerId);
    }

    public void OnKickClicked()
    {
        if (lobbyManager != null)
        {
            lobbyManager.KickPlayer(playerId);
        }
    }

    public void SetPlayerName(string name)
    {
        playerNameText.text = name;
        Debug.Log("set entry name to " + name);
    }
}
