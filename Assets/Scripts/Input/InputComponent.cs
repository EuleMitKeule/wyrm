using UnityEngine;

[RequireComponent(typeof(MoveComponent))]
[RequireComponent(typeof(PlayerComponent))]
public class InputComponent : MonoBehaviour
{
    MoveComponent _moveComponent;
    PlayerComponent _playerComponent;

    //Vector2 _curDirection;

    void Awake()
    {
        Service.InputManager.LeftCmd = new LeftCommand(this);
        Service.InputManager.RightCmd = new RightCommand(this);
        Service.InputManager.UpCmd = new UpCommand(this);
        Service.InputManager.DownCmd = new DownCommand(this);
        Service.InputManager.JumpCmd = new JumpCommand(this);
        Service.InputManager.AttackCmd = new AttackCommand(this);
        Service.InputManager.HorizontalCmd = new HorizontalCommand(this);
        Service.InputManager.VerticalCmd = new VerticalCommand(this);
        Service.InputManager.SpecialCmd = new SpecialCommand(this);

        _moveComponent = GetComponent<MoveComponent>();
        _playerComponent = GetComponent<PlayerComponent>();
    }

    public void OnHorizontal(float value)
    {
        _moveComponent?.OnHorizontal(value);

        //SetHorizontalDirection(value);
    }

    public void OnVertical(float value)
    {
        //SetVerticalDirection(value);

        _moveComponent?.OnVertical(value);
    }

    public void OnLeftDown()
    {

    }

    public void OnLeftUp()
    {

    }

    public void OnLeftHold()
    {

    }

    public void OnRightDown()
    {

    }

    public void OnRightUp()
    {

    }

    public void OnRightHold()
    {

    }

    public void OnUpDown()
    {

    }

    public void OnUpUp()
    {

    }

    public void OnUpHold()
    {

    }

    public void OnDownDown()
    {

    }

    public void OnDownUp()
    {

    }

    public void OnDownHold()
    {

    }

    public void OnJumpHold()
    {
        _moveComponent?.OnJumpHold();
    }

    public void OnJumpDown()
    {
        _moveComponent?.OnJumpDown();
    }

    public void OnJumpUp()
    {
        _moveComponent?.OnJumpUp();
    }

    public void OnAttackDown()
    {
        _moveComponent?.OnAttackDown();
        _playerComponent?.OnAttackDown();
    }

    public void OnAttackUp()
    {
        _playerComponent?.OnAttackUp();
    }

    public void OnAttackHold()
    {
        _playerComponent?.OnAttackHold();
    }

    public void OnSpecialDown()
    {
        _playerComponent?.OnSpecial();
    }

    public void OnSpecialHold()
    {

    }

    public void OnSpecialUp()
    {

    }
}
