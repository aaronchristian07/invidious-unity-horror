using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
using System.Collections;
using System.Collections.Generic;
using static PhaseManager;

public class GhostAIController : NetworkBehaviour
{
    private float detectionRadius = 15f;
    private float roamRadius = 20f;
    private float teleportChance = 0.05f;
    
    public float interactionWaitTime = 1.5f;
    private float interactionRadius = 5f;

    private NavMeshAgent _agent;
    [SerializeField] private Transform _currentTarget;
    private GameObject _currentTargetObject;
    private string _currentTargetTag;

    private Coroutine _targetHandlingCoroutine;
    
    public float stuckCheckInterval = 3f;
    public float minimumStuckDistance = 0.5f;
    private Vector3 _lastPosition;
    private float _stuckTimer;

    [SerializeField] float distanceBetweenPlayer;
    [SerializeField] float distanceBetweenInteractable;

    private List<GameObject> _visitedObjects = new List<GameObject>();

    private GamePhase CurrentPhase => PhaseManager.Instance.GetCurrentPhase();

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        if (IsServer)
        {
            StartCoroutine(AI_BrainLoop());
            StartCoroutine(StuckDetectionLoop());
            //StartCoroutine(AI_TargetHandling());
            StartCoroutine(TeleportLogicLoop());

            DisableWallCollision();
        }
    }
    
    private void DisableWallCollision()
    {
        int ghostLayer = LayerMask.NameToLayer("Ghost");
        int wallLayer = LayerMask.NameToLayer("Wall");
        Physics.IgnoreLayerCollision(ghostLayer, wallLayer, true);
    }

    private IEnumerator AI_BrainLoop()
    {
        while (true)
        {
            if (_visitedObjects.Count > 10)
                _visitedObjects.RemoveAt(0);    

            FindBestTarget();

            if (_currentTarget != null)
            {
                _agent.destination = _currentTarget.position;
                Debug.Log($"[GhostAI] heading to: {_currentTargetObject.name}");

                yield return new WaitUntil(() =>
                    _currentTarget == null ||
                    (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                );

                if (_currentTarget != null)
                {
                    yield return StartCoroutine(AI_TargetHandling());
                }

                Debug.Log("[GhostAI] Interaction complete, target abandoned");

                if (!_visitedObjects.Contains(_currentTargetObject))
                {
                    _visitedObjects.Add(_currentTargetObject);
                    _currentTarget = null;
                    _currentTargetObject = null;

                    Debug.Log("[GhostAI] added obj to list");
                }
            }
            else
            {
                //if (_visitedObjects.Count > 0)
                //{
                //    Debug.Log("[GhostAI] clearing priority list");
                //    _visitedObjects.Clear();
                //}

                RoamRandomly();
                yield return new WaitForSeconds(2f);
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void FindBestTarget()
    {
        Debug.Log("[GhostAI] finding best target");
        
        if (CurrentPhase == GamePhase.Wandering)
        {
            _currentTargetObject = FindClosestUnvisitedWithTag("Player");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                _currentTargetTag = "Player";
                Debug.Log("[GhostAI] set dst to player");
                return;
            }
        }

        else if (CurrentPhase == GamePhase.Disturbing)
        {
            _currentTargetObject = FindClosestUnvisitedWithTag("Ritual");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                Debug.Log("[GhostAI] set dst to ritual");
                _currentTargetTag = "Ritual";
                return;
            }

            _currentTargetObject = FindClosestUnvisitedWithTag("Player");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                _currentTargetTag = "Player";
                Debug.Log("[GhostAI] set dst to player");
                return;
            }

            _currentTargetObject = FindClosestUnvisitedWithTag("Interactable");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                _currentTargetTag = "Interactable";
                Debug.Log("[GhostAI] set dst to interactable"); 
                return;
            }    
            
            _currentTarget = null;
            Debug.Log("[GhostAI] dst is null");
        }

        else
        {
            _currentTarget = null;
            _currentTargetTag = "";
            // not implemented yet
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

    private void RoamRandomly()
    {
        Debug.Log("[GhostAI] try roam randomly");
        if (!_agent.hasPath || _agent.remainingDistance < 1f)
        {
            Debug.Log("[GhostAI] roam randomly finding random dir");
            Vector3 randomDirection = Random.insideUnitSphere * roamRadius + transform.position;
            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamRadius, 1))
            {
                Debug.Log("[GhostAI] set random dst");
                _agent.destination = hit.position;
            }
        }
    }

    private IEnumerator AI_TargetHandling()
    {
        if (_currentTargetObject != null && _currentTargetTag != "")
        {
            switch (_currentTargetTag)
            {
                case "Player":
                    //float distanceBetweenPlayer;
                    do
                    {
                        yield return new WaitForSeconds(0.5f);
                        distanceBetweenPlayer = Vector3.Distance(transform.position, _currentTargetObject.transform.position);
                        _currentTarget = _currentTargetObject.transform;
                    }
                    while (distanceBetweenPlayer <= detectionRadius);
                    break;

                case "Interactable":
                    Debug.Log("[GhostAI] handling interactable");
                    //float distanceBetweenInteractable;
                    do
                    {
                        yield return new WaitForSeconds(1f);
                        if (_currentTargetObject == null)
                        {
                            yield return null;
                            break;
                        }
                        distanceBetweenInteractable = Vector3.Distance(transform.position, _currentTargetObject.transform.position);
                        _currentTarget = _currentTargetObject.transform;
                    }
                    while (distanceBetweenInteractable > interactionRadius);

                    Debug.Log("[GhostAI] near interactable");

                    if (_currentTargetObject == null)
                    {
                        yield return null;
                        break;
                    }

                    if (_currentTargetObject.TryGetComponent(out Lamp lamp))
                    {
                        Debug.Log("[GhostAI] found lamp component");
                        if (!lamp.Shining)
                        {
                            Debug.Log("[GhostAI] lamp is off, abandoning");
                            AbandonTarget();
                            yield return null;
                        }

                        Debug.Log("[GhostAI] try disable lamp");
                        lamp.DisableLampServerRpc();
                    }

                    else if (_currentTargetObject.TryGetComponent(out FenceGate gate))
                    {
                        Debug.Log("[GhostAI] found fence gate component");
                        gate.ToggleGateServerRpc();

                        yield return new WaitForSeconds(interactionWaitTime);
                    }

                    break;
            }
        }
        yield return new WaitForSeconds(2);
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
                Debug.Log($"[GhostAI] moved {distMoved} from last posiiton");
                if (distMoved < minimumStuckDistance)
                {
                    Debug.LogWarning($"[GhostAI] stuck. abandoning: {_currentTargetObject}");
                    AbandonTarget();
                    _agent.ResetPath();
                }
            //}
        }
    }

    private void AbandonTarget()
    {
        if (_currentTargetObject != null)
            _visitedObjects.Add(_currentTargetObject);

        _currentTarget = null;
        _currentTargetObject = null;
    }

    private IEnumerator TeleportLogicLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            if (_currentTarget == null && Random.value < teleportChance)
            {
                AITeleportTrigger();
            }
        }
    }

    private void AITeleportTrigger()
    {

    }
}