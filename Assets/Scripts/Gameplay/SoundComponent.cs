using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundComponent : MonoBehaviour
{
    AudioSource[] _sources;

    PlayerComponent _playerComponent;
    MoveComponent _moveComponent;


    void Awake()
    {
        Service.Provide(this);
        _sources = GetComponents<AudioSource>();
    }

    public void PlaySound(int sound)
    {
        _sources[sound].Play();
    }

    public void SetPlayer(PlayerComponent playerComponent)
    {
        _playerComponent = playerComponent;
        playerComponent.Damage += OnPlayerDamage;
        playerComponent.Death += OnPlayerDeath;
        playerComponent.Drill += OnPlayerDrill;
    }

    public void SetPlayerMove(MoveComponent moveComponent)
    {
        _moveComponent = moveComponent;
        _moveComponent.Jump += OnPlayerJump;
        _moveComponent.Move += OnPlayerMove;
    }

    void OnPlayerDamage(float damage, float health)
    {
        _sources[2].Play();
    }

    void OnPlayerJump()
    {
        _sources[4].Play();
    }

    void OnPlayerMove()
    {
        //if (!_sources[3].isPlaying) _sources[3].Play();
    }

    void OnPlayerDeath()
    {
        _sources[0].Play();
    }

    void OnPlayerDrill()
    {
        _sources[1].Play();
    }

    public void PlayExplode()
    {
        _sources[5].Play();
    }
}
