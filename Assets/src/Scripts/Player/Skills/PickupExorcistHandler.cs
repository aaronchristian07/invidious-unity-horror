using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class PickupExorcistHandler : MonoBehaviour
{
    private WeweController _weweController;
    
    private EntityManager _entityManager;
    private Entity _playerEntity;
    private GhostSkillCooldownComponent _cd;

    [SerializeField] private List<ExorcistController> targetsInRange;

    public bool CanKidnap()
    {
        ReadData();
        return targetsInRange.Count > 0 && _cd.CanSpecial;
    }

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
            else
                Debug.Log("[kidnap] initialized entity");
        }
    }

    private void InitializePlayerLink()
    {
        _playerEntity = _weweController.PlayerEntity;
    }
    private void ReadData()
    {
        if (_playerEntity == Entity.Null || !_entityManager.Exists(_playerEntity))
        {
            Debug.LogWarning("[exorcistinteraction] null entity");
            return;
        }

        _cd = _entityManager.GetComponentData<GhostSkillCooldownComponent>(_playerEntity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            targetsInRange.Add(exoController);
            Debug.Log("[kidnap] exorcist enter");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && targetsInRange.Contains(exoController))
            {
                targetsInRange.Remove(exoController);
                Debug.Log("[kidnap] exorcist exit");
            }
        }
    }

    public ExorcistController ExecutePickup()
    {
        Debug.Log("[kidnap] execute pickup");
        Wewe wewe = _entityManager.GetComponentData<Wewe>(_playerEntity);
        if (targetsInRange.Count <= 0 || wewe.IsHoldingExorcist) return null;

        Debug.Log("[kidnap] target list filled and not holding exoricst");
        ExorcistController exorcist = targetsInRange[^1];
        if (exorcist == null) return null;
        Debug.Log("[kidnap] exorcist not null");

        OnExorcistPickedUp(exorcist);
        _weweController.SetHoldingItem(true);

        Debug.Log("[kidnap] returning exorcist");
        return exorcist;
    }

    private void OnExorcistPickedUp(ExorcistController exorcist)
    {
        Debug.Log("[kidnap] exorcist on picked up");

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
