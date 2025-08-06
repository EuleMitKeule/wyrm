public class DownCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public DownCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void hold()
    {
        _inputComponent.OnDownHold();
    }

    public void down()
    {
        _inputComponent.OnDownDown();
    }

    public void up()
    {
        _inputComponent.OnDownUp();
    }
}