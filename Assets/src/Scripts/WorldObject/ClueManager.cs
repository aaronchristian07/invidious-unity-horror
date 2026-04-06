using TMPro;
using UnityEngine;

public class ClueManager : MonoBehaviour
{
    public static ClueManager Instance { get; private set; }

    [SerializeField] private GameObject paperUIContainer;
    [SerializeField] private TextMeshProUGUI titleLabel;
    [SerializeField] private TextMeshProUGUI contentLabel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void ShowClueInfo(string title, string desc)
    {
        if (title != null && title != "")
        {
            titleLabel.text = title;
        }
        else
        {
            titleLabel.text = "Blank Paper";
        }

        if (desc != null && desc != "")
        {
            contentLabel.text = desc;
        }
        else
        {
            contentLabel.text = "The ink has faded...";
        }
    }

    public void TogglePaper(bool value)
    {
        paperUIContainer.SetActive(value);
    }
}
