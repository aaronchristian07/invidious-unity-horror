using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class FallDamageHandler : NetworkBehaviour
{
    [SerializeField] private float lethalHeight = 5f;

    private CharacterController _controller;
    private ExorcistController _exoController;
    private float _highestY;
    private bool _wasGrounded;

    private EntityManager _entityManager;
    private Entity _entity;
    private Swimmer _swimmer;
    
    void Awake() {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _controller = GetComponent<CharacterController>();
        _exoController = GetComponent<ExorcistController>();
    }

    void Start()
    {
        _wasGrounded = false;
        _highestY = transform.position.y;
    }

    private void Update()
    {
        if (!IsReady)
        {
            _highestY = transform.position.y;
            _wasGrounded = _controller.isGrounded;
            return;
        }

        //Debug.Log("FALL DAMAGE update");

        if (_entity == Entity.Null)
        {
            InitializePlayerLink();
            if (_entity == Entity.Null) return;
        }

        if (_wasGrounded && !_controller.isGrounded)
        {
            _highestY = transform.position.y;
        }


        // for jumping
        if (!_controller.isGrounded)
        {
            if (transform.position.y > _highestY)
            {
                _highestY = transform.position.y;
            }
        }

        if (!_wasGrounded && _controller.isGrounded)
        {
            HandleFall();
        }

        _wasGrounded = _controller.isGrounded;

        ReadData();
    }

    private void InitializePlayerLink()
    {
        //var query = _entityManager.CreateEntityQuery(typeof(Swimmer));
        //if (query.CalculateEntityCount() > 0)
        //{
        //    _entity = query.GetSingletonEntity();
        //}
        //Debug.Log("FALL DAMAGE initialize");
        _entity = _exoController.PlayerEntity;
    }

    void ReadData()
    {
        if (!IsReady) return;

        //Debug.Log("FALL DAMAGE Read");
        
        _swimmer = default;

        if (_entityManager.HasComponent<Swimmer>(_entity))
        {
            _swimmer = _entityManager.GetComponentData<Swimmer>(_entity);
        }
    }

    private void HandleFall()
    {
        if (!IsReady) return;
        
        //Debug.Log("FALL DAMAGE HandleFall");
        float dist = FallDistance;
        //Debug.Log("highest " + _highestY + " curent " + transform.position.y + " distance " + dist + " isSwimming " + _swimmer.IsSwimming);
        if (dist > lethalHeight && !_swimmer.IsSwimming)
        {
            ApplyDamage(1);
        }
    }

    private void ApplyDamage(int amount)
    {
        Debug.Log("FALL DAMAGE Apply");
        
        if (!IsReady) return;

        if (_exoController != null)
        {
            _exoController.ApplyDamageFromFall(amount);
        }
    }

    private float FallDistance => _highestY - transform.position.y;

    public float GetFallDistance() => FallDistance;

    private bool IsGrounded => _controller.isGrounded;

    public bool GetIsGrounded() => IsGrounded;

    public void ResetFallTracking()
    {
        //Debug.Log("FALL DAMAGE reset");
        
        _highestY = transform.position.y;
        _wasGrounded = true;
    }

    private bool IsReady => _controller.enabled && _exoController.IsLevelLoaded;
}