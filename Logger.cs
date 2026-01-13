using System.Collections.Generic;

public class Logger
{
    private static Logger instance;
    private List<string> logs;

    // prywatny konstruktor
    private Logger()
    {
        logs = new List<string>();
    }

    // dostęp do jedynej instancji
    public static Logger GetInstance()
    {
        if (instance == null)
        {
            instance = new Logger();
        }
        return instance;
    }

    // rejestrowanie komunikatu
    public void Log(string message)
    {
        logs.Add(message);
    }

    // odczyt dziennika
    public IReadOnlyList<string> GetLogs()
    {
        return logs.AsReadOnly();
    }
}
