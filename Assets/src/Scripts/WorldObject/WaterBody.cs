using System.Collections.Generic;
using UnityEngine;

public class WaterBody : MonoBehaviour
{
    private List<ExorcistController> controllers;

    private void Awake()
    {
        controllers = new List<ExorcistController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            Debug.Log("enter water");
            exoController.SetSwimming(true);
            controllers.Add(exoController);
        }
        else if (other.TryGetComponent(out IGhostController ghostController))
        {
            ghostController.SetInWater(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && controllers.Contains(exoController))
            {
                Debug.Log("leave water");
                exoController.SetSwimming(false);
                controllers.Remove(exoController);
            }
        }
        else if (other.TryGetComponent(out IGhostController ghostController))
        {
            ghostController.SetInWater(false);
        }
    }
}
