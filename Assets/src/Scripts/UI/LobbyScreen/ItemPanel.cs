using TMPro;
using UnityEngine;

public class ItemPanel : MonoBehaviour
{
    private int itemNumber;
    private ExorcistItem selectedItem;
    public bool oujiaActivity;
    [SerializeField] TextMeshProUGUI SelectedItemLabel, OujiaActivityButtonLabel;

    public enum ExorcistItem
    {
        Spiritbox,
        Notebook
    }

    private void Start()
    {
        SetItemNumber(0);
        oujiaActivity = false;
    }

    public void SetItemNumber(int value)
    {
        itemNumber = value;
        selectedItem = (ExorcistItem)itemNumber;
        SelectedItemLabel.text = selectedItem.ToString();
    }

    public ExorcistItem GetItemType()
    {
        return selectedItem;
    }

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
