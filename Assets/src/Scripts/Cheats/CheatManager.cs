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

    //private void Start()
    //{
    //    phaseManager = FindFirstObjectByType<PhaseManager>();
    //    if (phaseManager == null) Debug.LogWarning("[Cheats] phase man null on start");
    //}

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
                        
                        break;

                    case "kesadarandiri":
                        itemSpawner = FindFirstObjectByType<ItemSpawner>();
                        Debug.Log("[cheat] kesadarandiri"); 
                        itemSpawner.SpawnRequiredItems();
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
