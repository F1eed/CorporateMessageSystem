namespace CorporateMessageSystem;

public sealed class User
{
    private readonly List<UserMessage> _userMessages = [];

    public IReadOnlyCollection<UserMessage> UserMessages => _userMessages;

    public void ReceiveMessage(UserMessage message)
    {
        _userMessages.Add(message);
    }
}