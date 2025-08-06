public class RightCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public RightCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void hold()
    {

    }

    public void down()
    {
        _inputComponent.OnRightDown();
    }

    public void up()
    {
        _inputComponent.OnRightUp();
    }
}