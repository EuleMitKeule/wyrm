using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerComponent : MonoBehaviour
{
    [SerializeField] BoxCollider2D _drillCollider = default;
    [SerializeField] LayerMask _drillMask = default;
    [SerializeField] float _drillRange = default;
    [SerializeField] float _drillDeadZone = default;
    [SerializeField] float _health = default;
    [SerializeField] float _drillTime = default;
    [SerializeField] float _drillCooldown = default;
    [SerializeField] int _maxDynamite = default;
    [SerializeField] int _dynamiteRadius = default;
    [SerializeField] GameObject _dynamitePrefab = default;

    public float LookDirection { get { return _moveComponent.LookDirection; } }

    InputComponent _inputComponent;
    MoveComponent _moveComponent;
    CapsuleCollider2D _wallCollider;
    GameObject _drillObject;
    GameObject _drillBone;
    GameObject _drillPoint;
    Animator _animator;
    Animator _drillAnimator;
    Animator _drillHeadAnimator;

    public event Action Death;
    public event Action<float, float> Damage;
    public event Action Drill;

    float _nextDrillTime;
    int _curDynamite;

    float _nextDamageTime;

    void Awake()
    {
        _inputComponent = GetComponent<InputComponent>();
        _moveComponent = GetComponent<MoveComponent>();
        _wallCollider = GetComponent<CapsuleCollider2D>();
        _drillObject = GameObject.Find("drill");
        _drillBone = GameObject.Find("bone_drill");
        _drillPoint = GameObject.Find("point_drill");
        _animator = GetComponent<Animator>();
        _drillAnimator = _drillObject.GetComponent<Animator>();
        _drillHeadAnimator = _drillObject.GetComponentsInChildren<Animator>()[1];

        Death += OnDeath;

        Service.SoundManager.SetPlayer(this);
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 drillPos;

        if ((mousePos - (Vector2)_drillBone.transform.position).magnitude >= _drillDeadZone)
        {
            drillPos = mousePos;
        }
        else
        {
            Vector2 direction = (mousePos - (Vector2)_drillBone.transform.position).normalized;
            drillPos = (Vector2)_drillBone.transform.position + direction * _drillDeadZone;
        }

        float angle = Mathf.Atan2(drillPos.y - _drillPoint.transform.position.y,
            drillPos.x - _drillPoint.transform.position.x) * Mathf.Rad2Deg;

        _drillBone.transform.eulerAngles = new Vector3(0f, 0f, angle - 90f);
    }

    void FixedUpdate()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider == _wallCollider || collision.otherCollider is EdgeCollider2D)
        {
            HazardComponent hazardComponent = collision.gameObject.GetComponent<HazardComponent>();

            if (hazardComponent != null)
            {
                Vector2 contact = collision.GetContact(0).point - 0.1f * collision.GetContact(0).normal;
                TakeDamage(hazardComponent.GetDamage(contact));
            }
        }

        if (collision.collider.gameObject.name == "wyrm_head")
        {
            Death?.Invoke();
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        ItemComponent itemComponent = collider.GetComponent<ItemComponent>();

        if (itemComponent != null)
        {
            ItemComponent.ItemType itemType = itemComponent.Consume();
            OnItem(itemType);
        }

        if (collider.gameObject.name.Contains("wyrm_segment"))
        {
            Death?.Invoke();
        }
    }

    public void OnAttackDown()
    {
        _drillAnimator.SetBool("drilling", true);
        _drillHeadAnimator.SetBool("drilling", true);
    }

    public void OnAttackUp()
    {
        _drillAnimator.SetBool("drilling", false);
        _drillHeadAnimator.SetBool("drilling", false);
    }

    public void OnAttackHold()
    {
        if (Time.time < _nextDrillTime) return;
        _nextDrillTime = Time.time + _drillCooldown;

        Vector2 direction = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position).normalized;

        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, _drillRange, _drillMask);

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit2D hit = hits[i];

            if (hit.collider == null) return;

            DestructableComponent destructableComponent = hit.collider.GetComponent<DestructableComponent>();

            if (destructableComponent == null) return;

            Vector2 contactPoint = hit.point - 0.1f * hit.normal;

            destructableComponent.Destroy(contactPoint, _drillTime);
            Drill?.Invoke();
        }
    }

    public void OnSpecial()
    {
        if (_curDynamite-- > 0)
        {
            GameObject dynamiteObject = Instantiate(_dynamitePrefab, _drillPoint.transform.position, Quaternion.identity);
            DynamiteComponent dynamiteComponent = dynamiteObject.GetComponent<DynamiteComponent>();

            dynamiteComponent.PlayerComponent = this;
            dynamiteComponent.ExplodeAction = OnDynamite;
            dynamiteComponent.OnThrow();
        }
    }

    public void TakeDamage(float value)
    {
        if (Time.time < _nextDamageTime) return;
        _nextDamageTime = Time.time + 0.5f;

        _health -= value;
        Damage?.Invoke(value, _health);

        _animator.SetTrigger("hurt");

        if (_health <= 0f) Death?.Invoke();
    }

    void OnItem(ItemComponent.ItemType itemType)
    {
        switch (itemType)
        {
            case ItemComponent.ItemType.Dynamite:
                _curDynamite = _maxDynamite;
                break;
            case ItemComponent.ItemType.HealthPill:
                break;
            case ItemComponent.ItemType.DrillPill:
                break;
            case ItemComponent.ItemType.SpeedPill:
                break;
            default:
                break;
        }
    }

    void OnDynamite(Vector3 hitPoint)
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(hitPoint, _dynamiteRadius, Vector2.right, 0f, _drillMask);

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit2D hit = hits[i];

            DestructableComponent destructableComponent = hit.collider.GetComponent<DestructableComponent>();
            Tilemap tilemap = hit.collider.GetComponent<Tilemap>();
            if (destructableComponent == null || tilemap == null) continue;

            for (int x = -_dynamiteRadius; x <= _dynamiteRadius; x++)
            {
                for (int y = -_dynamiteRadius; y <= _dynamiteRadius; y++)
                {
                    if (Mathf.Abs(x) + Mathf.Abs(y) > _dynamiteRadius) continue;

                    destructableComponent.Destroy(hit.point + new Vector2(x, y), _drillTime);
                }
            }
        }
    }

    void OnDeath()
    {
        _health = 100f;
    }
}