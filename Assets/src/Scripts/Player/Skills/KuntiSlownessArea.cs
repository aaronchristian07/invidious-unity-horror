using System.Collections.Generic;
using UnityEngine;

public class KuntiSlownessArea : MonoBehaviour
{
    private List<ExorcistController> exorcists;

    private void Awake()
    {
        exorcists = new List<ExorcistController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && !exorcists.Contains(exoController))
            exoController.SetSlownessMultiplier(0.7f);
            exorcists.Add(exoController);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && exorcists.Contains(exoController))
            {
                exoController.SetSlownessMultiplier(1.0f);
                exorcists.Remove(exoController);
            }
        }
    }
}
