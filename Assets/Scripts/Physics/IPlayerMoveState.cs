using UnityEngine;

public interface IPlayerMoveState
{
    void FixedUpdate();

    void OnHorizontal(float value);

    void OnVertical(float value);

    void OnJump();

    void OnJumpHold();

    void OnJumpUp();

    void OnUpDown();

    void OnUpUp();

    void OnAttackDown();

    void OnCollision(Collision2D collision);

    void OnTrigger(Collider2D collider);

    void EnterState();

    void ExitState();
}