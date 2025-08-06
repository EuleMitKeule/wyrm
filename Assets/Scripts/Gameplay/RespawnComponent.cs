using UnityEngine;

[RequireComponent(typeof(PlayerComponent))]
public class RespawnComponent : MonoBehaviour
{
    PlayerComponent _entityComponent;

    GameObject _spawnPoint = default;

    void Awake()
    {
        _entityComponent = GetComponent<PlayerComponent>();
        _spawnPoint = GameObject.Find("spawn_player");

        _entityComponent.Death += OnDeath;
    }

    void OnDeath()
    {
        transform.position = _spawnPoint.transform.position;
    }
}
