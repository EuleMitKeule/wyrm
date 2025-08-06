using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;

public class WyrmComponent : MonoBehaviour
{
    [SerializeField] float _moveVelocity = default;
    [SerializeField] float _turnVelocity = default;
    [SerializeField] float _drillTime = default;
    [SerializeField] float _angleDeadSpace = default;
    [SerializeField] float _minDistance = default;
    [field: SerializeField] public bool CanMove { get; set; }

    Rigidbody2D _rigidbody;
    CapsuleCollider2D _collider;
    GameObject _spawnPoint;
    GameObject _limitPoint;
    GameObject _player;
    PlayerComponent _playerComponent;
    List<GameObject> _segments = new List<GameObject>();

    [SerializeField] GameObject _mapDestroy;
    [SerializeField] DestructableComponent _destructableComponent;

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<CapsuleCollider2D>();
        _mapDestroy = GameObject.Find("map_solid");
        _destructableComponent = _mapDestroy.GetComponent<DestructableComponent>();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
    }

    void Start()
    {
        _spawnPoint = GameObject.Find("spawn_wyrm");
        _limitPoint = GameObject.Find("limit_wyrm");
        _player = GameObject.Find("player");
        _playerComponent = _player.GetComponent<PlayerComponent>();

        _segments.Add(gameObject);
        GameObject parentSegment = GameObject.Find("wyrm_segments");
        for (int i = 0; i < parentSegment.transform.childCount; i++)
            _segments.Add(parentSegment.transform.GetChild(i).gameObject);

        _playerComponent.Death += OnDeath;

        //StartCoroutine(DrillRoutine());
    }

    void LateUpdate()
    {
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //for (int i = 0; i < collision.contactCount; i++)
        //{
        //    DestructableComponent destructableComponent = collision.gameObject.GetComponent<DestructableComponent>();
        //    if (destructableComponent != null)
        //    {
        //        Vector2 contact = collision.GetContact(i).point - 0.1f * collision.GetContact(i).normal;
        //        destructableComponent.Destroy(contact, _drillTime);
        //    }
        //}
    }

    void FixedUpdate()
    {
        if (!CanMove) return;

        float angle = Vector2.SignedAngle(transform.right, transform.position - _player.transform.position);

        if (180f - Mathf.Abs(angle) > _angleDeadSpace)
        {
            float rotZ = transform.rotation.eulerAngles.z;
            rotZ += _turnVelocity * Mathf.Sign(-angle) * Time.fixedDeltaTime;
            transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, rotZ));
        }

        if (transform.position.x >= _limitPoint.transform.position.x && transform.position.y >= _limitPoint.transform.position.y) _rigidbody.velocity = Vector2.zero;
        else _rigidbody.velocity = transform.right * _moveVelocity;
        MoveSegments();
    }

    void MoveSegments()
    {
        for (int i = 1; i < _segments.Count; i++)
        {
            GameObject segment = _segments[i];
            GameObject prevSegment = _segments[i - 1];

            float distance = Vector2.Distance(prevSegment.transform.position, segment.transform.position) - _minDistance;
            float speed = _moveVelocity * distance / _minDistance;

            Vector2 direction = (prevSegment.transform.position - segment.transform.position).normalized;

            segment.transform.position += (Vector3)direction * speed * Time.fixedDeltaTime;

            float angle = Vector2.SignedAngle(segment.transform.right, direction);

            if (180f - Mathf.Abs(angle) > _angleDeadSpace)
            {
                float rotZ = segment.transform.rotation.eulerAngles.z;
                rotZ += _turnVelocity * Mathf.Sign(angle) * Time.fixedDeltaTime;
                segment.transform.rotation = Quaternion.Euler(new Vector3(0, 0, rotZ));
            }
        }
    }

    //IEnumerator DrillRoutine()
    //{
        //while (true)
        //{
        //    yield return new WaitForSeconds(0.5f);

        //    if (!CanMove) continue;
        //    if (_destructableComponent == null) continue;

        //    for (int x = 0; x < 10; x++)
        //    {
        //        for (int y = -8; y < 9; y++)
        //        {
        //            Vector3 worldPos = new Vector3(x + transform.position.x, y + transform.position.y);
        //            _destructableComponent.Destroy(worldPos, _drillTime);
        //        }
        //    }
        //}
    //}

    void OnDeath()
    {
        transform.position = _spawnPoint.transform.position;
    }
}