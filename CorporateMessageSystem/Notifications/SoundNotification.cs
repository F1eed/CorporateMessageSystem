namespace CorporateMessageSystem.Notifications;

public sealed class SoundNotification : INotification
{
    public void SendNotification(string text)
    {
        Console.Beep();
    }
}