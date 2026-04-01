using UnityEngine;

public class LobbySettings : MonoBehaviour
{
    [SerializeField] private GameObject lobbyManagerObject;
    private LobbyManager lobbyManager;
    private PopupManager popupManager;
    private LobbyLabelManager labelManager;
    [SerializeField] private StartGame _startGame;
    [SerializeField] private int _ghostCount;
    
    public int GetGhostCount() => _ghostCount;

    private void Awake()
    {
        _ghostCount = 1;
        
        lobbyManager = lobbyManagerObject.GetComponent<LobbyManager>();
        popupManager = lobbyManagerObject.GetComponent<PopupManager>();
        labelManager = lobbyManagerObject.GetComponent<LobbyLabelManager>();

        if (lobbyManager == null) Debug.LogWarning("lobby manager not found");
        if (popupManager == null) Debug.LogWarning("popup manager not found");
        if (labelManager == null) Debug.LogWarning("label manager not found");

        labelManager.EditGhostCountLabel(_ghostCount);

        DontDestroyOnLoad(gameObject);
    }

    public void HandleSetGhost(int count)
    {
        int numberOfPlayers = PlayerCount;

        if (InvalidGhostCount(count))
        {
            OnInvalidGhostCount(count, count * 2);
        }
        else
        {
            _ghostCount = count;
            Debug.Log($"Set ghost count to {count}");
        }
    }
    private void OnInvalidGhostCount(int _ghostCount, int requiredPlayerCount)
    {
        string subtitle = (_ghostCount == 1)
            ? $"{_ghostCount} Ghost Requires a Minimum of {requiredPlayerCount} Players!"
            : $"{_ghostCount} Ghosts Require a Minimum of {requiredPlayerCount} Players!";

        popupManager.ShowInfoPopup(subtitle, false);
    }

    public void HandleStartGame()
    {
        string subtitle = "Cannot start game.";
        if (PlayerCount <= 1)
        {
            subtitle = "Game Requires a Minimum of 2 Players to Start!";
            popupManager.ShowInfoPopup(subtitle, false);
            return;
        }
        else if (InvalidGhostCount(_ghostCount))
        {
            //subtitle = "Invalid Ghost Count!";
            //popupManager.ShowInfoPopup(subtitle, false);
            OnInvalidGhostCount(_ghostCount, _ghostCount * 2);
            return;
        }
        else
            _startGame.StartMultiplayerGame();
    }

    private int PlayerCount => lobbyManager.GetLobbyNumberOfPlayers();
    private bool InvalidGhostCount(int ghostCount) => ghostCount > PlayerCount / 2;
}
