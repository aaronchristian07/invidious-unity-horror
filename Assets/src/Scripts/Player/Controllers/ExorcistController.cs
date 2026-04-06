using System.Runtime.InteropServices;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExorcistController : Controller, IExtraMover, IClimber, IHolder, ISwimmer
{
    [SerializeField] private float JumpPower, SprintMultiplier, CrouchMultiplier;
    private float SlownessMultiplier = 1f;
    private NetworkVariable<int> health = new NetworkVariable<int>();
    private const int _maxHealth = 3;

    private ExorcistInteraction _interaction;
    private ExorcistInventory _inventory;
    private ExorcistAudio _exoAudio;
    
    private Exorcist _exorcist;
    private Healer _healer;
    private Holder _holder;
    private Climber _climber;
    private Swimmer _swimmer;
    private LocalTransform localTransform;

    [SerializeField] private bool _isBeingHeld;
    public bool GetIsHoldingItem() => _holder.IsHoldingItem;
    public int GetHealth => health.Value;
    public int GetMaxHealth => _maxHealth;

    public void SetSlownessMultiplier(float value) => SlownessMultiplier = value;

    protected override void Awake()
    {
        base.Awake();
        exorcistAnimator = GetComponent<ExorcistAnimator>();
        _interaction = GetComponentInChildren<ExorcistInteraction>();
        if (_interaction == null) Debug.LogWarning("[exorcistcontroller] interaction null");
        _inventory = GetComponent<ExorcistInventory>();
        _exoAudio = GetComponent<ExorcistAudio>();
    }

    public override void OnNetworkSpawn()
    {
        health.OnValueChanged += (oldHealth, newHealth) => HandleHealthChanged(oldHealth, newHealth);

        if (IsServer)
        {
            health.Value = _maxHealth;
        }

        Vector3 spawnPos = new Vector3(26f, 10f, 38f);
        transform.position = spawnPos;

        if (charController != null) charController.enabled = false;

        input = GetComponent<PlayerInput>();

        if (IsOwner || IsServer)
        {
            PlayerEntity = entityManager.CreateEntity(
                typeof(LocalTransform),
                typeof(UniversalMisc),
                typeof(Exorcist),
                typeof(Healer),
                typeof(Holder),
                typeof(Climber),
                typeof(Swimmer),
                typeof(ShowControls)
            );
            entityManager.SetComponentData(PlayerEntity, new LocalTransform
                {
                    Position = new float3(spawnPos.x, spawnPos.y, spawnPos.z),
                    Rotation = quaternion.identity,
                    Scale = 1f
                }
            );
            entityManager.SetComponentData(PlayerEntity, new UniversalMisc
            {
                IsMoving = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Exorcist
            {
                IsCrouching = false,
                IsSprinting = false,
                IsBeingHeld = false,
                
                ExorcistController = this,
            });
            entityManager.SetComponentData(PlayerEntity, new Healer
            {
                IsHealing = false,
                HealTimer = 0f,
                HasMedkit = false,

                OriginExorcist = this,
                ExorcistToHeal = null,
            });

            entityManager.SetComponentData(PlayerEntity, new Holder
            {
                IsHoldingItem = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Climber
            {
                IsClimbing = false,
            });
            entityManager.SetComponentData(PlayerEntity, new Swimmer
            {
                SwimmingSpeedMultiplier = 0.8f,
                Breath = 50f,
                MaxBreath = 50f,
                IsSwimming = false,
                BreathlessTime = 0f,
                WaterVolumeCount = 0,
            });
            entityManager.SetComponentData(PlayerEntity, new ShowControls
            {
                RequestShowControls = false,
            });

            ReadData();
        }

        if (charController != null) charController.enabled = true;
        firstPersonCamera.gameObject.SetActive(false);
        
        if (IsOwner)
        {
            if (input != null) input.enabled = true;

            thirdPersonCamera.gameObject.SetActive(true);
            lookSenstivity = 0.1f;
            lookLimit = 89f;
            firstPersonCameraRotation = playerTargetRotation = Vector2.zero;
            gravityEnabled = false;
            PlayerUIManager.Instance.ActivateExorcistHUD();
        }

        else
        {
            if (input != null) input.enabled = false;

            thirdPersonCamera.gameObject.SetActive(false);
        }
    }

    public override void OnNetworkDespawn()
    {
        health.OnValueChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(int oldHealth, int newHealth)
    {
        if (newHealth < oldHealth)
        {
            if (newHealth > 0)
            {
                _exoAudio.PlayHurt();
            }
        }
        else if (newHealth > oldHealth)
        {
            _exoAudio.PlayHeal();
        }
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
    }

    protected override void HandleSounds()
    {
        _exoAudio.HandleSounds(
            new ExorcistAudio.ExorcistSoundStatesDto
            {
                inputDirection = inputDirection,
                isGrounded = charController.isGrounded,
                isSprinting = _exorcist.IsSprinting,
                isCrouching = _exorcist.IsCrouching,
                isSwimming = _swimmer.IsSwimming,
            }
        );
    }

    protected override void UpdateData()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        entityManager.SetComponentData(PlayerEntity, _misc);
        entityManager.SetComponentData(PlayerEntity, _exorcist);
        entityManager.SetComponentData(PlayerEntity, _healer);
        entityManager.SetComponentData(PlayerEntity, _holder);
        entityManager.SetComponentData(PlayerEntity, _climber);
        entityManager.SetComponentData(PlayerEntity, _swimmer);
        //localTransform.Position = transform.position;
        //entityManager.SetComponentData(PlayerEntity, localTransform);
    }

    protected override void ReadData()
    {
        if (PlayerEntity == Entity.Null || !entityManager.Exists(PlayerEntity)) return;

        _misc = entityManager.GetComponentData<UniversalMisc>(PlayerEntity);
        _exorcist = entityManager.GetComponentData<Exorcist>(PlayerEntity);
        _climber = entityManager.GetComponentData<Climber>(PlayerEntity);
        _swimmer = entityManager.GetComponentData<Swimmer>(PlayerEntity);

        _isBeingHeld = _exorcist.IsBeingHeld;
    }

    protected override void UpdateAnimation()
    {
        exorcistAnimator.UpdateAnimations(
            new ExorcistAnimator.ExorcistAnimationStatesDto
            {
                inputDirection = inputDirection,
                velocity = velocity,
                health = health.Value,
                speed = currentSpeed,
                isCrouching = _exorcist.IsCrouching,
                isHoldingItem = _holder.IsHoldingItem,
                isClimbing = _climber.IsClimbing,
                isSwimming = _swimmer.IsSwimming,
                isBeingHeld = _exorcist.IsBeingHeld
            }
        );
    }

    public override void MoveCharacter()
    {
        if (!IsLevelLoaded || !input.enabled || !charController.enabled)
        {
            velocity = Vector3.zero;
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

        if (_swimmer.IsSwimming || _climber.IsClimbing || _exorcist.IsBeingHeld) gravityEnabled = false;
        else gravityEnabled = true;

        if (gravityEnabled) ApplyGravity();

        if (!_climber.IsClimbing)
        {
            // calculate speed
            float targetSpeed = BaseSpeed;
            if (health.Value <= 2) targetSpeed *= 0.6f;
            if (_exorcist.IsSprinting)
            {
                targetSpeed *= SprintMultiplier;
            }
            else if (_exorcist.IsCrouching)
            {
                targetSpeed *= CrouchMultiplier;
            }
            else if (_swimmer.IsSwimming)
            {
                targetSpeed *= _swimmer.SwimmingSpeedMultiplier;
            }
            targetSpeed *= SlownessMultiplier;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Acceleration * dt);

            // move
            moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
            velocity = moveDirection * currentSpeed;
        }
        else if (_climber.IsClimbing)
        {
            SetSprinting(false);
            if (inputDirection.y != 0)
            {
                velocity = Vector3.zero;
                if (inputDirection.y > 0)
                {
                    y_velocity = BaseSpeed / 2;
                }
                else
                {
                    y_velocity = -(BaseSpeed / 2);
                    if (charController.isGrounded)
                    {
                        moveDirection = fwdDirection * inputDirection.y + rightDirection * inputDirection.x;
                        velocity = moveDirection * BaseSpeed;
                    }
                }
            }
            else
            {
                moveDirection = rightDirection * inputDirection.x;
                velocity = moveDirection * BaseSpeed;
                y_velocity = 0;
            }
        }

        velocity.y = y_velocity;

        charController.Move(velocity * dt);
    }
    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _swimmer.IsSwimming || _exorcist.IsCrouching || _exorcist.IsBeingHeld) return;
        if (charController.isGrounded && ctx.started)
        {
            // v2 = u2 - 2gh
            y_velocity += Mathf.Sqrt(2 * Mathf.Abs(Physics.gravity.y) * JumpPower);
            moveDirection.y = y_velocity;
        }
    }

    public void Sprint(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _exorcist.IsBeingHeld) return;

        bool isSprinting = (
            (ctx.started || ctx.performed) &&
            charController.isGrounded &&
            inputDirection != Vector2.zero &&
            !_exorcist.IsCrouching &&
            !_holder.IsHoldingItem &&
            health.Value > 2
        );
        SetSprinting(isSprinting);
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _exorcist.IsBeingHeld) return;
        bool isCrouching = (
            (ctx.started || ctx.performed) &&
            !_exorcist.IsSprinting &&
            !_swimmer.IsSwimming
        );
        SetCrouching(isCrouching);
    }

    public void ToggleTorch(InputAction.CallbackContext ctx)
    {
        if (!IsOwner || _exorcist.IsBeingHeld) return;
        if (ctx.started)
        {
            if (_inventory.IsHoldingTorch)
            {
                Debug.Log("remove torch");
                _inventory.RemoveTorch();
                SetHoldingItem(false);
            }
            else if (!_inventory.GetSlotOccupied(0) && !_swimmer.IsSwimming && !_climber.IsClimbing)
            {
                Debug.Log("hold torch");
                _inventory.HoldTorch();
                SetHoldingItem(true);
            }
        }
    }

    public void SetSprinting(bool value)
    {
        _exorcist.IsSprinting = value;
        UpdateData();
    }

    public void SetCrouching(bool value)
    {
        _exorcist.IsCrouching = value;
        UpdateData();
    }

    public void SetSwimming(bool value)
    {
        if (value) _swimmer.WaterVolumeCount++;
        else _swimmer.WaterVolumeCount--;
        _swimmer.WaterVolumeCount = Mathf.Max(0, _swimmer.WaterVolumeCount);

        _swimmer.IsSwimming = _swimmer.WaterVolumeCount > 0;

        UpdateData();
    }

    public void SetHoldingItem(bool value)
    {
        _holder.IsHoldingItem = value;
        UpdateData();
    }


    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetBeingHeldServerRpc(bool value)
    {
        SetBeingHeldClientRpc(value);
    }

    [ClientRpc]
    private void SetBeingHeldClientRpc(bool value)
    {
        _exorcist.IsBeingHeld = value;
        UpdateData();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetHoldingItemServerRpc(bool value)
    {
        SetHoldingItemClientRpc(value);
    }

    [ClientRpc]
    private void SetHoldingItemClientRpc(bool value)
    {
        _holder.IsHoldingItem = value;
        UpdateData();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetEnabledCharacterControllerServerRpc(bool value)
    {
        SetEnabledCharacterControllerClientRpc(value);
    }

    [ClientRpc]
    private void SetEnabledCharacterControllerClientRpc(bool value)
    {
        charController.enabled = value;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetEnabledPlayerInputServerRpc(bool value)
    {
        SetEnabledPlayerInputClientRpc(value);
    }

    [ClientRpc]
    private void SetEnabledPlayerInputClientRpc(bool value)
    {
        if (IsOwner && input != null)
            input.enabled = value;
    }

    public void SetHasMedkit(bool value)
    {
        _healer.HasMedkit = value;
        UpdateData();
    }
    
    public void Swim(InputAction.CallbackContext ctx)
    {
        throw new System.NotImplementedException();
    }

    public void Climb(InputAction.CallbackContext ctx)
    {
        throw new System.NotImplementedException();
    }

    public void ApplyDamageFromFall(int amount)
    {
        ApplyDamageServerRpc(amount);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void ApplyDamageServerRpc(int amount)
    {
        int temp = health.Value;
        temp -= amount;
        health.Value = Mathf.Max(0, temp);
        UpdateData();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    //[ServerRpc]
    public void ApplyHealServerRpc()
    {
        if (!IsServer) return;

        int temp = health.Value;
        temp++;
        health.Value = Mathf.Min(3, temp);
        Debug.Log($"[Heal] Player healed for 1. New Health: {health.Value}");
        
        //ulong itemNetObjId = _inventory.GetHeldItem();
        //if (itemNetObjId == 0) return;

        //if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(itemNetObjId, out var netObj))
        //{
        //    if (netObj.TryGetComponent(out Medkit medkit))
        //    {

        //        _inventory.RemoveHeldItem();

        //        _holder.IsHoldingItem = false;
        //        UpdateData();

        //        netObj.Despawn(true);

        //        Debug.Log("[Heal] Medkit consumed and destroyed.");
        //    }
        //}
    }

    public void RequestDestroyMedktit() => _interaction.DestroyHeldMedkitServerRpc();
    

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void DecrementHealthServerRpc(int attackMultiplier)
    {
        if (!IsServer) return;
        Debug.Log($"[exorcistcontroller] receiving {attackMultiplier} dmg");
        health.Value = Mathf.Max(0, health.Value - attackMultiplier);
    }
}
