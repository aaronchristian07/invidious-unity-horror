using System.Collections.Generic;
using TMPro.EditorUtilities;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistInteraction : NetworkBehaviour
{
    [SerializeField] NetworkObject PlayerNetworkObject;

    [SerializeField] private ExorcistController _exoController;
    private ExorcistInventory _inventory;

    private EntityManager _entityManager;
    private Entity _entity;
    private Exorcist _exorcist;
    private Healer _healer;
    private Holder _holder;

    [SerializeField] private List<Item> items;
    [SerializeField] private List<IInteractable> interactables;
    [SerializeField] private List<ExorcistController> exorcists;

    private Paper _currentReadPaper;
    //[SerializeField] private List<Door> doors;
    //[SerializeField] private List<FenceGate> gates;

    public bool CanTakeItem()
    {
        ReadData();
        Debug.Log($"[exorcistinteraction] {gameObject.name} cantakeitem: {items.Count > 0} && {!_exorcist.IsBeingHeld} && {!_holder.IsHoldingItem}");
        //return items.Count > 0 && !_exorcist.IsBeingHeld && !_holder.IsHoldingItem;
        return items.Count > 0 && !_exorcist.IsBeingHeld && !_holder.IsHoldingItem && ItemsCanBeTaken();
    }

    private bool ItemsCanBeTaken()
    {
        for (int i = 0; i < items.Count; i++)
        {
            // at least one
            if (!items[i].IsHeld && !items[0].IsOnPlate)
                return true;
        }
        return false;
    }

    public bool CanInteract() => interactables.Count > 0;


    private void Awake()
    {
        _exoController = GetComponentInParent<ExorcistController>();
        _inventory = GetComponentInParent<ExorcistInventory>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        if (_exoController == null) Debug.LogWarning("[exointeraction] exo controller not found");

        items = new List<Item>();
        interactables = new List<IInteractable>();
        exorcists = new List<ExorcistController>();
    }

    void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        //ReadData();
        Debug.Log("[exorcistinteraction] update item list len: " + items.Count);
    }

    private void InitializePlayerLink()
    {
        //var query = _entityManager.CreateEntityQuery(
        //    typeof(UniversalMisc), typeof(Exorcist)
        //);
        //if (query.CalculateEntityCount() > 0)
        //{
        //    _entity = query.GetSingletonEntity();
        //}

        _entity = _exoController.PlayerEntity;
    }

    void ReadData()
    {
        if (_entity == Entity.Null || !_entityManager.Exists(_entity))
        {
            Debug.LogWarning("[exorcistinteraction] null entity");
            return;
        }

        _exorcist = _entityManager.GetComponentData<Exorcist>(_entity);
        _healer = _entityManager.GetComponentData<Healer>(_entity);
        _holder = _entityManager.GetComponentData<Holder>(_entity);
    }

    private int Health => _exoController.GetHealth;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[exorcistinteraction] object entered");
        if (other.gameObject == this.gameObject)
        {
            Debug.LogWarning("[exorcistinteraction] cannot enter self");
        }

        if (other.TryGetComponent(out Item item))
        {
            if (item != null && !items.Contains(item))
            {
                items.Add(item);
                Debug.Log("[exorcistInteraction] added item " + items.Count);
            }
        }
        else if (other.TryGetComponent(out IInteractable interactable))
        {

            Debug.Log("[exorcistInteraction] got interactable");
            if (interactable != null && !interactables.Contains(interactable))
            {
                if (interactable is Lamp _) return;
                interactables.Add(interactable);
                Debug.Log("[exorcistInteraction] added interactable");
            }
        }
        else if (other.TryGetComponent(out ExorcistController exorcist))
        {

            Debug.Log("[exorcistInteraction] got exorcist");
            if (exorcist != null && !exorcists.Contains(exorcist))
            {
                exorcists.Add(exorcist);
                Debug.Log("[exorcistInteraction] added exorcist");
            }
        }
        else
        {
            IInteractable interactable1 = other.GetComponentInParent<IInteractable>();
            if (interactable1 != null)
            {
                Debug.Log("[exorcistInteraction] got parent interactable");
                if (interactable is Lamp _) return;
                if (!interactables.Contains(interactable1))
                {
                    interactables.Add(interactable1);
                    Debug.Log("[exorcistInteraction] added parent interactable");
                }
            }

            Debug.Log("[exorcistinteraction] object entered unidentified");
        }
        Debug.Log("[exorcistinteraction] interactables len: " + interactables.Count);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("[exorcistinteraction] object left");
        if (other.TryGetComponent(out Item item))
        {
            if (item != null && items.Contains(item))
            {
                items.Remove(item);
                Debug.Log("[exorcistInteraction] removed item");
            }
        }
        else if (other.TryGetComponent(out IInteractable interactable))
        {
            if (interactable != null && interactables.Contains(interactable))
            {
                interactables.Remove(interactable);
                Debug.Log("[exorcistInteraction] removed interactable");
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
                    Debug.Log("[exorcistInteraction] removed parent interactable");
                }
            }
            Debug.Log("[exorcistinteraction] object left unidentified");
        }
        Debug.Log("[exorcistinteraction] interactables len: " + interactables.Count);
    }

    public void PickupItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || Health <= 1 || _exorcist.IsBeingHeld)
        {
            Debug.Log("[exorcistinteraction] cannot pickup");
            if (!IsOwner)
                Debug.Log("not owner cant pick up");
            if (Health <= 1) Debug.Log("[exorcistinteraction] healtah below 1");
            if (_exorcist.IsBeingHeld) Debug.Log("[exorcistinteraction] being held");

            return;
        }
        if (ctx.started)
        {
            if (items.Count > 0)
            {
                if (items[^1].IsOnPlate)
                {
                    Debug.Log("[exorcistinteraction] cannot take item on plate");
                    return;
                }

                NetworkObject netObj = items[^1].GetComponent<NetworkObject>();
                bool isMedkit = netObj.GetComponent<Medkit>() != null;

                ReadData();
                _healer.HasMedkit = isMedkit;

                _entityManager.SetComponentData(_entity, _healer);
                Debug.Log("[exorcistinteraction] sending serverrpc pickup");
                PickupItemServerRpc(netObj.NetworkObjectId);
                Debug.Log("detect");
            }
            else
            {
                Debug.Log("[exorcistinteraction] no items in list");
            }
        }
    }

    [ServerRpc]
    public void PickupItemServerRpc(ulong netObjId)
    {
        NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[netObjId];
        Item item = netObj.GetComponent<Item>();
        if (item != null && !item.IsHeld)
        {
            Debug.Log("attempt pick up " + item.gameObject.name);
            bool success = _inventory.HoldItem(netObjId);
            if (success)
            {
                Debug.Log("success pick up " + item.gameObject.name);
                item.OnPickedUp(PlayerNetworkObject);
                UpdateStatesRpc(true);
            }
            else
            {
                Debug.Log("[exorcistinteraction] failed to hold item");
            }
        }
        else
        {
            Debug.Log("[exorcistinteraction] server denied pickup");
            if (item == null) Debug.Log("[exorcistinteraction] item null");
            if (item.IsHeld) Debug.Log("[exorcistinteraction] is held");
        }
    }

    public void ThrowItem(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || !ctx.started || _exorcist.IsBeingHeld)
        {
            if (!IsOwner)
                Debug.Log("Not owner. Can't throw");
            return;
        }
        ThrowItemServerRpc();
    }

    [ServerRpc]
    private void ThrowItemServerRpc()
    {
        ulong itemNetObjId = _inventory.GetHeldItem();

        //if (itemNetObjId != 0 && itemNetObjId != _inventory.Torch.NetworkObjectId)
        if (itemNetObjId != 0 && !_inventory.IsHoldingTorch)
        {
            bool success = _inventory.RemoveHeldItem();
            Debug.Log("attempt throw " + itemNetObjId.ToString());

            if (success)
            {
                NetworkObject netObj = NetworkManager.SpawnManager.SpawnedObjects[itemNetObjId];
                Item item = netObj.GetComponent<Item>();
                Debug.Log("success throw " + item.gameObject.name + itemNetObjId.ToString());
                item.OnThrown();
                UpdateStatesRpc(false);
            }
        }
    }

    public void SelectInventorySlot(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        if (!ctx.started || _inventory.IsHoldingTorch) return;

        int slotIndex = (int)ctx.ReadValue<float>();
        Item heldItem = _inventory.GetHeldItemComponent();
        _inventory.SelectInventorySlot(slotIndex);

        ReadData();
        if (heldItem != null && !_holder.IsHoldingItem && items.Contains(heldItem))
        {
            items.Remove(heldItem);
        }
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Everyone)]
    private void UpdateStatesRpc(bool value)
    {
        _exoController.SetHoldingItem(value);

        Debug.Log($"[healinput] holding item: {value} / holding medkit: {IsHoldingMedkit()}");
        _healer.HasMedkit = value && IsHoldingMedkit();
        _exoController.SetHasMedkit(_healer.HasMedkit);
    }

    private bool IsHoldingMedkit()
    {
        ulong id = _inventory.GetHeldItem();
        if (id == 0) return false;
        try
        {
            Medkit heldMedkit = NetworkManager.SpawnManager.SpawnedObjects[id].GetComponent<Medkit>();
            return heldMedkit != null;
        }
        catch
        {
            return false;
        }
    }

    public void OnHealInput(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        ReadData();
        _healer.HasMedkit = IsHoldingMedkit();
        if (_healer.OriginExorcist == null)
        {
            Debug.Log("[healinput] origin was null. setting one now");
            _healer.OriginExorcist = _exoController;
        }

        if (ctx.started)
        {
            Debug.Log($"[HealInput] Key Pressed. Phase: {ctx.phase}");

            ExorcistController exorcistToHeal = FindExorcistToHeal();

            if (exorcistToHeal == null)
            {
                exorcistToHeal = _exoController;
                Debug.Log("[HealInput] No target found nearby. Targeting SELF.");
            }
            else
            {
                Debug.Log($"[HealInput] Target found: {exorcistToHeal.gameObject.name}");
            }

            if (exorcistToHeal.GetHealth < exorcistToHeal.GetMaxHealth)
            {
                _healer.IsHealing = true;
                _healer.ExorcistToHeal = exorcistToHeal;
                Debug.Log($"[HealInput] Starting Heal Timer. Target HP: {exorcistToHeal.GetHealth}/{exorcistToHeal.GetMaxHealth}");
            }
            else
            {
                Debug.LogWarning($"[HealInput] Heal aborted: Target {exorcistToHeal.gameObject.name} is already at MAX health.");
            }
        }
        else if (ctx.canceled)
        {
            Debug.Log("[HealInput] Key Released. Resetting Heal state and timer.");
            _healer.IsHealing = false;
            _healer.ExorcistToHeal = null;
        }

        _entityManager.SetComponentData(_entity, _healer);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void DestroyHeldMedkitServerRpc()
    {
        ulong itemNetObjId = _inventory.GetHeldItem();
        if (itemNetObjId == 0) return;

        if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out var netObj))
        {
            if (netObj.TryGetComponent(out Medkit medkit))
            {
                _inventory.RemoveHeldItem();
                _holder.IsHoldingItem = false;

                netObj.Despawn(true);

                UpdateStatesRpc(false);

                Debug.Log("[Heal] Medkit consumed and destroyed.");
            }
        }
    }

    private ExorcistController FindExorcistToHeal()
    {
        if (exorcists.Count == 0) return null;
        for (int i = exorcists.Count - 1; i >= 0; i--)
        {
            if (exorcists[i].GetHealth < exorcists[i].GetMaxHealth) return exorcists[i];
        }

        return null;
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
            if (_currentReadPaper != null)
            {
                _currentReadPaper.TogglePaper();
                _currentReadPaper = null;
                return;
            }

            IInteractable interactable = interactables[^1];
            if (interactable != null)
            {
                Debug.Log("[exorcistinteraction] interactable not null");
                if (interactable is Plate plate)
                {
                    Debug.Log("[exorcistinteraction] interactable is plate");
                    plate.Interact(_exoController, _inventory);
                    return;
                }
                else if (interactable is Door door)
                {
                    Debug.Log("[exorcistinteraction] interactable is door");
                    door.ToggleDoorServerRpc();
                    return;
                }
                else if (interactable is Paper paper)
                {
                    Debug.Log("[exorcistinteraction] interactable is paper");
                    _currentReadPaper = paper;
                    paper.TogglePaper();
                    return;
                }
                else
                {
                    if (interactable is Component comp)
                    {
                        FenceGate gate = comp.GetComponentInParent<FenceGate>();
                        if (gate != null)
                        {
                            Debug.Log("[exorcistinteraction] is gate");
                            gate.ToggleGateServerRpc();
                            return;
                        }
                    }
                    Debug.Log("[exorcistinteraction] couldnt interact with interactable");
                }
            }
        }
    }
}
