using Unity.Entities;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class WeweController : Controller, IGhostController, IHolder
{
    private WeweAnimator _weweAnimator;
    private RendererManager _rendererManager;

    private LocalTransform localTransform;
    private Holder _holder;
    private GhostSkillCooldownComponent _cd;

    private bool _isInWater;
    private int _waterVolumeCount;

    NetworkVariable<bool> _isVisible = new NetworkVariable<bool>(false);

    protected override void Awake()
    {
        base.Awake();
        _weweAnimator = GetComponent<WeweAnimator>();
        _rendererManager = GetComponent<RendererManager>();

        _isInWater = false;
        _waterVolumeCount = 0;

        DisableWallCollision();
    }

    public override void OnNetworkSpawn()
    {
        _isVisible.OnValueChanged += OnVisibilityChanged;

        //Vector3 spawnPos = new Vector3(26f, 10f, 38f);
        //transform.position = spawnPos;

        if (charController != null)
        {
            charController.enabled = false;
        }
        else Debug.LogWarning("charCon wewe null. cant disable");

        input = GetComponent<PlayerInput>();

        if (IsOwner || IsServer)
        {
            PlayerEntity = entityManager.CreateEntity(
                typeof(LocalTransform),
                typeof(UniversalMisc),
                typeof(Wewe),
                typeof(Holder),
                typeof(GhostSkillCooldownComponent),
                typeof(RendererManagerReference),
                typeof(ShowControls)
            );
            //entityManager.SetComponentData(PlayerEntity, new LocalTransform
            //{
            //    Position = new float3(spawnPos.x, spawnPos.y, spawnPos.z),
            //    Rotation = Quaternion.identity,
            //    Scale = 1f
            //});
            entityManager.SetComponentData(PlayerEntity, new UniversalMisc
            {
                //Health = 3,
                //MaxHealth = 3,
                IsMoving = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Wewe
            {
                TimeHeld = 0f,
                MaxHoldDuration = 10f,
                IsHoldingExorcist = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Holder
            {
                IsHoldingItem = false,
            });
            entityManager.SetComponentData(PlayerEntity, new GhostSkillCooldownComponent
            {
                ScreamMax = 15f,
                AppearMax = 20f,
                TeleportMax = 20f,
                AttackMax = 30f,
                SpecialMax = 35f,
                VisibilityDurationLeft = 0f,
                IsCurrentlyVisible = false,
            });
            entityManager.SetComponentData(PlayerEntity, new RendererManagerReference
            {
                RendererManager = _rendererManager,
            });
            entityManager.SetComponentData(PlayerEntity, new ShowControls
            {
                RequestShowControls = false
            });

            ReadData();
        }

        if (charController != null)
            charController.enabled = true;
        
        firstPersonCamera.gameObject.SetActive(false);

        if (IsOwner)
        {
            if (input != null) input.enabled = true;

            thirdPersonCamera.gameObject.SetActive(true);
            lookSenstivity = 0.1f;
            lookLimit = 89f;
            firstPersonCameraRotation = playerTargetRotation = Vector2.zero;
            gravityEnabled = false;
            PlayerUIManager.Instance.ActivateGhostHUD();
        }

        else
        {
            if (input != null) input.enabled = false;

            thirdPersonCamera.gameObject.SetActive(false);
        }
    }

    public override void OnNetworkDespawn()
    {
        _isVisible.OnValueChanged -= OnVisibilityChanged;
    }
    private void OnVisibilityChanged(bool previousValue, bool newValue)
    {
        _rendererManager.SetVisibility(newValue);
    }
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetIsVisibleServerRpc(bool value) => _isVisible.Value = value;

    private void Start()
    {
        if (IsServer || IsOwner)
            _rendererManager.SetVisibility(_isVisible.Value);
    }

    protected override void Update()
    {
        base.Update();

        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity))
        {
            return;
        }
        
        localTransform.Position = new float3(
            transform.position.x,
            transform.position.y,
            transform.position.z
        );
        localTransform.Rotation = transform.rotation;
        localTransform.Scale = 1f;
        entityManager.SetComponentData(PlayerEntity, localTransform);

        CheckForWater();
        PollKidnapRelease();
    }
    
    private void DisableWallCollision()
    {
        int ghostLayer = LayerMask.NameToLayer("Ghost");
        int wallLayer = LayerMask.NameToLayer("Wall");
        Physics.IgnoreLayerCollision(ghostLayer, wallLayer, true);
    }

    protected override void HandleSounds()
    {
        return;
    }

    protected override void UpdateData()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        entityManager.SetComponentData(PlayerEntity, _misc);
        entityManager.SetComponentData(PlayerEntity, _holder);
        entityManager.SetComponentData(PlayerEntity, _cd);
    }

    protected override void ReadData()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        _misc = entityManager.GetComponentData<UniversalMisc>(PlayerEntity);
        _holder = entityManager.GetComponentData<Holder>(PlayerEntity);
        _cd = entityManager.GetComponentData<GhostSkillCooldownComponent>(PlayerEntity);
    }

    protected override void UpdateAnimation()
    {
        _weweAnimator.UpdateAnimations(
            new WeweAnimator.WeweAnimationStatesDto
            {
                inputDirection = inputDirection,
                speed = currentSpeed,
                isHolding = _holder.IsHoldingItem,
            }
        );
    }

    public override void MoveCharacter()
    {
        if (!IsLevelLoaded)
        {
            velocity = Vector3.zero;
            Debug.LogWarning("Cant move, level not loaded");
            return;
        }
        
        // obtain move direction
        Vector3 fwdDirection, rightDirection;

        if (isThirdPerson)
        {
            fwdDirection = thirdPersonCamera.transform.forward;
            rightDirection = thirdPersonCamera.transform.right;
        }
        else
        {
            fwdDirection = firstPersonCamera.transform.forward;
            rightDirection = firstPersonCamera.transform.right;
        }

        fwdDirection.y = rightDirection.y = 0;
        fwdDirection.Normalize();
        rightDirection.Normalize();

        RotateCharacter(fwdDirection);

        gravityEnabled = true;

        if (gravityEnabled) ApplyGravity();

        currentSpeed = Mathf.MoveTowards(currentSpeed, BaseSpeed, Acceleration * dt);
        moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
        velocity = moveDirection * currentSpeed;
        velocity.y = y_velocity;

        charController.Move(velocity * dt);
    }

    
    private void CheckForWater()
    {
        if (_isInWater)
        {
            TeleportToSafety();
        }
    }

    public void TeleportToSafety()
    {
        float searchRadius = 20f;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, searchRadius, NavMesh.AllAreas))
        {
            transform.position = hit.position + Vector3.up * 1.5f;
            Debug.Log("ghost tp to land");
        }
    }

    public void SetHoldingItem(bool holding)
    {
        _holder.IsHoldingItem = holding;
        UpdateData();
    }

    public bool GetHolding() => _holder.IsHoldingItem;

    public void UpdateAllTimers(GhostSkills.GhostCooldownDto dto)
    {
        _cd.ScreamTimer = dto.ScreamTimer;
        _cd.AppearTimer = dto.AppearTimer;
        _cd.TeleportTimer = dto.TeleportTimer;
        _cd.AttackTimer = dto.AttackTimer;
        _cd.SpecialTimer = dto.SpecialTimer;
        _cd.VisibilityDurationLeft = dto.VisibilityDurationLeft;

        UpdateData();
    }

    public void SetInWater(bool inWater)
    {
        if (inWater) _waterVolumeCount++;
        else _waterVolumeCount--;
        _waterVolumeCount = Mathf.Max(0, _waterVolumeCount);

        _isInWater = _waterVolumeCount > 0;
    }

    private void PollKidnapRelease()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        Wewe wewe = entityManager.GetComponentData<Wewe>(PlayerEntity);
        if (!wewe.PendingRelease) return;

        ExorcistController exorcist = wewe.HeldExorcist.Value;
        if (exorcist != null)
        {
            exorcist.SetBeingHeldServerRpc(false);
            exorcist.SetEnabledCharacterControllerServerRpc(true);
            exorcist.SetEnabledPlayerInputServerRpc(true);

            ulong exorcistNetObjId = exorcist
                .GetComponent<NetworkObject>().NetworkObjectId;
            DetachExorcistServerRpc(exorcistNetObjId);
        }

        SetHoldingItem(false);

        wewe.PendingRelease = false;
        wewe.HeldExorcist = default;
        wewe.WeweController = default;
        entityManager.SetComponentData(PlayerEntity, wewe);
    }


    [ServerRpc]
    public void AttachExorcistServerRpc(ulong exorcistNetObjId)
    {
        Debug.Log("attaching");
        AttachExorcist(exorcistNetObjId);
    }
    
    private void AttachExorcist(ulong exorcistNetObjId)
    {
        Vector3 additional = new Vector3(0.5f, 1f, 0f);
        NetworkObject exorcistNetObj = NetworkManager.SpawnManager.SpawnedObjects[exorcistNetObjId];
        exorcistNetObj.transform.SetParent(transform);
        exorcistNetObj.transform.localPosition = Vector3.zero + additional;
    }

    [ServerRpc]
    public void DetachExorcistServerRpc(ulong exorcistNetObjId)
    {
        NetworkObject exorcistNetObj = NetworkManager.SpawnManager.SpawnedObjects[exorcistNetObjId];
        exorcistNetObj.TrySetParent((NetworkObject)null, true);
        DetachExorcistClientRpc(exorcistNetObjId);
    }

    [ClientRpc]
    private void DetachExorcistClientRpc(ulong exorcistNetObjId)
    {
        NetworkObject exorcistNetObj = NetworkManager.SpawnManager.SpawnedObjects[exorcistNetObjId];
        exorcistNetObj.transform.SetParent(null);
    }
}
