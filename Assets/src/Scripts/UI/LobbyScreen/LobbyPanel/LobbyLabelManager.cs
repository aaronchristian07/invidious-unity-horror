using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyLabelManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI HostLobbyNameLabel, HostLobbyCodeLabel, ClientLobbyNameLabel, ClientLobbyCodeLabel,
        ghostCountLabel;

    private LobbyManager lobbyManager;
    private LobbyData lobbyData;

    float timer;

    private void Awake()
    {
        lobbyManager = GetComponent<LobbyManager>();
        lobbyData = GetComponent<LobbyData>();
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            RefreshLobbyDisplay();
            timer -= 1f;
        }
    }

    public void EditLabels()
    {
        EditLobbyNameLabel();
        EditLobbyCodeLabel();
    }

    public void EditLobbyNameLabel()
    {
        string lobbyName = lobbyManager.GetLobbyName();
        HostLobbyNameLabel.text = lobbyName;
        ClientLobbyNameLabel.text = lobbyName;
    }

    public void EditLobbyCodeLabel()
    {
        string lobbyCode = lobbyManager.GetLobbyCode();
        HostLobbyCodeLabel.text = lobbyCode;
        ClientLobbyCodeLabel.text = lobbyCode;
    }

    public void RefreshLobbyDisplay()
    {
        Lobby currentLobby = lobbyManager.GetCurrentLobby();
        if (currentLobby != null)
        {
            lobbyData.UpdateLobbyData(currentLobby);
            EditLabels();
        }
    }

    public void EditGhostCountLabel(int count)
    {
        ghostCountLabel.text = count.ToString();
    }
}
