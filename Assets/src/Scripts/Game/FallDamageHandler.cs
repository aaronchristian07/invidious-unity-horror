using UnityEngine;
using Unity.Netcode;

public class FallDamageHandler : NetworkBehaviour
{
    [SerializeField] private float lethalHeight = 5f;

    private CharacterController _controller;
    private float _highestY;
    private bool _wasGrounded;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _wasGrounded = true;
    }

    private void Update()
    {
        if (_wasGrounded && !_controller.isGrounded)
        {
            _highestY = transform.position.y;
        }
        
        if (!_wasGrounded && _controller.isGrounded)
        {
            CalculateFall();
        }

        _wasGrounded = _controller.isGrounded;
    }

    private void CalculateFall()
    {
        float fallDistance = _highestY - transform.position.y;

        if (fallDistance > lethalHeight)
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
}