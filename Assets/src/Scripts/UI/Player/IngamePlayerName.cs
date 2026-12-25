using UnityEngine;

public class IngamePlayerName : MonoBehaviour
{
    private Transform _localCameraTransform;

    void Start()
    {
        if (Camera.main != null)
            _localCameraTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (_localCameraTransform == null)
        {
            if (Camera.main != null) _localCameraTransform = Camera.main.transform;
            return;
        }

        transform.rotation = _localCameraTransform.rotation;
    }
}
