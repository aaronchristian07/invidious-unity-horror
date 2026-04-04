using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class Lamp : NetworkBehaviour, IInteractable
{
    [SerializeField] private MeshRenderer _lampRenderer;
    private int _materialIndex = 0;

    private NetworkVariable<bool> _isShining = new NetworkVariable<bool>();
    private Light _lampLight;
    private Material _lampMaterial;
    [SerializeField] private Material InvisibleMaterial;

    public bool Shining => _isShining.Value;

    private void Awake()
    {
        _lampLight = GetComponent<Light>();
        if (_lampLight == null)
        {
            _lampLight = GetComponentInChildren<Light>();
        }


        if (_lampRenderer != null)
        {
            _lampMaterial = _lampRenderer.materials[_materialIndex];
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            _isShining.Value = true;
        }

        Debug.Log("[Lamp] lamp spawned in the network");
        _isShining.OnValueChanged += OnShiningChanged;
        UpdateVisuals(_isShining.Value);
    }

    public override void OnNetworkDespawn()
    {
        _isShining.OnValueChanged -= OnShiningChanged;
    }

    private void Start()
    {
        gameObject.tag = "Interactable";
    }

    private void OnShiningChanged(bool previousValue, bool newValue)
    {
        UpdateVisuals(newValue);
    }

    private void UpdateVisuals(bool isOn)
    {
        if (_lampLight != null) _lampLight.enabled = isOn;
        Debug.Log("[Lamp] update visuals: " + isOn);

        if (_lampRenderer != null)
        {
            Material[] currentMaterials = _lampRenderer.materials;

            if (_materialIndex >= 0 && _materialIndex < currentMaterials.Length)
            {
                if (isOn)
                {
                    currentMaterials[_materialIndex] = _lampMaterial;
                }
                else
                {
                    currentMaterials[_materialIndex] = InvisibleMaterial;
                }
                
                _lampRenderer.materials = currentMaterials;
            }
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void DisableLampServerRpc()
    {
        if (_isShining.Value)
        {
            _isShining.Value = false;
            StartCoroutine(ReenableRoutine());
            Debug.Log("[Lamp] disable lamp");
        }
        else
            Debug.Log("[Lamp] cant disable lamp because it's off");
    }

    private IEnumerator ReenableRoutine()
    {
        yield return new WaitForSeconds(5f);
        if (IsServer)
        {
            _isShining.Value = true;
            Debug.Log("[Lamp] reenabled lamp");
        }
    }
}
