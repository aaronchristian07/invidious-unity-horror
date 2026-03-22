using UnityEngine;
using UnityEngine.InputSystem;

public interface IMovable
{
    void Move(InputAction.CallbackContext ctx);
    void MoveCharacter();
    void SetMoving(bool moving);
}

public interface IExtraMovable
{
    void Sprint(InputAction.CallbackContext ctx);
    void SetSprinting(bool sprinting);
    //void OnSprint();
    void Jump(InputAction.CallbackContext ctx);
    void Crouch(InputAction.CallbackContext ctx);
}


public interface ISwimmable
{
    void Swim(InputAction.CallbackContext ctx);
    //void OnSwim();
    void SetSwimming(bool swimming);
}

public interface IHoldable
{
    void SetHoldingItem(bool holding);
}

public interface IFlyable
{ // For flying characters
    void Fly();
}