using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

public class ExorcistHUD : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider breathSlider;
    [SerializeField] private CanvasGroup breathCanvasGroup;
    [SerializeField] private RawImage blood;

    private EntityManager _entityManager;
    private Entity _playerEntity;
    private bool _isInitialized = false;


    UniversalMisc _misc;
    Swimmer _swimmer;

    void Start()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        
        if (breathCanvasGroup != null) breathCanvasGroup.alpha = 0;
    }

    void Update()
    {
        if (!_isInitialized)
        {
            InitializePlayerLink();
            return;
        }

        if (!_entityManager.Exists(_playerEntity)) return;

        ReadData();
        UpdateBars();
        HandleShowBlood();
    }

    private void ReadData()
    {
        _misc = _entityManager.GetComponentData<UniversalMisc>(_playerEntity);
        _swimmer = _entityManager.GetComponentData<Swimmer>(_playerEntity);
    }

    private void InitializePlayerLink()
    {
        var query = _entityManager.CreateEntityQuery(typeof(Exorcist), typeof(UniversalMisc), typeof(Swimmer));
        if (query.CalculateEntityCount() > 0)
        {
            _playerEntity = query.GetSingletonEntity();
            _isInitialized = true;
        }
    }

    private void UpdateBars()
    {

        if (healthSlider != null)
        {
            healthSlider.maxValue = _misc.MaxHealth;
            healthSlider.value = Mathf.Lerp(healthSlider.value, _misc.Health, Time.deltaTime * 5f);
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
    }

    public void HandleShowBlood()
    {
        blood.enabled = _misc.Health != _misc.MaxHealth;
    }
}
