using UnityEngine;

public class PlayerSwingState : IPlayerMoveState
{
    MoveComponent _moveComponent;
    Rigidbody2D _rigidbody;

    float _vineSpeed;
    float _climbSpeed;
    float _vineDist;
    float _vineAng;

    VineComponent _vineComponent;

    public PlayerSwingState(MoveComponent moveComponent, Rigidbody2D rigidbody)
    {
        _moveComponent = moveComponent;
        _rigidbody = rigidbody;
    }

    public void EnterState()
    {
        //_rigidbody.velocity = Vector2.zero;
        _rigidbody.gravityScale = 0f;
        _vineComponent = _moveComponent.LastVine;
        _vineDist = _vineComponent.transform.position.y - _moveComponent.LastVineCollider.bounds.center.y;
        _vineSpeed = Mathf.Sign(_rigidbody.velocity.x) * _moveComponent.InitialSwingVelocity;
        _vineAng = _vineComponent.Angle;

        _moveComponent.LastVine.Boarded = true;
    }

    public void ExitState()
    {
        _rigidbody.gravityScale = _moveComponent.Gravity;
        _rigidbody.rotation = 0f;
        _moveComponent.LastVine.Boarded = false;
        _vineComponent = null; 
        _vineSpeed = 0f;
        _climbSpeed = 0f;
        _vineDist = 0f;
        _vineAng = 0f;
    }

    public void FixedUpdate()
    {
        if (_moveComponent.LastVine == null) return;

        _vineSpeed -= _vineAng * _moveComponent.LastVine.VineFrictionAngleModifier;
        _vineSpeed *= _moveComponent.LastVine.VineFriction;

        _vineDist = Mathf.Clamp(_vineDist, _moveComponent.LastVine.MinDist, _moveComponent.LastVine.VineHeight);

        _vineAng = Mathf.Clamp(_vineAng + _vineSpeed * Time.fixedDeltaTime, _moveComponent.MinVineAng, _moveComponent.MaxVineAng);
        

        float trang = (180f - _vineAng) * Mathf.Deg2Rad;

        _rigidbody.position = new Vector3(_moveComponent.LastVine.transform.position.x + Mathf.Sin(trang) * _vineDist,
                                            _moveComponent.LastVine.transform.position.y + Mathf.Cos(trang) * _vineDist, 0f);

        _rigidbody.rotation = _vineAng;
        //_moveComponent.transform.localEulerAngles = new Vector3(0f, 0f, _vineAng);

        _moveComponent.LastVine.Taut = _vineDist;

        _moveComponent.LastVine.Angle = _vineAng;

        //Debug.Log($"climbSpeed: { _climbSpeed }\nrunSpeed: { _runSpeed }\nvineAng: { _vineAng }\nvineDist: { _vineDist }\nvineSpeed: { _vineSpeed }");
    }

    public void OnCollision(Collision2D collision)
    {

    }

    public void OnTrigger(Collider2D collider)
    {
        //Transform parent = collider.transform;

        //do
        //{
        //    VineComponent vineComponent = parent.GetComponent<VineComponent>();
        //    if (vineComponent != null)
        //    {
        //        if (_vineComponent != null) return;

        //        _vineComponent = vineComponent;
        //    }

        //    parent = parent.parent;
        //} while (parent != null);
    }

    public void OnJump()
    {
        _rigidbody.velocity = Vector2.zero;
        _rigidbody.AddForce(new Vector2(_moveComponent.SwingJumpForce, 0f));
        _moveComponent.SetState(_moveComponent.PLAYER_JUMP);
    }

    public void OnJumpHold()
    {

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
        _vineSpeed += value * _moveComponent.SwingVelocity * Time.fixedDeltaTime;
    }

    public void OnVertical(float value)
    {
        if (value == 0f)
        {
            _climbSpeed = 0f;
            return;
        }

        _climbSpeed = Mathf.Clamp(_climbSpeed + Mathf.Sign(value) * _moveComponent.ClimbAcceleration,
            -_moveComponent.ClimbVelocity, _moveComponent.ClimbVelocity);

        _vineDist = Mathf.Clamp(_vineDist - _climbSpeed * Time.fixedDeltaTime * (_climbSpeed > 0f ? 1f : 2f),
            _moveComponent.LastVine.MinDist, _moveComponent.LastVine.VineHeight);
    }

    public void OnAttackDown()
    {
        _moveComponent.SetState(_moveComponent.PLAYER_FALLING);
    }
}