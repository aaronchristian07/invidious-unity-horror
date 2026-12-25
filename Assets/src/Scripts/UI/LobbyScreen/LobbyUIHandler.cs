using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static GenderPanel;
using static GhostPanel;
using static ItemPanel;

public class LobbyUIHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TextMeshProUGUI levelLabel, specialToolLabel, genderLabel, ghostLabel, singleMatches, multiMatches, singleWins, multiWins;
    [SerializeField] private Slider expSlider;
    
    void Start()
    {
        if (GlobalPlayerData.Instance != null)
        {
            RefreshUI();
        }
        else
        {
            //Debug.LogError("No data source (GlobalPlayerData) found!");
            Debug.LogWarning("No data source (GlobalPlayerData) found!");
        }
    }

    public void RefreshUI()
    {
        usernameInput.text = GlobalPlayerData.Instance.LocalUsername;
        levelLabel.text = GlobalPlayerData.Instance.Level.ToString();
        HandleExpSlider(GlobalPlayerData.Instance.Exp);
        HandleSpecialTool(GlobalPlayerData.Instance.SpecialTool);
        HandleGender(GlobalPlayerData.Instance.Gender);
        HandleGhostPreference(GlobalPlayerData.Instance.GhostPreference);
        singleMatches.text = GlobalPlayerData.Instance.TotalSingleMatches.ToString();
        multiMatches.text = GlobalPlayerData.Instance.TotalMultiMatches.ToString();
        singleWins.text = GlobalPlayerData.Instance.TotalSingleWins.ToString();
        multiWins.text = GlobalPlayerData.Instance.TotalMultiWins.ToString();

        Debug.Log("lobby ui handler refresh");
    }

    private void HandleExpSlider(float exp)
    {
        expSlider.maxValue = 5;
        expSlider.value = exp;
    }

    private void HandleSpecialTool(int index)
    {
        SpecialTool selectedItem = (SpecialTool)index;
        specialToolLabel.text = selectedItem.ToString();
    }

    private void HandleGender(int index)
    {
        Gender selectedGender = (Gender)index;
        genderLabel.text = selectedGender.ToString();
    }
    
    private void HandleGhostPreference(int index)
    {
        GhostType selectedGhost = (GhostType)index;
        ghostLabel.text = selectedGhost.ToString();
    }

    public void OnUsernameChanged()
    {
        if (GlobalPlayerData.Instance != null)
        {
            GlobalPlayerData.Instance.SetLocalUsername(usernameInput.text);
            GlobalPlayerData.Instance.SaveGameData();
        }
    }

    public void OnGhostPreferenceChanged(int index)
    {
        GlobalPlayerData.Instance.SetGhostPreference(index);
        GlobalPlayerData.Instance.SaveGameData();
    }

    public void OnSpecialToolChanged(int index)
    {
        GlobalPlayerData.Instance.SetSpecialTool(index);
        GlobalPlayerData.Instance.SaveGameData();
    }

    public void OnGenderChagned(int index)
    {
        GlobalPlayerData.Instance.SetGender(index);
        GlobalPlayerData.Instance.SaveGameData();
    }

    public void OnVolumeChanged(float value)
    {
        GlobalPlayerData.Instance.SetVolume(value);
        GlobalPlayerData.Instance.SaveGameData();
    }
}
