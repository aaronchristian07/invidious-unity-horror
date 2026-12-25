using System;
using System.IO;
using System.Text;
using UnityEngine;

[Serializable]
public class SaveData
{
    public string lastUpdated;
    public string username;
    public int gender;
    public float volume;
    public float sensitivity;
    public int fov;
    public int level;
    public float exp;
    public int specialTool;
    public bool ouijaState;
    public int ghostPreference;
    public int totalSingleMatches;
    public int totalMultiMatches;
    public int totalSingleWins;
    public int totalMultiWins;
}

public static class SaveSystem
{
    private static string savePath = Path.Combine(Application.persistentDataPath, "player_save.dat");
    private static string encryptionKey = Secrets.encryptionKey;

    public static void Save(SaveData data)
    {
        data.lastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string json = JsonUtility.ToJson(data, true);

        string encryptedJson = EncryptDecrypt(json);

        File.WriteAllText(savePath, encryptedJson);
        Debug.Log("saved in: " + savePath);
    }

    private static string EncryptDecrypt(string data)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < data.Length; i++)
        {
            int indexOfKey = i % encryptionKey.Length;
            result.Append((char)(data[i] ^ encryptionKey[indexOfKey]));
        }
        return result.ToString();
    }

    public static SaveData Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found.");
            return null;
        }
        
        string encryptedJson = File.ReadAllText(savePath);
        string decryptedJson = EncryptDecrypt(encryptedJson);

        return JsonUtility.FromJson<SaveData>(decryptedJson);
    }
}
