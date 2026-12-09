public static class GameEvents
{
    public delegate void GameEventHandler();

    public static event GameEventHandler OnPlayerDied;
    public static event GameEventHandler OnPlayerJumped;
    public static event GameEventHandler OnPointScored;   

    public static void RaisePlayerDied()
    {
        OnPlayerDied?.Invoke();
    }

    public static void RaisePlayerJumped()
    {
        OnPlayerJumped?.Invoke();
    }

    public static void RaisePointScored()               
    {
        OnPointScored?.Invoke();
    }
}