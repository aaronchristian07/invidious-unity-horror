using Unity.Entities;
using UnityEngine.InputSystem;
using static GhostSkills;

public interface IMover
{
    void Move(InputAction.CallbackContext ctx);
    void MoveCharacter();
    void SetMoving(bool moving);
}

public interface IExtraMover
{
    void Sprint(InputAction.CallbackContext ctx);
    void SetSprinting(bool sprinting);
    void Jump(InputAction.CallbackContext ctx);
    void Crouch(InputAction.CallbackContext ctx);
}

public interface IClimber
{
    void Climb(InputAction.CallbackContext ctx);
}

public interface ISwimmer
{
    void Swim(InputAction.CallbackContext ctx);
    void SetSwimming(bool swimming);
}

public interface IHolder
{
    void SetHoldingItem(bool holding);
}

public interface IFlier
{
    void ToggleFly(InputAction.CallbackContext ctx);
    void SetFlying(bool flying);
}

public interface ISoundDto { }

public interface IGhost
{
    void Scream();  // sound skill // E
    void Appear();  // visible skill  // R
    void Teleport();  // T
}

public interface IGhostController
{
    public Entity PlayerEntity { get; }
    public void UpdateAllTimers(GhostCooldownDto dto);
    public void SetInWater(bool inWater);
    public void TeleportToSafety();
}

public interface IGhostAudio
{
    public void PlayScream();
    public void PlayTeleport();
    public void PlayAttack();
}

public interface IInteractable { };

public interface IVisible
{
    public void SetIsVisible(bool value);
}
