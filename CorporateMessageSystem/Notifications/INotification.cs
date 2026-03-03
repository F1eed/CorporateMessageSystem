namespace CorporateMessageSystem.Notifications;

public interface INotification
{
    void SendNotification(string text);
}