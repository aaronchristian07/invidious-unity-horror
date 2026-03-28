using System.Collections.Generic;
using UnityEngine;

public class WaterBody : MonoBehaviour
{
    private List<ExorcistController> controllers;

    private void Start()
    {
        controllers = new List<ExorcistController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        //ExorcistController controller = other.GetComponent<ExorcistController>();
        //if (controller != null)
        //{
        //    Debug.Log("enter water");
        //    controller.SetSwimming(true);
        //    controllers.Add(controller);
        //}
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
        //ExorcistController controller = other.GetComponent<ExorcistController>();
        //if (controller != null && controllers.Contains(controller))
        //{
        //    Debug.Log("leave water");
        //    controller.SetSwimming(false);
        //    controllers.Remove(controller);
        //}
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
