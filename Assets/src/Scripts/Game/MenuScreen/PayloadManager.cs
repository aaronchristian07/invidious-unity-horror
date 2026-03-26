using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PayloadManager : MonoBehaviour
{
    public static Dictionary<ulong, string> PlayerGenderChoices = new Dictionary<ulong, string>();

    [SerializeField] TextMeshProUGUI genderLabel;

    private string gender, defaultGender;

    private void Awake()
    {
        defaultGender = "female";
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
        }
    }

    private void ReadData()
    {
        if (genderLabel != null)
        {
            Debug.Log("gender is " +  genderLabel.text);
            gender = SentenceCase(genderLabel.text);
        }
        else
        {
            gender = SentenceCase(defaultGender);
            Debug.Log("cant find text. set to " +  gender);
        }
    }

    public void SetupConnectionPayload()
    {
        ReadData();

        byte[] payload = Encoding.ASCII.GetBytes(gender);
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payload;
        Debug.Log("steup payload complete");
    }
    
    private void ApprovalCheck(
        NetworkManager.ConnectionApprovalRequest request, 
        NetworkManager.ConnectionApprovalResponse response
    )
    {
        string gender = Encoding.ASCII.GetString(request.Payload);

        PlayerGenderChoices[request.ClientNetworkId] = gender;

        response.Approved = true;
        response.CreatePlayerObject = false;
    }

    private string SentenceCase(string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }

        return char.ToUpper(str[0]) + str.Substring(1).ToLower();
    }
    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = null;
        }
    }
}
