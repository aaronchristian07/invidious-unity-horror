using UnityEngine.InputSystem;

public interface IMover
{
    void Move(InputAction.CallbackContext ctx);
    void MoveCharacter(float dt);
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
    //void SetClimbing(bool climbing);
    // no SetClimbing since it's handled by ClimbDetectionSystem.cs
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

public interface IGhost
{
    void Scream();  // sound skill // E
    void Appear();  // visible skill  // R
    void Teleport();  // T

}
