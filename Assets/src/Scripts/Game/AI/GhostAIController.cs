using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
using System.Collections;
using System.Collections.Generic;
using static PhaseManager;

public class GhostAIController : NetworkBehaviour
{
    public float detectionRadius = 15f;
    public float roamRadius = 20f;
    public float teleportChance = 0.05f;
    public float interactionWaitTime = 3f;

    private NavMeshAgent _agent;
    private Transform _currentTarget;
    private GameObject _currentTargetObject;

    private HashSet<GameObject> _visitedObjects = new HashSet<GameObject>();

    private GamePhase CurrentPhase => PhaseManager.Instance.GetCurrentPhase();

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        if (IsServer)
        {
            StartCoroutine(AI_BrainLoop());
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
            FindBestTarget();

            if (_currentTarget != null)
            {
                _agent.destination = _currentTarget.position;
                Debug.Log($"[GhostAI] heading to: {_currentTargetObject.name}");

                yield return new WaitUntil(() => !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance);

                Debug.Log("[GhostAI] interacting for 3 seconds");
                yield return new WaitForSeconds(interactionWaitTime);

                _visitedObjects.Add(_currentTargetObject);
                _currentTarget = null;
                _currentTargetObject = null;
                Debug.Log("[GhostAI] added obj to list");
            }
            else
            {
                if (_visitedObjects.Count > 0)
                {
                    Debug.Log("[GhostAI] clearing priority list");
                    _visitedObjects.Clear();
                }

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
                return;
            }

            _currentTargetObject = FindClosestUnvisitedWithTag("Player");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                Debug.Log("[GhostAI] set dst to player");
                return;
            }

            _currentTargetObject = FindClosestUnvisitedWithTag("Interactable");
            if (_currentTargetObject != null)
            {
                _currentTarget = _currentTargetObject.transform;
                Debug.Log("[GhostAI] set dst to interactable"); 
                return;
            }    
            
            _currentTarget = null;
            Debug.Log("[GhostAI] dst is null");
        }

        else
        {
            _currentTarget = null;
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