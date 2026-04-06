using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

public class ExorcistHUD : MonoBehaviour
{
    [SerializeField] private Slider healthSlider, breathSlider, healSlider;
    [SerializeField] private CanvasGroup breathCanvasGroup;
    [SerializeField] private RawImage blood;
    [SerializeField] private GameObject ControlLabels, HealContainer;
    [SerializeField] private TextMeshProUGUI R_interactLabel, F_interactLabel;


    private EntityManager _entityManager;
    private Entity _entity;
    private ShowControls _sc;
    private Healer _healer;

    private ExorcistController _exoController;
    //private ExorcistInteraction _exoInteraction;

    Swimmer _swimmer;


    private void Awake()
    {
        //_exoController = GetComponent<ExorcistController>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    void Start()
    {
        if (breathCanvasGroup != null) breathCanvasGroup.alpha = 0;
    }

    void Update()
    {
        if (_exoController == null)
        {
            FindLocalPlayer();
            return;
        }

        if (_entity == Entity.Null)
        {
            _entity = _exoController.PlayerEntity;
            if (_entity == Entity.Null) return;
        }

        ReadData();
        UpdateBars();
        UpdateInteractLabels();
        HandleShow();
        SetControlsVisibility();
    }

    private void ReadData()
    {
        _swimmer = _entityManager.GetComponentData<Swimmer>(_entity);
        _sc = _entityManager.GetComponentData<ShowControls>(_entity);
        _healer = _entityManager.GetComponentData<Healer>(_entity);
    }

    private void InitializePlayerLink()
    {
        //var query = _entityManager.CreateEntityQuery(
        //    typeof(Exorcist), typeof(UniversalMisc), typeof(Swimmer)
        //);
        //if (query.CalculateEntityCount() > 0)
        //{
        //    _entity = query.GetSingletonEntity();
        //}

        //_entity = _exoController.PlayerEntity;
    }

    private void FindLocalPlayer()
    {
        var players = FindObjectsByType<ExorcistController>(FindObjectsSortMode.None);
        foreach (ExorcistController p in players)
        {
            if (p.IsOwner)
            {
                _exoController = p;
                //_exoInteraction = _exoController.GetComponentInChildren<ExorcistInteraction>();
                //if (_exoInteraction == null) Debug.LogWarning("[ExorcistHUD] interaction null on findlocalplayer");
                break;
            }
        }
    }

    private void UpdateBars()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = MaxHealth;
            healthSlider.value = Mathf.Lerp(healthSlider.value, Health, Time.deltaTime * 5f);
        }

        if (breathSlider != null)
        {
            breathSlider.maxValue = _swimmer.MaxBreath;
            breathSlider.value = _swimmer.Breath;

            float opacity = (_swimmer.IsSwimming || _swimmer.Breath < _swimmer.MaxBreath) ? 1f : 0f;
            if (breathCanvasGroup != null)
            {
                breathCanvasGroup.alpha = Mathf.MoveTowards(breathCanvasGroup.alpha, opacity, Time.deltaTime * 2f);
            }
        }

        if (healSlider != null)
        {
            healSlider.maxValue = 4f;
            healSlider.value = Mathf.Lerp(healSlider.value, _healer.HealTimer, Time.deltaTime * 5f);
        }
    }

    private void UpdateInteractLabels()
    {
        ExorcistInteraction interaction = _exoController.GetComponentInChildren<ExorcistInteraction>();
        if (interaction != null)
        {
            if (R_interactLabel != null)
            {
                R_interactLabel.gameObject.SetActive(interaction.CanTakeItem());
            }
            else
                Debug.LogWarning("[exorcistHUD] R interact null");

            if (F_interactLabel != null)
            {
                F_interactLabel.gameObject.SetActive(interaction.CanInteract());
            }
            else
                Debug.LogWarning("[exorcistHUD] F interact null");
        }
    }

    private void HandleShow()
    {
        blood.enabled = (Health != MaxHealth);
        //HealContainer.SetActive(_healer.ExorcistToHeal != null);
        HealContainer.SetActive(_healer.HasMedkit && Health < MaxHealth);
    }
    private int Health => _exoController.GetHealth;
    private int MaxHealth => _exoController.GetMaxHealth;
    public void SetControlsVisibility() => ControlLabels.SetActive(_sc.RequestShowControls);
}
