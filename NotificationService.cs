using System;

public class NotificationService
{
    public void Announce(int gained)
    {
        Console.WriteLine($"Notification: gained {gained} level(s).");
    }

    public void Announce(string name, int gained)
    {
        Console.WriteLine($"Notification: {name} gained {gained} level(s)!");
    }
}
