using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaferoomFlickerHelper : MonoBehaviour
{
    [SerializeField] GameObject _flickerLight = default;
    [SerializeField] float _flickerProb = default;
    [SerializeField] int _flickerFrames = default;
    int _curFrames = 0;

    void Update()
    {
        if (_curFrames == 0 && Random.Range(0f, 1f) * Time.deltaTime < _flickerProb * Time.deltaTime)
        {
            _flickerLight.SetActive(false);
            _curFrames++;
        }
        else if (_curFrames++ > _flickerFrames)
        {
            _flickerLight.SetActive(true);
            _curFrames = 0;
        }
    }
}
