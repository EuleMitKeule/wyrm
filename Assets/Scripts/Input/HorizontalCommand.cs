public class HorizontalCommand : IAxisCommand
{
    InputComponent _inputComponent;

    public HorizontalCommand(InputComponent inputComponent)
    {
        _inputComponent = inputComponent;
    }

    public void OnAxis(float value)
    {
        _inputComponent.OnHorizontal(value);
    }
}