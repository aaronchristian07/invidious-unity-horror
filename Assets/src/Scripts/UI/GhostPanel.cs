using TMPro;
using UnityEngine;

public class GhostPanel : MonoBehaviour
{
    private int ghostNumber;
    private GhostType selectedGhost;
    [SerializeField] TextMeshProUGUI SelectedGhostLabel;

    public enum GhostType
    {
        Random,
        Kunti,
        Tuyul,
        Wewe
    }

    private void Start()
    {
        SetGhostNumber(0);
    }

    public void SetGhostNumber(int value)
    {
        ghostNumber = value;
        selectedGhost = (GhostType)ghostNumber;
        SelectedGhostLabel.text = selectedGhost.ToString();
    }

    public GhostType GetSelectedGhost()
    {
        return selectedGhost;
    }
}
