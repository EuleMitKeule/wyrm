public class JumpCommand : IButtonCommand
{
    InputComponent _inputComponent;

    public JumpCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void hold()
    {
        _inputComponent.OnJumpHold();
    }

    public void down()
    {
        _inputComponent.OnJumpDown();
    }

    public void up()
    {
        _inputComponent.OnJumpUp();
    }
}