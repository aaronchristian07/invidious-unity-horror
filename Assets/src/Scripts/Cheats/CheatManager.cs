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

    private PhaseManager phaseManager;
    private ItemSpawner itemSpawner;
    private Clock clock;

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
                        Debug.Log("cheat dualimasatu activated");
                        break;

                    case "demonlord":
                        clock = FindFirstObjectByType<Clock>();
                        clock.AdvanceTimePhaseServerRpc();
                        break;

                    case "oopremed":
                        var container = FindFirstObjectByType<GameSceneUIManager>();
                        Debug.Log("[cheat] oopremed");
                        if (container != null)
                            container.clueContainer.SetActive(true);
                        else
                            Debug.Log("[cheat] object null");
                        break;

                    case "kesadarandiri":
                        itemSpawner = FindFirstObjectByType<ItemSpawner>();
                        Debug.Log("[cheat] kesadarandiri"); 
                        itemSpawner.SpawnRequiredItemsServerRpc();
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
