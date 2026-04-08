using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using static GenderPanel;
using static GhostPanel;

[Serializable]
public class PlayerPreferences
{
    public string gender;
    public string ghost;

    public static PlayerPreferences CreateFromJson(string jsonString)
    {
        return JsonUtility.FromJson<PlayerPreferences>(jsonString);
    }
};

public class PayloadManager : MonoBehaviour
{
    public static PayloadManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        defaultGender = "female";
        defaultGhost = "random";
        DontDestroyOnLoad(gameObject);
    }

    public static Dictionary<ulong, string> PlayerGenderChoices = new Dictionary<ulong, string>();
    public static Dictionary<ulong, string> PlayerGhostChoices = new Dictionary<ulong, string>();

    [SerializeField] TextMeshProUGUI genderLabel, ghostLabel;
    [SerializeField] LobbySettings lobbySettings;

    private string gender, defaultGender, ghost, defaultGhost;
    

    private void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        }
    }

    public void PrepareHost()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        }
    }

    private void ReadData()
    {
        //if (genderLabel != null)
        //{
        //    Debug.Log("gender is " +  genderLabel.text);
        //    gender = SentenceCase(genderLabel.text);
        //}
        //else
        //{
        //    gender = SentenceCase(defaultGender);
        //    Debug.Log("cant find text. set to " +  gender);
        //}

        //ghost = SentenceCase((ghostLabel != null) ? ghostLabel.text : defaultGhost);

        //Debug.Log($"[PAYLOAD] UI Label said: '{ghostLabel.text}' | Processed into: '{ghost}'");

        int genderIndex = GlobalPlayerData.Instance.Gender;
        Gender genderEnum = (Gender)genderIndex;
        gender = SentenceCase(genderEnum.ToString());

        int ghostIndex = GlobalPlayerData.Instance.GhostPreference;
        GhostType ghostEnum = (GhostType)ghostIndex;
        ghost = SentenceCase(ghostEnum.ToString());

        Debug.Log($"[Payload] gender: {gender} / ghost: {ghost}");
    }

    public void SetupConnectionPayload()
    {
        ReadData();

        PlayerPreferences data = new PlayerPreferences
        {
            gender = gender,
            ghost = ghost,
        };
        
        string json = JsonUtility.ToJson(data);
        byte[] payload = Encoding.ASCII.GetBytes(json);
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payload;
        Debug.Log("steup payload complete");
    }
    
    private void ApprovalCheck(
        NetworkManager.ConnectionApprovalRequest request, 
        NetworkManager.ConnectionApprovalResponse response
    )
    {
        Debug.Log("[payload] clearing dictionaries");
        PlayerGenderChoices.Clear();
        PlayerGhostChoices.Clear();

        Debug.Log("[payload] approving");
        string json = Encoding.ASCII.GetString(request.Payload);
        Debug.Log("[payload] json: " + json);
        PlayerPreferences preferences = JsonUtility.FromJson<PlayerPreferences>(json);

        PlayerGenderChoices[request.ClientNetworkId] = preferences.gender;
        PlayerGhostChoices[request.ClientNetworkId] = preferences.ghost;

        response.Approved = true;
        response.CreatePlayerObject = false;
    }

    private string SentenceCase(string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }
        string cleanedStr = str.Trim();
        return char.ToUpper(cleanedStr[0]) + cleanedStr.Substring(1).ToLower();
    }
    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = null;
        }
    }
}
