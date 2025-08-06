using UnityEngine;

public class PlayerSwimState : IPlayerMoveState
{
    MoveComponent _moveComponent;
    Rigidbody2D _rigidbody;

    public PlayerSwimState(MoveComponent moveComponent, Rigidbody2D rigidbody)
    {
        _moveComponent = moveComponent;
        _rigidbody = rigidbody;
    }

    public void FixedUpdate()
    {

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
        //Swim upwards
    }

    public void OnJumpHold()
    {
        _rigidbody.AddForce(Vector2.up * _moveComponent.SwimDrag, ForceMode2D.Force);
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
        _rigidbody.gravityScale = _moveComponent.SwimGravity;
    }

    public void ExitState()
    {
        _rigidbody.gravityScale = _moveComponent.Gravity;
    }
}