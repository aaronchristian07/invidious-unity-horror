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

    private RendererManager _rendererManager;
    
    protected Entity _entity;
    protected EntityManager _entityManager;
    protected GhostSkillCooldownComponent _cd;
    [SerializeField] float screamTimer, appearTimer, tpTimer, atkTimer, specialTimer, visDuration;

    protected IGhostController ghostController;

    protected virtual void Awake()
    {
        _rendererManager = GetComponent<RendererManager>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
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
        if (!IsOwner) return;
        
        if (_cd.CanScream)
        {
            Debug.Log("play scream audio");
            // kuntiAudio playonehsot
            _cd.ScreamTimer = _cd.ScreamMax;
            UpdateData();
        }
    }
    public void UseAppear(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        if (_cd.CanAppear)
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
        if (!IsOwner) return;

        if (_cd.CanTeleport)
        {
            Debug.Log("skill tp");
            // tp
            _cd.TeleportTimer = _cd.TeleportMax;
            UpdateData();
        }
    }

    public void UseAttack(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        if (_cd.CanTeleport)
        {
            Debug.Log("skill attack");
            // attack
            _cd.AttackTimer = _cd.AttackMax;
            UpdateData();
        }
    }

    public abstract void UseSpecial(InputAction.CallbackContext ctx);
}
