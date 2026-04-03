using TMPro;
using Unity.Entities;
using UnityEngine;

public class GhostHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI GhostNameLabel, TeleportCooldownLabel, ScreamCooldownLabel, AppearCooldownLabel, SpecialCooldownLabel,
        Q_interactLabel, F_interactLabel;
    [SerializeField] GameObject ControlLabels, AttackIcon;
    private EntityManager _entityManager;
    private Entity _entity;

    private GhostSkillCooldownComponent _cd;
    private ShowControls _sc;
    //private Wewe _wewe;
    //private Tuyul _tuyul;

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
        UpdateInteractLabels();
        SetControlsVisibility();
        ToggleAttackIcon();
    }

    private void ReadData()
    {
        _cd = _entityManager.GetComponentData<GhostSkillCooldownComponent>(_entity);
        _sc = _entityManager.GetComponentData<ShowControls>(_entity);

        //if (_ghostController != null)
        //{
        //    if (_ghostController is WeweController weweController)
        //        _wewe = _entityManager.GetComponentData<Wewe>(_entity);
        //    else if (_ghostController is TuyulController tuyulController)
        //        _tuyul = _entityManager.GetComponentData<Tuyul>(_entity);
        //}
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

    private void UpdateInteractLabels()
    {
        if (Q_interactLabel != null)
        {
            if (_ghostController is TuyulController tuyulController)
            {
                if (tuyulController == null) return;

                var steal = tuyulController.GetComponent<TuyulSteal>();
                if (steal != null)
                {
                    Q_interactLabel.gameObject.SetActive(steal.CanTakeItem);
                }
            }
            else if (_ghostController is WeweController weweController)
            {
                if (weweController == null) return;
                
                var kidnap = weweController.GetComponent<PickupExorcistHandler>();
                if (kidnap != null)
                {
                    Q_interactLabel.gameObject.SetActive(kidnap.CanKidnap);
                }
            }

        }
        //if (F_interactLabel != null)
        //{

        //}
    }

    public void SetControlsVisibility() => ControlLabels.SetActive(_sc.RequestShowControls);

    private void ToggleAttackIcon()
    {
        if (_ghostController is KuntiController kuntiController)
        {
            GhostSkills skills = kuntiController.GetComponent<GhostSkills>();
            AttackIcon.SetActive(skills.AttackMode);
        }
        else if (_ghostController is KuntiController tuyulController)
        {
            GhostSkills skills = tuyulController.GetComponent<GhostSkills>();
            AttackIcon.SetActive(skills.AttackMode);
        }
        else if (_ghostController is KuntiController weweController)
        {
            GhostSkills skills = weweController.GetComponent<GhostSkills>();
            AttackIcon.SetActive(skills.AttackMode);
        }
    }
}
