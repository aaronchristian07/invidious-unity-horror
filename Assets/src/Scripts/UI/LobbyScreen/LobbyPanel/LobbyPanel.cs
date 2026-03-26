using TMPro;
using Unity.Services.Lobbies.Models;
using UnityEngine;

public class LobbyPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI HostLobbyNameLabel, HostLobbyCodeLabel, ClientLobbyNameLabel, ClientLobbyCodeLabel,
        InfoPanelSubtitle;
    [SerializeField] GameObject HostLobbyPanel, ClientLobbyPanel, CreateLobbyPanel, JoinLobbyPanel, InfoPanel;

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

    public void OnHandleJoinLobby(bool success)
    {
        if (success)
        {
            ClientLobbyPanel.gameObject.SetActive(true);
            JoinLobbyPanel.gameObject.SetActive(false);
        }
        
        else return;
    }
    public void OnHandleCreateLobby(bool success)
    {
        if (success)
        {
            CreateLobbyPanel.gameObject.SetActive(false);
            HostLobbyPanel.gameObject.SetActive(true);
        }

        else return;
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
    //public void ShowKickedPopup()
    //{
    //    HostLobbyPanel.SetActive(false);
    //    ClientLobbyPanel.SetActive(false);

    //    KickedPopupPanel.SetActive(true);    
    //}

    public void HideLobbyPanel()
    {
        HostLobbyPanel.gameObject.SetActive(false);
        ClientLobbyPanel.gameObject.SetActive(false);
    }

    public void ShowInfoPopup(string message)
    {

        HostLobbyPanel.SetActive(false);
        ClientLobbyPanel.SetActive(false);

        InfoPanel.SetActive(true);
        InfoPanelSubtitle.text = message;
    }
}
