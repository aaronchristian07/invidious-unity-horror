using TMPro;
using UnityEngine;

public class LobbyPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI HostLobbyNameLabel, HostLobbyCodeLabel, ClientLobbyNameLabel, ClientLobbyCodeLabel;
    [SerializeField] GameObject ClientLobbyPanel;
    LobbyManager LobbyManager;

    private void Start()
    {
        LobbyManager = GetComponent<LobbyManager>();
    }

    public void EditLabels()
    {
        EditLobbyNameLabel();
        EditLobbyCodeLabel();
    }

    public void EditLobbyNameLabel()
    {
        string lobbyName = LobbyManager.GetLobbyName();
        HostLobbyNameLabel.text = lobbyName;
        ClientLobbyNameLabel.text = lobbyName;
    }

    public void EditLobbyCodeLabel()
    {
        string lobbyCode = LobbyManager.GetLobbyCode();
        HostLobbyCodeLabel.text = lobbyCode;
        ClientLobbyCodeLabel.text = lobbyCode;
    }

    public void OnHandleJoinLobby(bool success)
    {
        if (success)
        {
            ClientLobbyPanel.gameObject.SetActive(true);
        }
        
        else return;
    }
}
