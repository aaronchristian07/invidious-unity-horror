using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Netcode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.AI;
using static PhaseManager;

public class GhostAIController : NetworkBehaviour
{
    private float detectionRadius = 15f;
    private float roamRadius = 20f;
    private int teleportChance = 50;
    private float disturbRadius = 10f;
    private float attackModeRadius = 5f;
    private float attackRadius = 2f;
    protected int damage = 1;
    private bool _disableAppearSkill = false;

    private float interactionRadius = 5f;

    private NavMeshAgent _agent;
    [SerializeField] private Transform _currentTarget;
    private GameObject _currentTargetObject;
    private int _maxExplored = 5;
    
    public float stuckCheckInterval = 5f;
    public float minimumStuckDistance = 0.5f;
    
    [SerializeField] float distanceBetweenPlayer;
    [SerializeField] float distanceBetweenInteractable;
    
    private EntityManager entityManager;
    private Entity _entity;
    private AIGhostSkillCooldownComponent _cd;

    [SerializeField] private AudioClip teleportSound, screamSound, attackSound;
    private AudioSource _audioSource;
    private const float volume = 0.8f;
    private RendererManager _rendererManager;

    private ItemSpawner spawner;
    private float _searchRadius = 10f;
    private int _maxAttempts = 20;
    private PhaseManager phaseManager;
    private RitualManager ritualManager;

    NetworkVariable<bool> _isVisible = new NetworkVariable<bool>(false);
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetIsVisibleServerRpc(bool value) => _isVisible.Value = value;

    private List<GameObject> _visitedObjects = new List<GameObject>();
    
    [SerializeField] private List<Vector3> _exorcistMemory = new List<Vector3>();
    
    [SerializeField] private float _observationInterval = 3f;
    [SerializeField] private float _minPositionDistance = 5f;
    [SerializeField] private int _maxMemorySize = 15;
    [SerializeField] private float _recallChance = 0.7f;

    private Coroutine _trackingCoroutine;

    private Target _currentTargetType;
    private enum Target
    {
        None,
        Interactable,
        Player,
        Ritual
    }

    private GamePhase CurrentPhase()
    {
        if (phaseManager == null)
        {
            Debug.LogWarning("[GhostAI] phase man null on get");
            return GamePhase.Wandering;
        }
        else
        {
            return phaseManager.GetCurrentPhase();
        }
    }
    private bool CanDisturb()
    {
        ReadData();
        return _cd.CanAppear || _cd.CanScream;
    }

    public override void OnNetworkSpawn()
    {
        _isVisible.OnValueChanged += OnVisibilityChanged;
    }
    public override void OnNetworkDespawn()
    {
        _isVisible.OnValueChanged -= OnVisibilityChanged;
    }
    private void OnVisibilityChanged(bool previousValue, bool newValue)
    {
        Debug.Log("[GhostAI] setting visibility to " + newValue);
        //_rendererManager.RequestVisibilityServerRpc(newValue);
        //_rendererManager.SetVisibilityFromSystem(newValue);
        AIRequestVisibleServerRpc(newValue);
    }

    [ServerRpc]
    private void AIRequestVisibleServerRpc(bool value)
    {
        _rendererManager.SetVisibility(value);
    }

    protected virtual void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _audioSource = GetComponent<AudioSource>();
        _rendererManager = GetComponent<RendererManager>();
        if (_rendererManager == null) Debug.LogWarning("[GhostAI] renman null on start");

        phaseManager = FindFirstObjectByType<PhaseManager>();
        if (phaseManager == null) Debug.LogWarning("[GhostAI] phase man null on start");
        else Debug.Log("[GhostAI] phase man present on start");

        ritualManager = FindFirstObjectByType<RitualManager>();

        spawner = FindFirstObjectByType<ItemSpawner>();
        if (spawner == null)
        {
            Debug.LogWarning("[GhostAI] awake spawner null");
        }
        
