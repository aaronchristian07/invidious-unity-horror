using TMPro;
using UnityEngine;

public class GhostPanel : MonoBehaviour
{
    private int ghostNumber;
    private GhostType selectedGhost;
    [SerializeField] TextMeshProUGUI SelectedGhostLabel;
    [SerializeField] LobbyUIHandler lobbyUIHandler;

    public enum GhostType
    {
        Random,
        Kunti,
        Tuyul,
        Wewe
    }

    public void SetGhostNumber(int value)
    {
        ghostNumber = value;
        selectedGhost = (GhostType)ghostNumber;
        SelectedGhostLabel.text = selectedGhost.ToString();

        if (lobbyUIHandler != null)
            lobbyUIHandler.OnGhostPreferenceChanged(value);
        else
            Debug.LogError("Ghost Panel has not received serialized Lobby UI Handler!");
    }

    public GhostType GetSelectedGhost()
    {
        return selectedGhost;
    }
}
