using Unity.VisualScripting;
using UnityEngine;

public class CheatManager : MonoBehaviour
{
    [SerializeField] LobbyUIHandler lobbyUIHandler;
    [SerializeField] string currentInput = "";

    private string[] cheats =
    {
        "demonlord",
        "oopremed",
        "kesadarandiri",
        "dualimasatu"
    };

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        CheckInput();
    }

    private void CheckInput()
    {
        currentInput += Input.inputString;
        foreach (string cheat in cheats)
        {
            if (currentInput.ToLower().EndsWith(cheat))
            {
                switch (cheat)
                {
                    case "dualimasatu":
                        GlobalPlayerData.Instance.SetLevel(251);
                        GlobalPlayerData.Instance.SaveGameData();
                        lobbyUIHandler.RefreshUI();
                        Debug.Log("cheat dualimsatu activated");
                        break;

                    case "demonlord":
                        PhaseManager.Instance.IncrementCurrentPhaseServerRpc();
                        break;
                }

                // clear inputs
                currentInput = "";
            }
        }
        
        if (currentInput.Length > 15)
        {
            currentInput = currentInput.Substring(1, 15);
        }
    }
}
