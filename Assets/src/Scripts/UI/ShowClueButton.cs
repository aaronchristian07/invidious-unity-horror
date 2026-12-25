using UnityEngine;

public class ShowClueButton : MonoBehaviour
{
    [SerializeField] GameObject clueContainer;

    public void ToggleVisibility()
    {
        clueContainer.SetActive(!clueContainer.activeSelf);
    }
}
