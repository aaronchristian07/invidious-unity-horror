using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class FenceGate : NetworkBehaviour, IInteractable
{
    [SerializeField] private Transform leftGatePivot, rightGatePivot;
    [SerializeField] private float leftOpenAngleOffset = -90f;
    [SerializeField] private float rightOpenAngleOffset = 90f;
    [SerializeField] private float smoothSpeed = 4f;
    [SerializeField] AudioSource _audioSource;

    private NetworkVariable<bool> _isOpen = new NetworkVariable<bool>(false);

    private Quaternion _leftClosedRotation, _rightClosedRotation;
    private Quaternion _leftOpenRotation, _rightOpenRotation;
    private Coroutine _animationCoroutine;

    private void Awake()
    {
        if (leftGatePivot != null)
        {
            _leftClosedRotation = leftGatePivot.localRotation;
            _leftOpenRotation = _leftClosedRotation * Quaternion.Euler(0, 0, leftOpenAngleOffset);
        }

        if (rightGatePivot != null)
        {
            _rightClosedRotation = rightGatePivot.localRotation;
            _rightOpenRotation = _rightClosedRotation * Quaternion.Euler(0, 0, rightOpenAngleOffset);
        }
    }

    public override void OnNetworkSpawn()
    {
        _isOpen.OnValueChanged += OnGateStateChanged;

        if (leftGatePivot != null)
            leftGatePivot.localRotation = _isOpen.Value ? _leftOpenRotation : _leftClosedRotation;

        if (rightGatePivot != null)
            rightGatePivot.localRotation = _isOpen.Value ? _rightOpenRotation : _rightClosedRotation;
    }

    public override void OnNetworkDespawn()
    {
        _isOpen.OnValueChanged -= OnGateStateChanged;
    }

    private void OnGateStateChanged(bool previousValue, bool newValue)
    {
        if (_animationCoroutine != null) StopCoroutine(_animationCoroutine);
        _audioSource.Play();
        _animationCoroutine = StartCoroutine(AnimateGate(newValue));
    }

    private IEnumerator AnimateGate(bool open)
    {
        Quaternion leftTarget = open ? _leftOpenRotation : _leftClosedRotation;
        Quaternion rightTarget = open ? _rightOpenRotation : _rightClosedRotation;

        while (Quaternion.Angle(leftGatePivot.localRotation, leftTarget) > 0.1f)
        {
            float step = Time.deltaTime * smoothSpeed;

            if (leftGatePivot != null)
                leftGatePivot.localRotation = Quaternion.Slerp(leftGatePivot.localRotation, leftTarget, step);

            if (rightGatePivot != null)
                rightGatePivot.localRotation = Quaternion.Slerp(rightGatePivot.localRotation, rightTarget, step);

            yield return new WaitForSeconds(step);
        }

        if (leftGatePivot != null) leftGatePivot.localRotation = leftTarget;
        if (rightGatePivot != null) rightGatePivot.localRotation = rightTarget;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void ToggleGateServerRpc()
    {
        _isOpen.Value = !_isOpen.Value;
    }

    [ClientRpc]
    private void PlaySoundClientRpc()
    {
        _audioSource.Play();
    }
}