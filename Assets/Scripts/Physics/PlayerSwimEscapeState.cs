using UnityEngine;

public class PlayerSwimEscapeState : IPlayerMoveState
{
    MoveComponent _moveComponent;
    Rigidbody2D _rigidbody;

    public PlayerSwimEscapeState(MoveComponent moveComponent, Rigidbody2D rigidbody)
    {
        _moveComponent = moveComponent;
        _rigidbody = rigidbody;
    }

    public void FixedUpdate()
    {
        if (_moveComponent.IsGrounded()) _moveComponent.SetState(_moveComponent.PLAYER_GROUND);
        else if (_rigidbody.velocity.y < 0f) _moveComponent.SetState(_moveComponent.PLAYER_FALLING_FINAL);
    }

    public void OnCollision(Collision2D collision)
    {

    }

    public void OnTrigger(Collider2D collider)
    {
        Transform parent = collider.transform;

        do
        {
            VineComponent vineComponent = parent.GetComponent<VineComponent>();
            if (vineComponent != null && _moveComponent.LastVine != vineComponent)
            {
                _moveComponent.LastVine = vineComponent;
                _moveComponent.LastVineCollider = collider;
                _moveComponent.SetState(_moveComponent.PLAYER_SWING);
                break;
            }

            parent = parent.parent;

        } while (parent != null);
    }

    public void OnJump()
    {

    }

    public void OnJumpUp()
    {

    }

    public void OnJumpHold()
    {
        _rigidbody.AddForce(Vector2.up * _moveComponent.JumpSwimForce, ForceMode2D.Impulse);
        _moveComponent.SetState(_moveComponent.PLAYER_FALLING_FINAL);
    }

    public void OnUpDown()
    {

    }

    public void OnUpUp()
    {

    }

    public void OnHorizontal(float value)
    {
        _rigidbody.velocity = new Vector2(value * _moveComponent.SwimVelocity, _rigidbody.velocity.y);
    }

    public void OnVertical(float value)
    {

    }

    public void OnAttackDown()
    {

    }

    public void EnterState()
    {

    }

    public void ExitState()
    {
        //_rigidbody.gravityScale = _moveComponent.Gravity;
    }
}