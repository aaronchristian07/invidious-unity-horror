using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class PickupExorcistHandler : MonoBehaviour
{
    private WeweController _weweController;
    private EntityManager _entityManager;
    private Entity _playerEntity;

    [SerializeField] private List<ExorcistController> targetsInRange;

    private void Awake()
    {
        targetsInRange = new List<ExorcistController>();
        _weweController = GetComponentInParent<WeweController>();
        if (_weweController == null) Debug.LogError("Cannot find wewe controller");
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    void Update()
    {
        if (_playerEntity == Entity.Null)
        {
            InitializePlayerLink();
            if (_playerEntity == Entity.Null) return;
        }
    }

    private void InitializePlayerLink()
    {
        _playerEntity = _weweController.PlayerEntity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            targetsInRange.Add(exoController);
            Debug.Log("pick up enter");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && targetsInRange.Contains(exoController))
            {
                targetsInRange.Remove(exoController);
                Debug.Log("pick up leave");
            }
        }
    }

    public ExorcistController ExecutePickup()
    {
        Debug.Log("Received execute");
        if (targetsInRange.Count <= 0) return null;
        Debug.Log("0 targets");
        ExorcistController exorcist = targetsInRange[0];
        if (exorcist == null) return null;
        Debug.Log("exorcist deteceted");

        OnExorcistPickedUp  (exorcist);
        _weweController.SetHoldingItem(true);
        return exorcist;
    }

    private void OnExorcistPickedUp(ExorcistController exorcist)
    {
        Debug.Log("On picked up");
        //exorcist.SetBeingHeld(true);
        //exorcist.SetEnabledCharacterController(false);
        //exorcist.SetEnabledPlayerInput(false);
        exorcist.SetBeingHeldServerRpc(true);
        exorcist.SetEnabledCharacterControllerServerRpc(false);
        exorcist.SetEnabledPlayerInputServerRpc(false);

        Wewe wewe = _entityManager.GetComponentData<Wewe>(_playerEntity);
        wewe.IsHoldingExorcist = true;
        wewe.TimeHeld = 0f;
        wewe.HeldExorcist = exorcist;
        wewe.WeweController = _weweController;
        _entityManager.SetComponentData(_playerEntity, wewe);

        ulong exorcistNetObjId = exorcist.GetComponent<NetworkObject>().NetworkObjectId;
        _weweController.AttachExorcistServerRpc(exorcistNetObjId);  
    }
}
