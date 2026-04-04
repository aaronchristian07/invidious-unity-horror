using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class GhostInteraction : NetworkBehaviour
{
    [SerializeField] private List<Item> items;
    [SerializeField] private List<IInteractable> interactables;
    public bool CanInteract() => interactables.Count > 0;
    
    private void Awake()
    {
        items = new List<Item>();
        interactables = new List<IInteractable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            if (item != null && !items.Contains(item))
            {
                items.Add(item);
                Debug.Log("[ghostInteraction] added item");
            }
        }
        else if (other.TryGetComponent(out IInteractable interactable))
        {
            if (interactable != null && !interactables.Contains(interactable))
            {
                //if (interactable is Paper _) return;
                interactables.Add(interactable);
                Debug.Log("[ghostInteraction] added IInteractable");
            }
        }

        else
            Debug.Log("[ghostInteraction] object collided, but not IInteractable");
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Item item))
        {
            if (item != null && items.Contains(item))
            {
                items.Remove(item);
                Debug.Log("[ghostInteraction] removed item");
            }
        }
        else if (other.TryGetComponent(out IInteractable IInteractable))
        {
            if (IInteractable != null && interactables.Contains(IInteractable))
            {
                interactables.Remove(IInteractable);
                Debug.Log("[ghostInteraction] removed IInteractable");
            }
        }
        //else if (other.TryGetComponent(out FenceGate gate))
        //{
        //    if (gate != null && gates.Contains(gate))
        //    {
        //        gates.Remove(gate);
        //        Debug.Log("[ghostInteraction] removed gate");
        //    }
        //}
        //else if (other.TryGetComponent(out Door door))
        //{
        //    if (door != null && doors.Contains(door))
        //    {
        //        doors.Remove(door);
        //        Debug.Log("[ghostInteraction] removed door");
        //    }
        //}

        else
            Debug.Log("[ghostInteraction] object left, but not item");
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!IsOwner)
        {
            Debug.Log("not owner cant interact");
            return;
        }
         
        if (ctx.started && interactables.Count > 0)
        {
            IInteractable interactable = interactables[^1];
            if (interactable != null)
            {
                if (interactable is FenceGate gate)
                {
                    gate.ToggleGateServerRpc();
                }
                else if (interactable is Door door)
                {
                    door.ToggleDoorServerRpc();
                }
                else if (interactable is Lamp lamp)
                {
                    if (lamp.Shining) lamp.DisableLampServerRpc();
                }
            }
        }
    }
}
