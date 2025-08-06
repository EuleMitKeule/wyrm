using System;
using UnityEngine;

public class SaferoomComponent : MonoBehaviour
{
    GameObject _leftDoor;
    GameObject _rightDoor;
    Animator _leftDoorAnimator;
    Animator _rightDoorAnimator;
    Collider2D _leftTrigger;
    Collider2D _midTrigger;
    Collider2D _rightTrigger;
    Collider2D _wyrmTrigger;

    public event Action EnterRoom;
    public event Action SaveRoom;
    public event Action LeaveRoom;
    public event Action ExitRoom;
    public event Action WyrmRoom;

    void Awake()
    {
        _leftDoor = transform.Find("parent_door_left").gameObject;
        _rightDoor = transform.Find("parent_door_right").gameObject;
        _leftDoorAnimator = _leftDoor.GetComponent<Animator>();
        _rightDoorAnimator = _rightDoor.GetComponent<Animator>();
        _leftTrigger = GetComponents<Collider2D>()[0];
        _midTrigger = GetComponents<Collider2D>()[1];
        _rightTrigger = GetComponents<Collider2D>()[2];
        _wyrmTrigger = GetComponents<Collider2D>()[3];
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.position.x > _wyrmTrigger.bounds.center.x - _wyrmTrigger.bounds.extents.x)
        {
            WyrmRoom?.Invoke();
        }
        else if (other.transform.position.x > _rightTrigger.bounds.center.x - _rightTrigger.bounds.extents.x)
        {
            ExitRoom?.Invoke();
        }
        else if (other.transform.position.x > _midTrigger.bounds.center.x - _midTrigger.bounds.extents.x)
        {
            SaveRoom?.Invoke();
        }
        else if (other.transform.position.x > _leftTrigger.bounds.center.x - _leftTrigger.bounds.extents.x)
        {
            EnterRoom?.Invoke();
        }
    }

    public void SetLeftDoor(bool open)
    {
        _leftDoorAnimator.SetTrigger(open ? "open" : "close");
    }

    public void SetRightDoor(bool open)
    {
        _rightDoorAnimator.SetTrigger(open ? "open" : "close");
    }
}
