using System;

class Program
{
    static void Main()
    {
        Logger logger1 = Logger.GetInstance();
        Logger logger2 = Logger.GetInstance();

        logger1.Log("Start aplikacji");
        logger2.Log("Użytkownik zalogowany");
        logger1.Log("Błąd połączenia");

        Console.WriteLine("Ta sama instancja? " + (logger1 == logger2));

        Console.WriteLine("Dziennik logów:");
        foreach (var log in logger1.GetLogs())
        {
            Console.WriteLine("- " + log);
        }
    }
}
