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

    public void SetVisibilityFromSystem(bool value)
    {
        Debug.Log("[rendererManager] setting visiblity from system...");
        Controller controller = GetComponent<Controller>();
        if (controller != null)
        {
            Debug.Log("[rendererManager] setting visiblity from system - is controller");
            if (controller is KuntiController kc) kc.SetIsVisibleServerRpc(value);
            else if (controller is TuyulController tc) tc.SetIsVisibleServerRpc(value);
            else if (controller is WeweController wc) wc.SetIsVisibleServerRpc(value);
            else return;
        }
        else
        {
            Debug.Log("[rendererManager] setting visiblity from system - is NOT controller");
            GhostAIController aIController = GetComponent<GhostAIController>();
            if (aIController != null)
            {
                Debug.Log("[rendererManager] received AI setting visiblity from system: " + value);
                aIController.SetIsVisibleServerRpc(value);
            }
        }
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
    public void RequestVisibilityServerRpc(bool isVisible)
    {
        UpdateVisibilityRpc(isVisible);
    }
}
