using System;
using UnityEngine;

public class DynamiteComponent : MonoBehaviour
{
    [SerializeField] float _throwForce = default;
    [SerializeField] float _angularVelocity = default;

    public PlayerComponent PlayerComponent { get; set; }
    public Action<Vector3> ExplodeAction { get; set; }

    Rigidbody2D _rigidbody;
    Animator _animator;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    public void OnThrow()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)transform.position).normalized;

        _rigidbody.AddForce(direction * _throwForce, ForceMode2D.Impulse);
        _rigidbody.angularVelocity = _angularVelocity * -PlayerComponent.LookDirection;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Service.SoundManager.PlayExplode();
        _rigidbody.simulated = false;
        _animator.SetTrigger("explode");
        ExplodeAction?.Invoke(collision.GetContact(0).point);
        Destroy(gameObject, 0.5f);
    }
}
