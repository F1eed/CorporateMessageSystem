namespace CorporateMessageSystem.Notifications;

public sealed class TextNotification : INotification
{
    public void SendNotification(string text)
    {
        Console.WriteLine(text);
    }
}