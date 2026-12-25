using TMPro;
using UnityEngine;

public class GenderPanel : MonoBehaviour
{
    private int genderNumber;
    private Gender selectedGender;
    [SerializeField] TextMeshProUGUI SelectedGenderLabel;
    [SerializeField] LobbyUIHandler lobbyUIHandler;

    public enum Gender
    {
        Male,
        Female
    }

    public void SetGenderNumber(int value)
    {
        genderNumber = value;
        selectedGender = (Gender)genderNumber;
        SelectedGenderLabel.text = selectedGender.ToString();

        if (lobbyUIHandler != null)
            lobbyUIHandler.OnGenderChagned(value);
        else
            Debug.LogError("Gender Panel has not received serialized Lobby UI Handler!");
    }

    public Gender GetSelectedGender()
    {
        return selectedGender;
    }
}
