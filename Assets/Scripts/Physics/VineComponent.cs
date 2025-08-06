using System.Collections.Generic;
using UnityEngine;

public class VineComponent : MonoBehaviour
{

    [SerializeField] Sprite[] _spritesForUnit = default;
    [SerializeField] int _segmentsPerUnit = default;
    [SerializeField] int _hardDamping = default;
    [SerializeField] float _softDamping = default;

    [field: SerializeField] public int VineHeight { get; private set; }
    [field: SerializeField] public float MinDist { get; private set; }
    [field: SerializeField] public float VineFriction { get; private set; }
    [field: SerializeField] public float VineFrictionAngleModifier { get; private set; }
    [field: SerializeField] public float VineBackToNormalFrictionDamping { get; private set; }
    [field: SerializeField] public float VineBackToNormalVelocity { get; private set; }
    [field: SerializeField] public float VineIdleStretch { get; private set; }
    [field: SerializeField] public float VineIdleFactor { get; private set; }

    [field: SerializeField] public float Taut { get; set; }
    [field: SerializeField] public float Angle { get; set; }
    [field: SerializeField] public bool Boarded { get; set; }

    float _boardedAng;

    //List<Anglo> _anglos = new List<Anglo>();
    List<float[]> buffers = new List<float[]>();
    List<GameObject> _segments = new List<GameObject>();

    void Start()
    {
        GameObject next;
        GameObject last = transform.GetChild(0).gameObject;

        buffers.Add(new float[_hardDamping]);
        _segments.Add(last);

        for (int i = 1; i < VineHeight * _segmentsPerUnit; i++)
        {
            next = Instantiate(last, last.transform);

            next.transform.localPosition = new Vector3(0f, -1f / _segmentsPerUnit, 0f);

            next.name = gameObject.name + i.ToString();

            next.GetComponent<SpriteRenderer>().sprite = _spritesForUnit[i % _segmentsPerUnit];

            last = next;

            buffers.Add(new float[_hardDamping]);
            _segments.Add(last);
        }

        //transform.GetChild(1).position = new Vector3(transform.position.x, transform.position.y - VineHeight, 0f);
        //transform.GetChild(1).parent = last.transform;
    }

    void FixedUpdate()
    {
        Transform next, last = transform.GetChild(0);

        for (int i = 1; i < VineHeight * _segmentsPerUnit; i++)
        {
            next = _segments[i].transform;

            if (i >= Taut * _segmentsPerUnit)
            {

                next.eulerAngles = new Vector3(0f, 0f, Shift(buffers[i], last.eulerAngles.z));
            }
            else
            {
                Shift(buffers[i], Angle);
                next.eulerAngles = new Vector3(0f, 0f, Angle);
            }

            last = next;
        }

        if (!Boarded)
        {
            Taut = Mathf.Max(0f, Taut - VineBackToNormalVelocity * Time.fixedDeltaTime);
            Angle = Mathf.Lerp(Mathf.Sin(Time.time * VineIdleStretch) * VineIdleFactor, _boardedAng, Taut * VineBackToNormalFrictionDamping);
        }
        else
        {
            _boardedAng = Angle;
        }

        transform.GetChild(0).localEulerAngles = new Vector3(0, 0, Angle);
        Shift(buffers[0], Angle);
    }

    float Shift(float[] buffer, float next)
    {
        for (int i = 0; i < _hardDamping - 1; i++)
        {
            buffer[i] = buffer[i + 1];
        }

        if (next > 180)
        {
            buffer[_hardDamping - 1] = next - 360f;
        }
        else
        {
            buffer[_hardDamping - 1] = next;
        }

        return Mathf.Lerp(buffer[0], buffer[1], _softDamping);
    }
}