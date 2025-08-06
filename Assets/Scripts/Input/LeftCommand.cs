public class LeftCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public LeftCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void hold()
    {

    }

    public void down()
    {
        _inputComponent.OnLeftDown();
    }

    public void up()
    {
        _inputComponent.OnLeftUp();
    }
}