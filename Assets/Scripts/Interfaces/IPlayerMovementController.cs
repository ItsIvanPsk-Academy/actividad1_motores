using UnityEngine;

public interface IPlayerMovementController
{
    Vector2 MoveInput { get; }
    Vector2 FacingDirection { get; }
    bool IsMoving { get; }
    bool CanMove { get; }
    void SetMovementEnabled(bool isEnabled);
}