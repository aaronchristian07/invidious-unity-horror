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
        Debug.Log("[ghostinteraction] object entered");
        
        if (other.TryGetComponent(out IInteractable interactable))
        {

            Debug.Log("[ghostInteraction] got interactable");
            if (interactable != null && !interactables.Contains(interactable))
            {
                //if (interactable is Paper _) return;
                interactables.Add(interactable);
                Debug.Log("[ghostInteraction] added interactable");
            }
        }
        else
        {
            IInteractable interactable1 = other.GetComponentInParent<IInteractable>();
            if (interactable1 != null)
            {
                Debug.Log("[ghostInteraction] got parent interactable");
                //if (interactable is Paper _) return;
                if (!interactables.Contains(interactable1))
                {
                    interactables.Add(interactable1);
                    Debug.Log("[ghostInteraction] added parent interactable");
                }
            }

            Debug.Log("[ghostinteraction] object entered unidentified");
        }
        Debug.Log("[ghostinteraction] interactables len: " + interactables.Count);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("[ghostinteraction] object left");
        
        if (other.TryGetComponent(out IInteractable interactable))
        {
            if (interactable != null && interactables.Contains(interactable))
            {
                interactables.Remove(interactable);
                Debug.Log("[ghostInteraction] removed interactable");
            }
        }
        else
        {
            IInteractable interactable1 = other.GetComponentInParent<IInteractable>();
            if (interactable1 != null)
            {
                if (interactables.Contains(interactable1))
                {
                    interactables.Remove(interactable1);
                    Debug.Log("[ghostInteraction] removed parent interactable");
                }
            }
            Debug.Log("[ghostinteraction] object left unidentified");
        }
        Debug.Log("[ghostinteraction] interactables len: " + interactables.Count);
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
                for (int i = interactables.Count - 1; i >= 0; i--)
                {
                    if (interactables[i] != null && interactables[i] is Plate plate)
                    {
                        if (plate.IsFilled)
                        {
                            Debug.Log("[ghostinteraction] ghost send disturb");
                            plate.DisturbItem();
                        }
                    }
                }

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
                //else if (interactable is Plate plate)
                //{
                //    if (plate.IsFilled)
                //}
            }
        }
    }
}
