using TMPro;
using UnityEngine;

public class GenderPanel : MonoBehaviour
{
    private int genderNumber;
    private Gender selectedGender;
    [SerializeField] TextMeshProUGUI SelectedGenderLabel;

    public enum Gender
    {
        Male,
        Female
    }

    private void Start()
    {
        SetGenderNumber(1);
    }

    public void SetGenderNumber(int value)
    {
        genderNumber = value;
        selectedGender = (Gender)genderNumber;
        SelectedGenderLabel.text = selectedGender.ToString();
    }

    public Gender GetSelectedGender()
    {
        return selectedGender;
    }
}
