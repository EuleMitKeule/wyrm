using UnityEngine;

public class PlayerDoubleJumpState : IPlayerMoveState
{
    MoveComponent _moveComponent;
    Rigidbody2D _rigidbody;

    public PlayerDoubleJumpState(MoveComponent moveComponent, Rigidbody2D rigidbody)
    {
        _moveComponent = moveComponent;
        _rigidbody = rigidbody;
    }

    public void EnterState()
    {
        _moveComponent.OnJump();
        _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, 0f);
        _rigidbody.AddForce(Vector2.up * _moveComponent.DoubleJumpForce, ForceMode2D.Impulse);
    }

    public void ExitState()
    {
  
    }

    public void FixedUpdate()
    {
        if (_rigidbody.velocity.y < 0f) _moveComponent.SetState(_moveComponent.PLAYER_FALLING_FINAL);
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

    public void OnJumpHold()
    {
        _rigidbody.AddForce(Vector2.up * _moveComponent.JumpDrag, ForceMode2D.Force);
    }

    public void OnJumpUp()
    {

    }

    public void OnUpDown()
    {

    }

    public void OnUpUp()
    {

    }

    public void OnHorizontal(float value)
    {
        _rigidbody.velocity = new Vector2(value * _moveComponent.MoveVelocity, _rigidbody.velocity.y);
    }

    public void OnVertical(float value)
    {

    }

    public void OnAttackDown()
    {

    }
}
