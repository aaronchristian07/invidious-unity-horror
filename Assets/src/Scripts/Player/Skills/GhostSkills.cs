using Unity.Entities;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static PhaseManager;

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

    protected CharacterController _cc;
    private RendererManager _rendererManager;
    private AttackHandler _attackHandler;

    private ItemSpawner spawner;
    protected PhaseManager phaseManager;

    protected int attackMultiplier;
    private float _searchRadius = 10f;
    private int _maxAttempts = 20;
    private bool _attackMode = false;
    private bool _showAttack = false;

    protected Entity _entity;
    protected EntityManager _entityManager;
    protected GhostSkillCooldownComponent _cd;
    [SerializeField] float screamTimer, appearTimer, tpTimer, atkTimer, specialTimer, visDuration;

    protected IGhostController ghostController;
    protected GhostAudio ghostAudio;

    //public bool AttackMode() => _attackMode;
    public bool ShowAttack => _showAttack;

    protected virtual void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _rendererManager = GetComponent<RendererManager>();
        _attackHandler = GetComponentInChildren<AttackHandler>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        
        ghostAudio = GetComponent<GhostAudio>();

        spawner = FindFirstObjectByType<ItemSpawner>();
        phaseManager = FindFirstObjectByType<PhaseManager>();

        attackMultiplier = 1;
    }

    protected virtual void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        ReadData();
        //HandleRenderers();
    }

    //private void HandleRenderers()
    //{
    //    _rendererManager.SetVisibility(_attackMode);
    //}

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
        if ((IsServer || IsOwner) && _cd.CanScream && ctx.started)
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
        if ((IsServer || IsOwner) && _cd.CanAppear && ctx.started && !_attackMode)  // cant appear when in attack mode because already visible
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
        if ((IsServer || IsOwner) && _cd.CanTeleport && ctx.started)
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
        if ((IsServer || IsOwner) && _cd.CanTeleport && ctx.started && _attackMode && phaseManager.GetCurrentPhase() == GamePhase.Hunting)
        {
            Debug.Log("skill attack");

            _attackHandler.ExecuteAttack(attackMultiplier);

            ghostAudio.PlayAttack();

            TriggerAttackAnimation();

            _attackMode = false;

            _cd.AttackTimer = _cd.AttackMax;
            UpdateData();
        }
        else
        {
            Debug.Log("failed to attack. attack mode: " + _attackMode);
        }
    }

    protected abstract void TriggerAttackAnimation();

    public abstract void UseSpecial(InputAction.CallbackContext ctx);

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
        if (ctx.started || ctx.performed)
        {
            _showAttack = true;
            if (IsOwner && _cd.CanAttack && phaseManager.GetCurrentPhase() == GamePhase.Hunting)
            {
                if (ctx.started)
                    _attackMode = true;
                _rendererManager.SetVisibilityFromSystem(true);
            }
            //else
            //{
            //    _attackMode = false;
            //    _rendererManager.SetVisibilityFromystem(false);
            //}
        }
        else
        {
            _showAttack = false;
            _attackMode = false;
            _rendererManager.SetVisibilityFromSystem(false);
        }
    }
}
