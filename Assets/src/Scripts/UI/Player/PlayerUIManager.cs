using UnityEngine;

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager Instance { get; private set; }

    [SerializeField] private GameObject exorcistHUD;
    [SerializeField] private GameObject ghostHUD;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        exorcistHUD.SetActive(false);
        ghostHUD.SetActive(false);
    }
    public void ActivateExorcistHUD() => exorcistHUD.SetActive(true);
    public void ActivateGhostHUD() => ghostHUD.SetActive(true);
}
