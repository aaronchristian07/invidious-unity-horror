using TMPro;
using UnityEngine;

public class GlobalPlayerData : MonoBehaviour
{

    [SerializeField] private TMP_InputField usernameInput;

    public static GlobalPlayerData Instance { get; private set; }

    [SerializeField] public string LocalUsername = "ALEEN";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetLocalUsername()
    {
        Instance.LocalUsername = usernameInput.text;
    }
}
