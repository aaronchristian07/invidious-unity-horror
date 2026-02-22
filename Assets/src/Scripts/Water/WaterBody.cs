using Unity.Entities;
using UnityEngine;

public class WaterBody : MonoBehaviour
{
    private Entity entity;
    private EntityManager entityManager;
    private ExorcistController controller;

    void Start()
    {
        //var world = World.DefaultGameObjectInjectionWorld;
        //var system = world.GetExistingSystemManaged<ExorcistEntitySystem>();
        //entityManager = world.EntityManager;
        //entity = system.ExorcistEntity;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("enter");
        controller = other.GetComponent<ExorcistController>();
        if (controller != null)
        {
            controller.SetSwimming(true);
            Debug.Log("true");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("exit");
        ExorcistController exit_controller = other.GetComponent<ExorcistController>();
        if (controller != null && controller == exit_controller)
        {
            controller.SetSwimming(false);
            controller = null;
            Debug.Log("false");
        }
    }
}
