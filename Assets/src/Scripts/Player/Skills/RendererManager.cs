using Unity.Netcode;
using UnityEngine;

public class RendererManager : NetworkBehaviour
{

    private Renderer[] renderers;
    private Light[] lights;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        lights = GetComponentsInChildren<Light>(true);
    }

    public void SetVisibility(bool isVisible)
    {
        if (IsServer)
        {
            UpdateVisibilityRpc(isVisible);
        }
        else
        {
            RequestVisibilityServerRpc(isVisible);
        }
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdateVisibilityRpc(bool isVisible)
    {
        foreach (var r in renderers) r.enabled = isVisible;
        foreach (var l in lights) l.enabled = isVisible;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestVisibilityServerRpc(bool isVisible)
    {
        UpdateVisibilityRpc(isVisible);
    }
}
