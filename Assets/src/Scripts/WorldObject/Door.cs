using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class Door : NetworkBehaviour, IInteractable
{
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngleOffset = 90f;
    [SerializeField] private float smoothSpeed = 4f;
    [SerializeField] AudioSource _audioSource;

    private NetworkVariable<bool> _isOpen = new NetworkVariable<bool>(false);

    private Quaternion _closedRotation, _openRotation;
    private Coroutine _animationCoroutine;

    private void Awake()
    {
        if (doorPivot != null)
        {
            _closedRotation = doorPivot.localRotation;
            _openRotation = _closedRotation * Quaternion.Euler(0, openAngleOffset, 0);
        }
    }

    public override void OnNetworkSpawn()
    {
        _isOpen.OnValueChanged += OndoorStateChanged;

        if (doorPivot != null)
            doorPivot.localRotation = _isOpen.Value ? _openRotation : _closedRotation;
    }

    public override void OnNetworkDespawn()
    {
        _isOpen.OnValueChanged -= OndoorStateChanged;
    }

    private void OndoorStateChanged(bool previousValue, bool newValue)
    {
        if (_animationCoroutine != null) StopCoroutine(_animationCoroutine);
        _audioSource.Play();
        _animationCoroutine = StartCoroutine(AnimateDoor(newValue));
    }

    private IEnumerator AnimateDoor(bool open)
    {
        Quaternion targetRotation = open ? _openRotation : _closedRotation;

        Debug.Log("[Door] animating");
        while (Quaternion.Angle(doorPivot.localRotation, targetRotation) > 0.1f)
        {
            float step = Time.deltaTime * smoothSpeed;
            doorPivot.localRotation = Quaternion.Slerp(
                doorPivot.localRotation,
                targetRotation,
                step
            );
            yield return new WaitForSeconds(step);
        }
        doorPivot.localRotation = targetRotation;

        Debug.Log("[Door] finsihed animating");
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void ToggleDoorServerRpc()
    {
        Debug.Log("[Door] set to: " + !_isOpen.Value);
        _isOpen.Value = !_isOpen.Value;
    }

    [ClientRpc]
    private void PlaySoundClientRpc()
    {
        _audioSource.Play();
    }
}
