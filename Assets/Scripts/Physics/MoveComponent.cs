using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveComponent : MonoBehaviour
{
    [SerializeField] ContactFilter2D _groundFilter = default;
    [field: SerializeField] public bool CanDoubleJump { get; set; }
    [field: SerializeField] public float MoveVelocity { get; private set; }
    [field: SerializeField] public float SwimVelocity { get; private set; }
    [field: SerializeField] public float Gravity { get; private set; }
    [field: SerializeField] public float SwimGravity { get; private set; }
    [field: SerializeField] public float JumpForce { get; private set; }
    [field: SerializeField] public float JumpSwimForce { get; private set; }
    [field: SerializeField] public float DoubleJumpForce { get; private set; }
    [field: SerializeField] public float JumpDrag { get; private set; }
    [field: SerializeField] public float SwimDrag { get; private set; }
    [field: SerializeField] public Vector2 MaxVelocity { get; private set; }
    [field: SerializeField] public Vector2 MaxSwimVelocity { get; private set; }

    [field: SerializeField] public float ClimbVelocity { get; private set; }
    [field: SerializeField] public float ClimbAcceleration { get; private set; }
    [field: SerializeField] public float SwingVelocity { get; private set; }
    [field: SerializeField] public float InitialSwingVelocity { get; private set; }
    [field: SerializeField] public float SwingJumpForce { get; private set; }
    [field: SerializeField] public float MinVineAng { get; private set; }
    [field: SerializeField] public float MaxVineAng { get; private set; }

    public float LookDirection { get { return Mathf.Sign(transform.localScale.x); } }

    Rigidbody2D _rigidbody;
    BoxCollider2D _groundCollider;
    Animator _animator;

    public VineComponent LastVine;
    public Collider2D LastVineCollider;

    IPlayerMoveState _moveState;

    public IPlayerMoveState PLAYER_GROUND;
    public IPlayerMoveState PLAYER_JUMP;
    public IPlayerMoveState PLAYER_DOUBLE_JUMP;
    public IPlayerMoveState PLAYER_FALLING;
    public IPlayerMoveState PLAYER_FALLING_FINAL;
    public IPlayerMoveState PLAYER_SWIM;
    public IPlayerMoveState PLAYER_SWIM_ESCAPE;
    public IPlayerMoveState PLAYER_SWING;

    public event Action Jump;
    public event Action Move;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundCollider = GetComponent<BoxCollider2D>();
        _animator = GetComponent<Animator>();

        PLAYER_GROUND = new PlayerGroundState(this, _rigidbody);
        PLAYER_JUMP = new PlayerJumpState(this, _rigidbody);
        PLAYER_DOUBLE_JUMP = new PlayerDoubleJumpState(this, _rigidbody);
        PLAYER_FALLING = new PlayerFallingState(this, _rigidbody);
        PLAYER_FALLING_FINAL = new PlayerFallingFinalState(this, _rigidbody);
        PLAYER_SWIM = new PlayerSwimState(this, _rigidbody);
        PLAYER_SWIM_ESCAPE = new PlayerSwimEscapeState(this, _rigidbody);
        PLAYER_SWING = new PlayerSwingState(this, _rigidbody);

        _rigidbody.gravityScale = Gravity;

        Service.SoundManager.SetPlayerMove(this);

        SetState(PLAYER_GROUND);
    }

    void FixedUpdate()
    {
        _moveState.FixedUpdate();

        if (_moveState == PLAYER_SWIM)
        {
            if (_rigidbody.velocity.y < MaxSwimVelocity.x)
            {
                _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, MaxSwimVelocity.x);
            }
            if (_rigidbody.velocity.y > MaxSwimVelocity.y)
            {
                _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, MaxSwimVelocity.y);
            }
        }
        else
        {
            if (_rigidbody.velocity.y < MaxVelocity.x)
            {
                _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, MaxVelocity.x);
            }
            if (_rigidbody.velocity.y > MaxVelocity.y)
            {
                _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, MaxVelocity.y);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        WaterComponent waterComponent = collider.gameObject.GetComponent<WaterComponent>();

        if (waterComponent != null)
        {
            SetState(PLAYER_SWIM);
        }

        _moveState.OnTrigger(collider);
    }
    void OnTriggerExit2D(Collider2D collider)
    {
        WaterComponent waterComponent = collider.gameObject.GetComponent<WaterComponent>();

        if (waterComponent != null)
        {
            SetState(PLAYER_SWIM_ESCAPE);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        _moveState.OnCollision(collision);
    }

    public void OnHorizontal(float value)
    {
        if (value != 0f)
        {
            Move?.Invoke();
            if (Mathf.Sign(value) != Mathf.Sign(transform.localScale.x))
            {
                transform.localScale = new Vector3(-1f * transform.localScale.x, 
                    transform.localScale.y, transform.localScale.z);
            }
        }

        _animator.SetBool("walking", value != 0f);
        _moveState.OnHorizontal(value);
    }

    public void OnVertical(float value)
    {
        _moveState.OnVertical(value);
    }

    public void OnJumpDown()
    {
        _moveState.OnJump();
    }

    public void OnJump()
    {
        Jump?.Invoke();
    }

    public void OnJumpHold()
    {
        _moveState.OnJumpHold();
    }

    public void OnJumpUp()
    {
        _moveState.OnJumpUp();
    }

    public void OnStopLeft()
    {

    }

    public void OnStopRight()
    {

    }

    public void OnAttackDown()
    {
        _moveState.OnAttackDown();
    }

    public void SetState(IPlayerMoveState state)
    {
        if (state == null) return;

        if (_moveState != null) _moveState.ExitState();

        _moveState = state;

        _moveState.EnterState();
    }

    public bool IsGrounded()
    {
        RaycastHit2D[] results = new RaycastHit2D[1];

        int numHits = _groundCollider.Cast(Vector2.down, _groundFilter, results, 0.1f);

        if (numHits > 0) return true;

        return false;
    }
}
