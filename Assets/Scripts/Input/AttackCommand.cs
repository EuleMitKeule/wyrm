using UnityEngine;

public class AttackCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public AttackCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void down()
    {
        _inputComponent.OnAttackDown();
    }

    public void hold()
    {
        _inputComponent.OnAttackHold();
    }

    public void up()
    {
        _inputComponent.OnAttackUp();
    }
}