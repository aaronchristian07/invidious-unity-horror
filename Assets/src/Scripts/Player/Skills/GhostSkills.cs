using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class GhostSkills : NetworkBehaviour
{
    public struct GhostCooldownDto
    {
        public float ScreamTimer;
        public float AppearTimer;
        public float TeleportTimer;
        public float AttackTimer;
        public float SpecialTimer;
        public float VisibilityDurationLeft;
    }

    [SerializeField] private List<GameObject> _spawnpoints;

    protected CharacterController _cc;
    private RendererManager _rendererManager;
    private AttackHandler _attackHandler;

    private ItemSpawner spawner;

    private float _searchRadius = 10f;
    private int _maxAttempts = 20;
    private bool _attackMode = false;

    protected Entity _entity;
    protected EntityManager _entityManager;
    protected GhostSkillCooldownComponent _cd;
    [SerializeField] float screamTimer, appearTimer, tpTimer, atkTimer, specialTimer, visDuration;

    protected IGhostController ghostController;
    protected GhostAudio ghostAudio;

    protected virtual void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _rendererManager = GetComponent<RendererManager>();
        _attackHandler = GetComponentInChildren<AttackHandler>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        
        ghostAudio = GetComponent<GhostAudio>();

        spawner = FindFirstObjectByType<ItemSpawner>();

        //SpawnpointsInit();

        if (_cc == null)
        {
            Debug.LogWarning("cc not found");
        }
    }

    protected virtual void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        ReadData();
    }

    protected abstract void InitializePlayerLink();

    protected virtual void ReadData()
    {
        if (_entityManager.HasComponent<GhostSkillCooldownComponent>(_entity))
        {
            _cd = _entityManager.GetComponentData<GhostSkillCooldownComponent>(_entity);
            screamTimer = _cd.ScreamTimer;
            appearTimer = _cd.AppearTimer;
            tpTimer = _cd.TeleportTimer;
            specialTimer = _cd.SpecialTimer;
            visDuration = _cd.VisibilityDurationLeft;
        }
    }

    protected void UpdateData()
    {
        ghostController.UpdateAllTimers(new GhostCooldownDto
        {
            ScreamTimer = _cd.ScreamTimer,
            AppearTimer = _cd.AppearTimer,
            TeleportTimer = _cd.TeleportTimer,
            AttackTimer = _cd.AttackTimer,
            SpecialTimer = _cd.SpecialTimer,
            VisibilityDurationLeft = _cd.VisibilityDurationLeft,
        });
    }

    public void UseScream(InputAction.CallbackContext ctx)
    {
        if (IsOwner && _cd.CanScream || ctx.started)
        {
            Debug.Log("scream trigger");
            Debug.Log("play scream audio");
            ghostAudio.PlayScream();
            _cd.ScreamTimer = _cd.ScreamMax;
            UpdateData();
        }
    }
    public void UseAppear(InputAction.CallbackContext ctx)
    {
        Debug.Log("appear trigger");
        if (IsOwner && _cd.CanAppear && ctx.started)
        {
            Debug.Log("skill appear");
            _rendererManager.SetVisibility(true);
            _cd.AppearTimer = _cd.AppearMax;
            _cd.VisibilityDurationLeft = 1f;
            UpdateData();
        }
    }

    public void UseTeleport(InputAction.CallbackContext ctx)
    {
        Debug.Log("tp trigger");
        if (IsOwner && _cd.CanTeleport && ctx.started)
        {
            Debug.Log("skill teleport");
            TeleportServerRpc();
            ghostAudio.PlayTeleport();
            _cd.TeleportTimer = _cd.TeleportMax;
            UpdateData();
        }
    }

    public void UseAttack(InputAction.CallbackContext ctx)
    {
        if (IsOwner && _cd.CanTeleport && ctx.started && _attackMode)
        {
            Debug.Log("skill attack");
            _attackHandler.ExecuteAttack();
            ghostAudio.PlayAttack();
            _cd.AttackTimer = _cd.AttackMax;
            UpdateData();
        }
        else
        {
            Debug.Log("failed to attack. attack mode: " + _attackMode);
        }
    }

    public abstract void UseSpecial(InputAction.CallbackContext ctx);

    //private Vector3 GetRandomPointOnNavMesh()
    //{
    //    GameObject sp = _spawnpoints[Random.Range(0, _spawnpoints.Count)];
    //    for (int i = 0; i < _maxAttempts; i++)
    //    {
    //        Vector3 randomPoint = sp.transform.position + Random.insideUnitSphere * _searchRadius;

    //        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
    //        {
    //            return hit.position;
    //        }
    //    }

    //    Debug.LogWarning("cant find navmesh location - ghostSkills - tp");
    //    return transform.position + Vector3.up * 1.5f;
    //}

    //private void SpawnpointsInit()
    //{
    //    ItemSpawner spawner = FindFirstObjectByType<ItemSpawner>();
    //    if (spawner == null)
    //    {
    //        Debug.LogError("Cannot find Item Spawner! -Ghost Skills");
    //        return;
    //    }
    //    _spawnpoints = spawner.Spawnpoints;
    //}

    //[ServerRpc]
    //private void TeleportServerRpc()
    //{
    //    //Vector3 teleportTarget = GetRandomPointOnNavMesh();
    //    Vector3 teleportTarget = spawner.GetRandomPointOnNavMesh(_searchRadius, _maxAttempts);
    //    Debug.Log("tp target " + teleportTarget);
    //    _cc.enabled = false;

    //    transform.position = teleportTarget;
    //    _cc.enabled = true;
    //}
    [ServerRpc]
    private void TeleportServerRpc()
    {
        Vector3 teleportTarget = spawner.GetRandomPointOnNavMesh(_searchRadius, _maxAttempts);
        Debug.Log("TP target: " + teleportTarget);

        TeleportClientRpc(teleportTarget);
    }

    [ClientRpc]
    private void TeleportClientRpc(Vector3 target)
    {
        if (_cc != null) _cc.enabled = false;

        transform.position = target;
        Debug.Log("Client moved to: " + target);

        if (_cc != null) _cc.enabled = true;
    }

    public void OnAttackMode(InputAction.CallbackContext ctx)
    {
        if (IsOwner && _cd.CanAttack && (ctx.started || ctx.performed))
        {
            _attackMode = true;
        }
        else
            _attackMode = false;
    }
}
