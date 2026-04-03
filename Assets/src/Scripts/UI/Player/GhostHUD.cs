using TMPro;
using Unity.Entities;
using UnityEngine;

public class GhostHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI GhostNameLabel, TeleportCooldownLabel, ScreamCooldownLabel, AppearCooldownLabel, SpecialCooldownLabel;
    
    private EntityManager _entityManager;
    private Entity _entity;

    private GhostSkillCooldownComponent _cd;

    private IGhostController _ghostController;

    private void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }
    

    void Update()
    {
        if (_ghostController == null)
        {
            FindLocalPlayer();
            return;
        }

        if (_entity == Entity.Null)
        {
            _entity = _ghostController.PlayerEntity;
            if (_entity == Entity.Null) return;
        }

        ReadData();
        UpdateCooldowns();
    }

    private void ReadData()
    {
        _cd = _entityManager.GetComponentData<GhostSkillCooldownComponent>(_entity);
    }
    
    private void FindLocalPlayer()
    {
        var players = FindObjectsByType<KuntiController>(FindObjectsSortMode.None);
        foreach (var p in players)
        {
            if (p.IsOwner)
            {
                _ghostController = p;
                GhostNameLabel.text = "Kuntianak";
                break;
            }
        }
        var players1 = FindObjectsByType<TuyulController>(FindObjectsSortMode.None);
        foreach (var p in players1)
        {
            if (p.IsOwner)
            {
                _ghostController = p;
                GhostNameLabel.text = "Tuyul";
                break;
            }
        }
        var players2 = FindObjectsByType<WeweController>(FindObjectsSortMode.None);
        foreach (var p in players2)
        {
            if (p.IsOwner)
            {
                _ghostController = p;
                GhostNameLabel.text = "Wewegombel";
                break;
            }
        }

        if (_ghostController == null)
            Debug.LogWarning("[ghostHUD] ghostcontroller not found");
    }

    private void UpdateCooldowns()
    {
        if (TeleportCooldownLabel != null)
        {
            int cooldown = (int)_cd.TeleportTimer;
            if (cooldown == 0)
                TeleportCooldownLabel.gameObject.SetActive(false);
            else
            {
                TeleportCooldownLabel.gameObject.SetActive(true);
                TeleportCooldownLabel.text = cooldown.ToString();
            }
        }
        if (ScreamCooldownLabel != null)
        {
            int cooldown = (int)_cd.ScreamTimer;
            if (cooldown == 0)
                ScreamCooldownLabel.gameObject.SetActive(false);
            else
            {
                ScreamCooldownLabel.gameObject.SetActive(true);
                ScreamCooldownLabel.text = cooldown.ToString();
            }
        }
        if (AppearCooldownLabel != null)
        {
            int cooldown = (int)_cd.AppearTimer;
            if (cooldown == 0)
                AppearCooldownLabel.gameObject.SetActive(false);
            else
            {
                AppearCooldownLabel.gameObject.SetActive(true);
                AppearCooldownLabel.text = cooldown.ToString();
            }
        }
        if (SpecialCooldownLabel != null)
        {
            int cooldown = (int)_cd.SpecialTimer;
            if (cooldown == 0)
                SpecialCooldownLabel.gameObject.SetActive(false);
            else
            {
                SpecialCooldownLabel.gameObject.SetActive(true);
                SpecialCooldownLabel.text = cooldown.ToString();
            }
        }
    }
}
