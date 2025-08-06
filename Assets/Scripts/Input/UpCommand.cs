public class UpCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public UpCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void hold()
    {
        _inputComponent.OnUpHold();
    }

    public void down()
    {
        _inputComponent.OnUpDown();
    }

    public void up()
    {
        _inputComponent.OnUpUp();
    }
}