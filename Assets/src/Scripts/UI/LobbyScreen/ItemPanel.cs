using TMPro;
using UnityEngine;

public class ItemPanel : MonoBehaviour
{
    private int itemNumber;
    private SpecialTool selectedItem;
    public bool oujiaActivity;
    [SerializeField] TextMeshProUGUI SelectedItemLabel, OujiaActivityButtonLabel;
    [SerializeField] LobbyUIHandler lobbyUIHandler;

    public enum SpecialTool
    {
        None,
        Spiritbox,
        Notebook
    }

    public void SetItemNumber(int value)
    {
        itemNumber = value;
        selectedItem = (SpecialTool)itemNumber;
        SelectedItemLabel.text = selectedItem.ToString();

        if (lobbyUIHandler != null)
            lobbyUIHandler.OnSpecialToolChanged(value);
        else
            Debug.LogError("Item Panel has not received serialized Lobby UI Handler!");
    }

    public SpecialTool GetItemType() => selectedItem;
    
    public void ToggleOujiaActivity()
    {
        if (oujiaActivity)
        {
            oujiaActivity = false;
            OujiaActivityButtonLabel.text = "Inactive";
        }
        else
        {
            oujiaActivity = true;
            OujiaActivityButtonLabel.text = "Active";
        }
    }
}
