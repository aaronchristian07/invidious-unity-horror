using Unity.Entities;
using Unity.Netcode;
using UnityEngine;

public class FallDamageHandler : NetworkBehaviour
{
    [SerializeField] private float lethalHeight = 5f;

    private CharacterController _controller;
    private float _highestY;
    private bool _wasGrounded;

    private EntityManager _entityManager;
    private Entity _entity;
    private Swimmer _swimmer;

    private void Start()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _controller = GetComponent<CharacterController>();
        _wasGrounded = true;
        InitializePlayerLink();
    }

    private void Update()
    {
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
        var query = _entityManager.CreateEntityQuery(typeof(Swimmer));
        if (query.CalculateEntityCount() > 0)
        {
            _entity = query.GetSingletonEntity();
        }
    }

    void ReadData()
    {
        _swimmer = default;

        if (_entityManager.HasComponent<Swimmer>(_entity))
        {
            _swimmer = _entityManager.GetComponentData<Swimmer>(_entity);
        }
    }

    private void HandleFall()
    {
        if (FallDistance > lethalHeight && !_swimmer.IsSwimming)
        {
            ApplyDamage(1);
        }
    }

    private void ApplyDamage(int amount)
    {
        ExorcistController _exorcistController = GetComponent<ExorcistController>();
        if (_exorcistController != null)
        {
            _exorcistController.ApplyDamageFromFall(amount);
        }
    }

    private float FallDistance => _highestY - transform.position.y;

    public float GetFallDistance()
    {
        return FallDistance;
    }

    private bool IsGrounded => _controller.isGrounded;

    public bool GetIsGrounded()
    {
        return IsGrounded;
    }
}