        if (IsServer)
        {
            Debug.Log("[GhostAI] OnNetworkSpawn set to " + _isVisible.Value);
            _rendererManager.SetVisibility(_isVisible.Value);

            entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            _entity = entityManager.CreateEntity(
                typeof(LocalTransform),
                typeof(UniversalMisc),
                typeof(AIGhostSkillCooldownComponent),
                typeof(RendererManagerReference)
            );
            entityManager.SetComponentData(_entity, new UniversalMisc
            {
                IsMoving = false,
            });
            entityManager.SetComponentData(_entity, new AIGhostSkillCooldownComponent
            {
                ScreamMax = 15f,
                AppearMax = 20f,
                TeleportMax = 20f,
                AttackMax = 30f,
                SpecialMax = 35f,
                DisturbMax = 20f,
                VisibilityDurationLeft = 0f,
                IsCurrentlyVisible = false,
            });
            entityManager.SetComponentData(_entity, new RendererManagerReference
            {
                RendererManager = _rendererManager,
            });

            StartCoroutine(AI_BrainLoop());
            StartCoroutine(StuckDetectionLoop());
            //StartCoroutine(AI_TargetHandling());
            
            StartCoroutine(TeleportLogicLoop());

            _trackingCoroutine = StartCoroutine(TrackExorcistLoop());

            DisableWallCollision();

        }
    }
    
    private void ReadData()
    {
        if (_entity == Entity.Null || !entityManager.Exists(_entity)) return;

        _cd = entityManager.GetComponentData<AIGhostSkillCooldownComponent>(_entity);
    }

    private void DisableWallCollision()
    {
        int ghostLayer = LayerMask.NameToLayer("Ghost");
        int wallLayer = LayerMask.NameToLayer("Wall");
        Physics.IgnoreLayerCollision(ghostLayer, wallLayer, true);
    }

    public void SignalPhaseChange()
    {
        Debug.Log("[GhsostAI] received signal " + CurrentPhase());
        if (_agent != null)
        {
            if (CurrentPhase() != GamePhase.Wandering)
            {
                if (_trackingCoroutine != null) StopCoroutine(_trackingCoroutine);
            }
        }
    }

    private IEnumerator AI_BrainLoop()
    {
        while (true)
        {
            Debug.Log("[ghostAI} begin main loop");
            if (_visitedObjects.Count > _maxExplored)
                _visitedObjects.RemoveAt(0);    

            FindBestTarget();
            Debug.Log("[ghostAI} first best target");

            if (_currentTarget != null)
            {
                GameObject startedTarget = _currentTargetObject;
                Target startedTargetType = _currentTargetType;
                _agent.destination = _currentTarget.position;
                Debug.Log($"[GhostAI] heading to: {_currentTargetObject.name}");

                //while (_currentTarget != null &&
                //  (_agent.pathPending || _agent.remainingDistance > _agent.stoppingDistance))
                //{
                //    Debug.Log("[ghostAI} begin second loop");
                //    yield return new WaitForSeconds(0.5f);

                Debug.Log("[ghostAI} find second best target");
                FindBestTarget();

                if (_currentTargetObject != startedTarget &&
                    (int)_currentTargetType > (int)startedTargetType)
                {
                    Debug.Log($"[GhostAI] Target Swapped! Now pursuing: {_currentTargetObject.name}");
                    break;
                }
                else
                {
                    Debug.Log("[ghostAI} nvm dont swap");
                }

                Debug.Log("[ghostAI} pursue");
                if (_currentTarget != null) _agent.destination = _currentTarget.position;
                //}

                
                Debug.Log("[ghostAI} check if still walking to dst");
                //if (_currentTarget != null &&
                //    !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                if (_currentTarget != null)
                {
                    Debug.Log("[ghostAI} start target handling");
                    yield return StartCoroutine(AI_TargetHandling());
                }

                Debug.Log("[GhostAI] Interaction complete, target abandoned");

                if (!_visitedObjects.Contains(_currentTargetObject))
                {
                    if (_currentTargetObject != null)
                    {
                        if (_currentTargetObject.TryGetComponent(out ExorcistController _)) { Debug.Log("[GhostAI] dont add player to list"); }
                        else _visitedObjects.Add(_currentTargetObject);
                    }
                    _currentTarget = null;
                    _currentTargetObject = null;

                    Debug.Log("[GhostAI] added obj to list");
                }
            }
            else
            {
                _currentTarget = null;
                //_currentTargetTag = "";
                _currentTargetType = Target.None;
                RoamRandomly();
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void FindBestTarget()
    {
        Debug.Log("[GhostAI] finding best target " + ritualManager.RitualActive);

        ReadData();
        if (ritualManager.RitualActive && _cd.CanDisturb)
        {
            Debug.Log("[ghostAI] i know ritual is active");
            //_currentTargetObject = FindClosestUnvisitedWithTag("Ritual");
            _currentTargetObject = FindClosestFilledPlate();
            if (_currentTargetObject != null)
            {
                Debug.Log("[GhostAI] set dst to ritual");
                _currentTarget = _currentTargetObject.transform;
                //_currentTargetTag = "Ritual";
                _currentTargetType = Target.Ritual;
                return;
            }
            else
            {
                Debug.LogWarning("[ghostAI] target plate null");
            }
        }

        else if (CurrentPhase() == GamePhase.Wandering)
        {
            _currentTargetObject = FindClosestUnvisitedWithTag("Player");
            if (_currentTargetObject != null && CanDisturb())
            {
                _currentTarget = _currentTargetObject.transform;
                //_currentTargetTag = "Player";
                _currentTargetType = Target.Player;
                Debug.Log("[GhostAI] set dst to player");
                return;
            }
        }

        //else if (CurrentPhase() == GamePhase.Disturbing)
        else
        {
            _currentTargetObject = FindClosestUnvisitedWithTag("Player");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                //_currentTargetTag = "Player";
                _currentTargetType = Target.Player;
                Debug.Log("[GhostAI] set dst to player");
                return;
            }

            if (CurrentPhase() == GamePhase.Disturbing)
            {
                _currentTargetObject = FindClosestUnvisitedWithTag("Interactable");
                if (_currentTargetObject != null)
                {
                    _currentTarget = _currentTargetObject.transform;
                    //_currentTargetTag = "Interactable";
                    _currentTargetType = Target.Interactable;
                    Debug.Log("[GhostAI] set dst to Interactable"); 
                    return;
                }
            }
            
            _currentTarget = null;
            Debug.Log("[GhostAI] dst is null");
        }
    }

    private GameObject FindClosestUnvisitedWithTag(string tag)
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag(tag);
        GameObject closest = null;
        float minDistance = detectionRadius;
        //float minDistance = -1;

        foreach (GameObject t in targets)
        {
            if (_visitedObjects.Contains(t))
            {
                Debug.Log($"[GhostAI] '{t}' visited already. continuing");
                continue;
            };

            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist < minDistance)
            //if (minDistance == -1 || dist < minDistance)
            {
                minDistance = dist;
                closest = t;
                Debug.Log("[GhostAI] found new closest: " + closest);
            }
        }
        return closest;
    }

    private GameObject FindClosestFilledPlate()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Plate");
        GameObject closest = null;
        float minDistance = -1;

        foreach (GameObject t in targets)
        {
            Debug.Log($"[ghostAI] found plate {t}");
            if (t.TryGetComponent(out Plate plate))
            {
                if (!plate.IsFilled)
                {
                    Debug.Log($"[GhostAI] '{t}' is empty. continuing");
                    continue;
                }
                else
                {
                    Debug.Log($"[GhostAI] {t} is filled");
                }
            }

            float dist = Vector3.Distance(transform.position, t.transform.position);
            Debug.Log("[GhostAI] found filled plate with dist: " + dist);
            if (minDistance == -1 || dist < minDistance)
            {
                minDistance = dist;
                closest = t;
                Debug.Log("[GhostAI] found new closest: " + closest);
            }
            else Debug.Log("[GhostAI] plate not close enough");
        }
        return closest;
    }


    private void RoamRandomly()
    {
        Debug.Log("[GhostAI] try roam randomly");
        if (!_agent.hasPath || _agent.remainingDistance < 1f)
        {
            if (CurrentPhase() == GamePhase.Hunting)
            {
                if (UnityEngine.Random.value < _recallChance)
                {
                    Debug.Log("[ghostAI] roam to learned");
                    RoamToLearnedPosition();
                }
            }
            else
            {
                Debug.Log("[GhostAI] roam randomly finding random dir");
                Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * roamRadius + transform.position;
                if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamRadius, 1))
                {
                    Debug.Log("[GhostAI] set random dst");
                    _agent.destination = hit.position;
                }
            }
        }
    }

    private IEnumerator AI_TargetHandling()
    {
        //if (_currentTargetObject != null && _currentTargetTag != "")
        if (_currentTargetObject != null && _currentTargetType != Target.None)
        {
            Debug.Log("[ghostAI} handling...");
            switch (_currentTargetType)
            {
                case Target.Ritual:
                    float distanceBetweenRitual;
                    do
                    {
                        yield return new WaitForSeconds(1f);
                        if (_currentTargetObject == null)
                        {
                            yield break;
                        }
                        distanceBetweenRitual = Vector3.Distance(transform.position, _currentTargetObject.transform.position);
                        _currentTarget = _currentTargetObject.transform;
                    }
                    while (distanceBetweenRitual > interactionRadius);

                    Debug.Log("[GhostAI] near Ritual");

                    if (_currentTargetObject == null)
                    {
                        yield break;
                    }

                    if (_currentTargetObject.TryGetComponent(out Plate plate))
                    {
                        Debug.Log("[GhostAI] found lamp component");
                        if (!plate.IsFilled)
                        {
                            Debug.Log("[GhostAI] plate is not filled, abandoning");
                            AbandonTarget();
                            yield return null;
                        }

                        Debug.Log("[GhostAI] try disturb plate");
                        plate.DisturbItem();

                        ReadData();
                        _cd.DisturbTimer = _cd.DisturbMax;
                        entityManager.SetComponentData(_entity, _cd);
                    }
                    break;

                //case "Player":
                case Target.Player:
                    Debug.Log("[ghostAI} handling player");
                    //float distanceBetweenPlayer;
                    do
                    {
                        yield return new WaitForSeconds(0.5f);
                        if (_currentTargetObject == null) break;

                        distanceBetweenPlayer = Vector3.Distance(transform.position, _currentTargetObject.transform.position);
                        _currentTarget = _currentTargetObject.transform;

                        if (CurrentPhase() == GamePhase.Hunting)
                        {
                            if (distanceBetweenPlayer <= attackRadius)
                            {
                                if (!_isVisible.Value)  // if suddenly near player, give delay
                                {
                                    AttackMode(true);
                                    yield return new WaitForSeconds(0.5f);
                                }
                                HandleAttack();
                            }
                            else if (distanceBetweenPlayer <= attackModeRadius)
                                AttackMode(true);
                            else AttackMode(false);
                        }
                        else if (distanceBetweenPlayer <= disturbRadius)
                        {
                            HandleDisturbSkills();
                        }
                    }
                    while (distanceBetweenPlayer <= detectionRadius);
                    break;

                //case "Interactable":
                case Target.Interactable:
                    Debug.Log("[GhostAI] handling Interactable");
                    //float distanceBetweenInteractable;
                    do
                    {
                        yield return new WaitForSeconds(0.5f);
                        if (_currentTargetObject == null)
                        {
                            yield break;
                        }
                        distanceBetweenInteractable = Vector3.Distance(transform.position, _currentTargetObject.transform.position);
                        _currentTarget = _currentTargetObject.transform;
                    }
                    while (distanceBetweenInteractable > interactionRadius);

                    Debug.Log("[GhostAI] near Interactable");

                    if (_currentTargetObject == null)
                    {
                        yield break;
                    }

                    if (_currentTargetObject.TryGetComponent(out Lamp lamp))
                    {
                        Debug.Log("[GhostAI] found lamp component");
                        if (!lamp.Shining)
                        {
                            Debug.Log("[GhostAI] lamp is off, abandoning");
                            AbandonTarget();
                        }

                        Debug.Log("[GhostAI] try disable lamp");
                        lamp.DisableLampServerRpc();
                    }

                    else if (_currentTargetObject.TryGetComponent(out FenceGate gate))
                    {
                        Debug.Log("[GhostAI] toggle gate component");
                        gate.ToggleGateServerRpc();
                    }

                    break;
            }
        }
        //yield return new WaitForSeconds(2);
    }

    private IEnumerator StuckDetectionLoop()
    {
        while (true)
        {
            Vector3 startPos = transform.position;
            yield return new WaitForSeconds(stuckCheckInterval);
            Debug.Log("[GhostAI] checking for stuck");

            //if (_agent.hasPath && _agent.remainingDistance > _agent.stoppingDistance)
            //{
                float distMoved = Vector3.Distance(transform.position, startPos);
                //Debug.Log($"[GhostAI] moved {distMoved} from last posiiton");
                if (distMoved < minimumStuckDistance)
                {
                    Debug.LogWarning($"[GhostAI] stuck. abandoning: {_currentTargetObject}");
                    TeleportServerRpc();
                    AbandonTarget();
                    _agent.ResetPath();
                }
            //}
        }
    }

    private void AbandonTarget()
    {
        if (_currentTargetObject != null)
        {
            if (_currentTargetObject.TryGetComponent(out ExorcistController _)) { Debug.Log("[GhostAI] abandon. dont add player to hashset"); }
            else _visitedObjects.Add(_currentTargetObject);
        }

        _currentTarget = null;
        _currentTargetObject = null;
    }

    private IEnumerator TeleportLogicLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            int chance = UnityEngine.Random.Range(1, 101);
            if (_currentTarget == null &&
                chance <= teleportChance &&
                //(_currentTargetTag == "" || _currentTargetTag == "Interactable"))
                (_currentTargetType == Target.None || _currentTargetType == Target.Interactable))
            {
                //AITeleportTrigger();
                Debug.Log("[GhostAI] gacha teleport success");
                HandleTeleport();
            }
        }
    }

    private void HandleTeleport()
    {
        ReadData();
        if (_cd.CanTeleport)
        {
            AITeleportTrigger();
            Debug.Log("[GhostAI] trigger teleport");
        }
        else
        {
            Debug.Log("[GhostAI] wanted to teleport but cannot");
        }
    }

    private void AITeleportTrigger()
    {
        TeleportServerRpc();
    }

    [ServerRpc]
    private void TeleportServerRpc()
    {
        if (spawner == null)
        {
            Debug.LogWarning("[GhostAI] server tried to teleport but spawner null");
            return;
        }
        Vector3 teleportTarget = spawner.GetRandomPointOnNavMesh(_searchRadius, _maxAttempts);
        _cd.TeleportTimer = _cd.TeleportMax;
        entityManager.SetComponentData(_entity, _cd);

        Debug.Log("[GhostAI] teleporting to: " + teleportTarget);
        _agent.Warp(teleportTarget);
    }

    private void AttackMode(bool value)
    {
        if (_cd.CanAttack && value)
        {
            SetIsVisibleServerRpc(value);
            _disableAppearSkill = value;
            Debug.Log("[GhostAI] enable attack mode");
        }
        else
        {
            Debug.Log("[GhostAI] cannot attack mode because cooldown");
            SetIsVisibleServerRpc(false);
        }
    }

    private void HandleAttack()
    {
        ReadData();
        try
        {
            distanceBetweenPlayer = Vector3.Distance(transform.position, _currentTargetObject.transform.position);

            if (_cd.CanAttack && distanceBetweenPlayer <= attackRadius && _currentTargetType == Target.Player)
                TriggerAttack();
            else
            {
                Debug.Log($"[GhostAI] failed to trigger attack {_cd.CanAttack} {distanceBetweenPlayer} {_currentTargetType}");
            }
        }
        catch (NullReferenceException e)
        {
            Debug.LogWarning("[ghostAI] null target when attack: " + e);
            return;
        }
    }

    private void TriggerAttack()
    {
        Debug.Log("[GhostAI] triggered attack");
        if (_currentTargetObject != null)
        {
            Debug.Log("[GhostAI] not null");
            if (_currentTargetObject.TryGetComponent(out ExorcistController exorcistController))
            {
                exorcistController.DecrementHealthServerRpc(damage);
                _cd.AttackTimer = _cd.AttackMax;
                entityManager.SetComponentData(_entity, _cd);
                AttackMode(false);
                Debug.Log("[GhostAI] applying 1 damage to exorcist");
            }
        }
    }

    private bool CanReallyAppear => _cd.CanAppear && !_disableAppearSkill;
    private void HandleDisturbSkills()
    {
        ReadData();

        if (_cd.CanScream || _cd.CanAppear)
        {
            if (_cd.CanScream && _cd.CanAppear)
            {
                if (UnityEngine.Random.value > 0.5f) TriggerScream();
                else TriggerAppear();
            }
            else if (_cd.CanScream) TriggerScream();
            else if (_cd.CanAppear) TriggerAppear();
        }
    }

    private void TriggerScream()
    {
        Debug.Log("[GhostAI] triggering scream");
        UseScream();
        AbandonPlayerAfterDelay(3f);
    }

    private void TriggerAppear()
    {
        Debug.Log("[GhostAI] triggering appear");
        AppearServerRpc();
        AbandonPlayerAfterDelay(1.5f);
    }

    private void UseScream()
    {
        if (_audioSource == null)
        {
            Debug.LogWarning("[GhostAI] server tried to appaer but source null");
            return;
        }
        
        _audioSource.PlayOneShot(screamSound, volume);
        _cd.ScreamTimer = _cd.ScreamMax;
        entityManager.SetComponentData(_entity, _cd);

        Debug.Log("[GhostAI] executed scream");
    }

    [ServerRpc]
    private void AppearServerRpc()
    {
        Debug.Log("[GhostAI] Appear skill. setting to true");
        _isVisible.Value = true;
        _cd.VisibilityDurationLeft = 1f;
        _cd.AppearTimer = _cd.AppearMax;
        entityManager.SetComponentData(_entity, _cd);

        Debug.Log("[GhostAI] executed appear");
    }

    private IEnumerator AbandonPlayerAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        Debug.Log("[GhostAI] disturb done. abandoning player");
        if (_currentTargetType == Target.Player)
        {
            _currentTarget = null;
            _currentTargetType = Target.None;
        }
    }

    private IEnumerator TrackExorcistLoop()
    {
        while (true)
        {
            if (CurrentPhase() == GamePhase.Wandering)
            {
                ObserveExorcist();
            }
            yield return new WaitForSeconds(_observationInterval);
        }
    }

    private void ObserveExorcist()
    {
        GameObject exorcistObj = GameObject.FindGameObjectWithTag("Player");
        if (exorcistObj == null) return;

        Vector3 observedPosition = exorcistObj.transform.position;

        bool isFarEnough = _exorcistMemory.Count == 0 || Vector3.Distance(_exorcistMemory[^1], observedPosition) >= _minPositionDistance;

        if (!isFarEnough) return;

        _exorcistMemory.Add(observedPosition);
        Debug.Log($"[GhostAI] Recorded exorcist position: {observedPosition}. len: {_exorcistMemory.Count}");

        if (_exorcistMemory.Count > _maxMemorySize)
        {
            _exorcistMemory.RemoveAt(0);
        }
    }

    private Vector3? RecallExorcistPosition()
    {
        if (_exorcistMemory.Count == 0) return null;
        
        Vector3 chosen;

        chosen = _exorcistMemory[UnityEngine.Random.Range(0, _exorcistMemory.Count)];

        Debug.Log($"[GhostAI] Recalling exorcist position: {chosen}");
        return chosen;
    }

    private bool RoamToLearnedPosition()
    {
        Vector3? recalled = RecallExorcistPosition();
        if (recalled == null)
        {
            Debug.Log("[ghostAI] recalled is null");
            return false;
        }

        Debug.Log("[ghostAI] going to recalled posoiton");
        if (NavMesh.SamplePosition(recalled.Value, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            Debug.Log("[ghostAI] sample success");
            _agent.destination = hit.position;
            return true;
        }
        return false;
    }
}
