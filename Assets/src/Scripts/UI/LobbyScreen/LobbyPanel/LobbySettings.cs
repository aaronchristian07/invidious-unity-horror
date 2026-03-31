using UnityEngine;

public class LobbySettings : MonoBehaviour
{
    private LobbyManager lobbyManager;
    private PopupManager popupManager;
    private LobbyLabelManager labelManager;
    [SerializeField] private StartGame _startGame; 
    private int _ghostCount;
    public int GetGhostCount() => _ghostCount;

    private void Awake()
    {
        _ghostCount = 1;

        lobbyManager = GetComponent<LobbyManager>();
        popupManager = GetComponent<PopupManager>();
        labelManager = GetComponent<LobbyLabelManager>();

        labelManager.EditGhostCountLabel(_ghostCount);

        DontDestroyOnLoad(gameObject);
    }

    public void HandleSetGhost(int count)
    {
        int numberOfPlayers = PlayerCount;

        if (InvalidGhostCount(_ghostCount))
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
        }
        else if (InvalidGhostCount(_ghostCount))
        {
            subtitle = "Invalid Ghost Count!";
            popupManager.ShowInfoPopup(subtitle, false);
        }
        else
            _startGame.StartMultiplayerGame();
    }

    private int PlayerCount => lobbyManager.GetLobbyNumberOfPlayers();
    private bool InvalidGhostCount(int ghostCount) => ghostCount > PlayerCount / 2;
}
