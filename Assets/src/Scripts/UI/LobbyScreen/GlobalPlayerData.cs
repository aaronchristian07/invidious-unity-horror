using TMPro;
using UnityEngine;

public class GlobalPlayerData : MonoBehaviour
{
    public static GlobalPlayerData Instance { get; private set; }

    [SerializeField]
    public string LocalUsername = "ALEEN";
    public int Gender = 1;
    public float Volume = 80;
    public float Sensitivity = 60;
    public int Fov = 60;
    public int Level = 1;
    public float Exp = 0;
    public int SpecialTool = 0;
    public bool OuijaState = false;
    public int GhostPreference = 0;
    public int TotalSingleMatches = 0;
    public int TotalMultiMatches = 0;
    public int TotalSingleWins = 0;
    public int TotalMultiWins = 0;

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

    private void Start()
    {
        LoadGameData();
    }

    public void LoadGameData()
    {
        SaveData data = SaveSystem.Load();

        if (data != null)
        {
            LocalUsername = data.username;
            Gender = data.gender;
            Volume = data.volume;
            Sensitivity = data.sensitivity;
            Fov = data.fov;
            Level = data.level;
            Exp = data.exp;
            SpecialTool = data.specialTool;
            OuijaState = data.ouijaState;
            GhostPreference = data.ghostPreference;
            TotalSingleMatches = data.totalSingleMatches;
            TotalMultiMatches = data.totalMultiMatches;
            TotalSingleWins = data.totalSingleWins;
            TotalMultiWins = data.totalMultiWins;

            Debug.Log("data loaded");
        }
    }

    public void SaveGameData()
    {
        SaveData dataToSave = new SaveData()
        {
            username = LocalUsername,
            gender = Gender,
            volume = Volume,
            sensitivity = Sensitivity,
            fov = Fov,
            level = Level,
            exp = Exp,
            specialTool = SpecialTool,
            ouijaState = OuijaState,
            ghostPreference = GhostPreference,
            totalSingleMatches = TotalSingleMatches,
            totalMultiMatches = TotalMultiMatches,
            totalSingleWins = TotalSingleWins,
            totalMultiWins = TotalMultiWins,
        };

        SaveSystem.Save(dataToSave);
    }

    public void SetLocalUsername(string username) => Instance.LocalUsername = username;
    public void SetGender(int gender) => Instance.Gender = gender;
    public void SetGhostPreference(int preference) => Instance.GhostPreference = preference;
    public void SetSpecialTool(int toolIndex) => Instance.SpecialTool = toolIndex;

    public void SetVolume(float value)
    {
        Instance.Volume = value;
        // audioManager
    }

    public void SetSensitivity(float value) => Instance.Sensitivity = value;
    public void SetFov(int value) => Instance.Fov = value;
    public void SetLevel(int value) => Instance.Level = value;
    public void AddExp(float value)
    {
        if (Instance.Level < 999)
        {
            Instance.Exp += value;
            Debug.Log($"Added {value} EXP");
        }
        else
        {
            Debug.Log("Max level. Cannot add EXP!");
            return;
        }
    
        if (Instance.Level >= 999)
        {
            Instance.Exp = 0;
        }
    }

    public void SetOuijaState(bool isActive) => Instance.OuijaState = isActive;
    
    public void SetTotalSingleMatches(int value) => Instance.TotalSingleMatches = value;
    public void SetTotalMultiMatches(int value) => Instance.TotalMultiMatches = value;
    public void SetTotalSingleWins(int value) => Instance.TotalSingleWins = value;
    public void SetTotalMultiWins(int value) => Instance.TotalMultiWins = value;

    public void AddSingleWin()
    {
        Instance.TotalSingleWins++;
        Instance.TotalSingleMatches++;
        SaveGameData();
    }

    public void AddSingleMatch()
    {
        Instance.TotalSingleMatches++;
        SaveGameData();
    }

    public void AddMultiWin()
    {
        Instance.TotalMultiWins++;
        Instance.TotalMultiMatches++;
        SaveGameData();
    }

    public void AddMultiMatch()
    {
        Instance.TotalMultiMatches++;
        SaveGameData();
    }
}
