using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class GhostSkills : NetworkBehaviour
{
    public struct GhostCooldownDto
    {
        public float ScreamTimer;
        public float AppearTimer;
        public float TeleportTimer;
        public float AttackTimer;
        public float SpecialTimer;
    }

    private KuntiController _kuntiController;  // kunti for now, universal for ghosts later
    private RendererManager _rendererManager;
    
    private Entity _entity;
    private EntityManager _entityManager;
    private GhostSkillCooldownComponent _cd;

    private void Awake()
    {
        _kuntiController = GetComponent<KuntiController>();  
        _rendererManager = GetComponent<RendererManager>();

        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _entity = _kuntiController.PlayerEntity;
    }

    private void Update()
    {
        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        ReadData();
    }

    private void InitializePlayerLink()
    {
        _entity = _kuntiController.PlayerEntity;
    }

    void ReadData()
    {
        if (_entityManager.HasComponent<GhostSkillCooldownComponent>(_entity))
        {
            _cd = _entityManager.GetComponentData<GhostSkillCooldownComponent>(_entity);
        }
    }

    private void UpdateData()
    {
        _kuntiController.UpdateAllTimers(new GhostCooldownDto
        {
            ScreamTimer = _cd.ScreamTimer,
            AppearTimer = _cd.AppearTimer,
            TeleportTimer = _cd.TeleportTimer,
            AttackTimer = _cd.AttackTimer,
            SpecialTimer = _cd.SpecialTimer
        });
    }

    public void UseScream()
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
    public void UseAppear()
    {
        if (!IsOwner) return;

        if (_cd.CanAppear)
        {
            Debug.Log("skill appear");
            _rendererManager.SetVisibility(true);
            _cd.AppearTimer = _cd.AppearMax;
            UpdateData();
        }
    }

    public void UseTeleport()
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

    public void UseAtack()
    {
        if (!IsOwner) return;

        if (_cd.CanTeleport)
        {
            Debug.Log("skill attack");
            // attack
            _cd.TeleportTimer = _cd.TeleportMax;
            UpdateData();
        }
    }

    public void UseSpecial()
    {
        if (!IsOwner) return;

        if (_cd.CanTeleport)
        {
            Debug.Log("skill special");
            // special fly
            _cd.TeleportTimer = _cd.TeleportMax;
            UpdateData();
        }
    }
}
