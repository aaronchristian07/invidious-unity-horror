using Unity.Entities;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class KuntiController : Controller, IGhostController, IFlier
{
    private KuntiAnimator _kuntiAnimator;
    private RendererManager _rendererManager;

    private LocalTransform localTransform;
    private Flier _flier;
    private GhostSkillCooldownComponent _cd;


    [SerializeField] private float flyVerticalSpeed = 5f;
    [SerializeField] public float FlyHeight = 1f;

    [SerializeField] private float _inputY, _targetHeight, _firstTargetHeight;
    private bool _startedFlying, _isInWater;
    private int _waterVolumeCount;

    NetworkVariable<bool> _isVisible = new NetworkVariable<bool>(false);


    protected override void Awake()
    {
        base.Awake();
        _kuntiAnimator = GetComponent<KuntiAnimator>();
        _rendererManager = GetComponent<RendererManager>();

        _startedFlying = _isInWater = false;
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
        else Debug.LogWarning("charCon kunti null. cant disable");

        input = GetComponent<PlayerInput>();

        if (IsOwner || IsServer)
        {
            PlayerEntity = entityManager.CreateEntity(
                typeof(LocalTransform),
                typeof(UniversalMisc),
                typeof(Flier),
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
            entityManager.SetComponentData(PlayerEntity, new Flier
            {
                IsFlying = false,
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
        if (IsServer || IsOwner)
        {
            base.Update();

            localTransform.Position = new float3(
                transform.position.x,
                transform.position.y,
                transform.position.z
            );
            localTransform.Rotation = transform.rotation;
            localTransform.Scale = 1f;
            entityManager.SetComponentData(PlayerEntity, localTransform);

            CheckForWater();
        }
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
        entityManager.SetComponentData(PlayerEntity, _flier);
        entityManager.SetComponentData(PlayerEntity, _cd);
    }

    protected override void ReadData()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        _misc = entityManager.GetComponentData<UniversalMisc>(PlayerEntity);
        _flier = entityManager.GetComponentData<Flier>(PlayerEntity);
        _cd = entityManager.GetComponentData<GhostSkillCooldownComponent>(PlayerEntity);
    }

    protected override void UpdateAnimation()
    {
        _kuntiAnimator.UpdateAnimations(
            new KuntiAnimator.KuntiAnimationStatesDto
            {
                inputDirection = inputDirection,
                speed = currentSpeed,
                isFlying = _flier.IsFlying,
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

        if (_flier.IsFlying)
        {
            gravityEnabled = false;

            _targetHeight += (_inputY * flyVerticalSpeed * dt);

            float newY = Mathf.MoveTowards(transform.position.y, _targetHeight, dt * 10f);

            if (_startedFlying && newY == _firstTargetHeight)
                _startedFlying = false;

            y_velocity = (newY - transform.position.y) / dt;
        }
        else
        {
            gravityEnabled = true;
        }

        if (gravityEnabled) ApplyGravity();

        currentSpeed = Mathf.MoveTowards(currentSpeed, BaseSpeed, Acceleration * dt);
        moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
        velocity = moveDirection * currentSpeed;
        velocity.y = y_velocity;

        charController.Move(velocity * dt);
    }

    public void ToggleFly(InputAction.CallbackContext ctx)
    {
        if (!IsOwner)
        {
            _inputY = 0;
            return;
        }

        if (ctx.performed)
        {
            Debug.Log("fly listened started");
            if (!_flier.IsFlying)
            {
                _startedFlying = true;
                _targetHeight = transform.position.y + FlyHeight;
                _firstTargetHeight = _targetHeight;
                SetFlying(true);
            }
            else
            {
                SetFlying(false);
                _inputY = 0;
            }
        }
    }

    public void FlyVertical(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || !_flier.IsFlying || _startedFlying)
        {
            _inputY = 0;
            return;
        }

        if (ctx.performed)
        {
            _inputY = ctx.ReadValue<float>();
        }
        else
        {
            _inputY = 0;
        }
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

    public void SetFlying(bool flying)
    {
        _flier.IsFlying = flying;
        UpdateData();
    }

    public bool GetFlying() => _flier.IsFlying;

    public void SetStartedFlying (bool value) => _startedFlying = value;

    public void SetTargetHeight(float value) => _targetHeight = value;

    public void SetFirstTargetHeight (float value) => _firstTargetHeight = value;

    public void SetInputY(float value) => _inputY = value;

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
}
