using TMPro;
using UnityEngine;

public class ItemPanel : MonoBehaviour
{
    public int itemNumber;
    public ExorcistItem exorcistItem;
    public bool oujiaActivity;
    [SerializeField] TextMeshProUGUI SelectedItemLabel, OujiaActivityButtonLabel;

    public enum ExorcistItem
    {
        Spiritbox,
        Notebook
    }

    private void Start()
    {
        oujiaActivity = false;
    }

    public void SetItemNumber(int value)
    {
        itemNumber = value;
        exorcistItem = (ExorcistItem)itemNumber;
        SelectedItemLabel.text = exorcistItem.ToString();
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
