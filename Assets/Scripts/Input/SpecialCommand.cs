using UnityEngine;

public class SpecialCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public SpecialCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void down()
    {
        _inputComponent.OnSpecialDown();
    }

    public void hold()
    {
        _inputComponent.OnSpecialHold();
    }

    public void up()
    {
        _inputComponent.OnSpecialUp();
    }
}