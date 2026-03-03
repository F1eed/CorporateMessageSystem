using CorporateMessageSystem.Notifications;

namespace CorporateMessageSystem.Addressees;

public sealed class NotificationAddressee : IAddressee
{
    private readonly IReadOnlyCollection<string> _words;
    private readonly INotification _notificationSystem;

    public NotificationAddressee(IReadOnlyCollection<string> words, INotification notificationSystem)
    {
        _words = words;
        _notificationSystem = notificationSystem;
    }

    public void SendMessage(Message message)
    {
        foreach (string word in _words)
        {
            if (message.Body.Contains(word, StringComparison.CurrentCultureIgnoreCase)
                || message.Header.Contains(word, StringComparison.CurrentCultureIgnoreCase))
            {
                _notificationSystem.SendNotification($"The {word} in message");
            }
        }
    }
}