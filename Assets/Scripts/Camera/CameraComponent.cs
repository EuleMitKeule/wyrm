using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class CameraComponent : MonoBehaviour
{
    public enum CameraMode { Start, Initial, Normal, End }

    [field: SerializeField] public CameraMode CameraState { get; set; }

    [SerializeField] GameObject _targetObject = default;

    [SerializeField] float _moveSpeed = default;

    PlayerComponent _playerComponent;

    Volume _volume;
    ColorCurves _colorCurves;
    FilmGrain _filmGrain;

    [SerializeField] [Range(0f, 1f)] List<float> _grainValues;
    [SerializeField] [Range(0f, 0.5f)] List<float> _satValues;
    [SerializeField] [Range(0f, 100f)] float _healthThreshhold;

    [SerializeField] float _maxDistance;
    [SerializeField] float _damping;
    [SerializeField] int _shakeCount;

    Vector3 _shakeOffset;
    Coroutine _shakeRoutine;

    GameObject _cameraStart;
    GameObject _cameraEnd;

    void Awake()
    {
        DontDestroyOnLoad(this);

        _volume = GetComponent<Volume>();
        _volume.profile.TryGet(out _colorCurves);
        _volume.profile.TryGet(out _filmGrain);
    }

    public void Setup(GameObject playerObject)
    {
        _targetObject = playerObject;

        if (_targetObject != null) _playerComponent = _targetObject.GetComponent<PlayerComponent>();

        if (_playerComponent != null)
        {
            _playerComponent.Damage += OnDamage;
            _playerComponent.Death += OnDeath;
        }

        _cameraStart = GameObject.Find("camera_start");
        _cameraEnd = GameObject.Find("camera_end");

        ResetEffects();
    }

    void LateUpdate()
    {
        switch (CameraState)
        {
            case CameraMode.Start:

                transform.position = _cameraStart.transform.position;

                break;
            case CameraMode.Initial:

                if (_targetObject == null) return;

                Vector2 curPos = transform.position - _shakeOffset;
                Vector2 newPos = Vector2.Lerp(curPos, _targetObject.transform.position, Time.deltaTime * _moveSpeed);
                transform.position = new Vector3(newPos.x, newPos.y, -10f) + _shakeOffset;

                break;
            case CameraMode.Normal:

                if (_targetObject == null) return;

                curPos = transform.position - _shakeOffset;
                
                newPos = Vector2.Lerp(curPos, _targetObject.transform.position, Time.deltaTime * _moveSpeed);
                transform.position = new Vector3(newPos.x, newPos.y, -10f) + _shakeOffset;

                break;
            case CameraMode.End:

                newPos = Vector2.Lerp(transform.position, _cameraEnd.transform.position, Time.deltaTime * _moveSpeed);
                transform.position = new Vector3(newPos.x, newPos.y, -10f);

                break;
            default:
                break;
        }
    }

    void OnDamage(float value, float health)
    {
        Shake();
        float[] healthVals = new float[_grainValues.Count];
        healthVals[0] = _healthThreshhold;

        for (int i = 1; i < healthVals.Length; i++)
        {
            healthVals[i] = _healthThreshhold - i * _healthThreshhold / healthVals.Length;
        }

        if (health < _healthThreshhold)
        {
            for (int i = healthVals.Length - 1; i > 0; i--)
            {
                if (health <= healthVals[i])
                {
                    _colorCurves.satVsSat.value.MoveKey(0, new Keyframe(0f, _satValues[i]));
                    _filmGrain.intensity.value = _grainValues[i];

                    break;
                }
            }
        }
    }

    void OnDeath()
    {
        ResetEffects();
    }

    void ResetEffects()
    {
        _colorCurves.satVsSat.value.MoveKey(0, new Keyframe(0f, _satValues[0]));
        _filmGrain.intensity.value = _grainValues[0];
    }

    void Shake()
    {
        _shakeOffset = Vector3.zero;
        if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
        _shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        Vector3[] targetPositions = new Vector3[_shakeCount * 2];

        Vector3 startPos = Vector3.zero;

        for (int i = 0; i < targetPositions.Length; i++)
        {
            targetPositions[i] = startPos + new Vector3((i % 2 == 0 ? 1 : -1) * _maxDistance * (1f / (i + 1)), 0f);
        }
        int j = 0;

        while (true)
        {
            yield return new WaitForSeconds(Time.deltaTime);

            if ((_shakeOffset - targetPositions[j]).magnitude < 0.2f)
            {
                if (j == targetPositions.Length - 1)
                {
                    _shakeOffset = Vector3.zero;
                    _shakeRoutine = null;
                    yield break;
                }

                j++;
            }

            _shakeOffset = Vector3.Lerp(_shakeOffset, targetPositions[j], _damping);
        }
    }
}
