using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public class WaterBody : MonoBehaviour
{
    private Entity entity;
    private EntityManager entityManager;
    private List<ExorcistController> controllers;

    private void Start()
    {
        controllers = new List<ExorcistController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        ExorcistController controller = other.GetComponent<ExorcistController>();
        if (controller != null)
        {
            controller.SetSwimming(true);
            controllers.Add(controller);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        ExorcistController controller = other.GetComponent<ExorcistController>();
        if (controller != null && controllers.Contains(controller))
        {
            controller.SetSwimming(false);
            controllers.Remove(controller);
        }
    }
}
