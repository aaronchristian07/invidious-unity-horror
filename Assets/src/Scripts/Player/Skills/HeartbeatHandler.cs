using System.Collections.Generic;
using UnityEngine;

public class HeartbeatHandler : MonoBehaviour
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
            ExorcistAudio exoAudio = exoController.GetComponent<ExorcistAudio>();
            exoAudio.SetNearGhostRpc(true);
            exorcists.Add(exoController);
            Debug.Log("[hearbeathandler] set near ghost true");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && exorcists.Contains(exoController))
            {
                ExorcistAudio exoAudio = exoController.GetComponent<ExorcistAudio>();
                exoAudio.SetNearGhostRpc(false);
                exorcists.Remove(exoController);
                Debug.Log("[hearbeathandler] set near ghost false");
            }
        }
    }
}
