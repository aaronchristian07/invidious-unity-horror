using TMPro;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [SerializeField] GameObject HostLobbyPanel, ClientLobbyPanel, CreateLobbyPanel, JoinLobbyPanel, InfoPanel;
    [SerializeField] TextMeshProUGUI InfoPanelSubtitle;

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

    public void HideLobbyPanel()
    {
        HostLobbyPanel.gameObject.SetActive(false);
        ClientLobbyPanel.gameObject.SetActive(false);
    }

    public void ShowInfoPopup(string message, bool hideLobbyPanels = false)
    {
        if (hideLobbyPanels)
        {
            HostLobbyPanel.SetActive(false);
            ClientLobbyPanel.SetActive(false);
        }

        InfoPanel.SetActive(true);
        InfoPanelSubtitle.text = message;
    }
}
