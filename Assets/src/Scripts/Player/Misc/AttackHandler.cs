using System.Collections.Generic;
using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    private List<ExorcistController> targetsInRange;

    private void Awake()
    {
        targetsInRange = new List<ExorcistController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            targetsInRange.Add(exoController);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ExorcistController exoController))
        {
            if (exoController != null && targetsInRange.Contains(exoController))
            {
                targetsInRange.Remove(exoController);
            }
        }
    }

    public void ExecuteAttack(int attackMultiplier)
    {
        for (int i = 0; i < targetsInRange.Count; i++)
        {
            ExorcistController exorcist = targetsInRange[i];
            exorcist.DecrementHealthServerRpc(attackMultiplier);
            Debug.Log($"[attackhandler] applying {attackMultiplier} to {exorcist}");
        }
    }
}
