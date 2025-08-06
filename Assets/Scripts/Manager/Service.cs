public class Service
{
    public static GameManager GameManager { get; private set; }
    public static InputManager InputManager { get; private set; }
    public static SoundComponent SoundManager { get; private set; }

    public static void Provide(GameManager gameManager)
    {
        GameManager = gameManager;
    }

    public static void Provide(InputManager inputManager)
    {
        InputManager = inputManager;
    }

    public static void Provide(SoundComponent soundManager)
    {
        SoundManager = soundManager;
    }
}