public class VerticalCommand : IAxisCommand
{
    InputComponent _inputComponent;

    public VerticalCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void OnAxis(float value)
    {
        _inputComponent.OnVertical(value);
    }
}