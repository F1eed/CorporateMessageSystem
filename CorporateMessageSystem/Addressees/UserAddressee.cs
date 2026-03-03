namespace CorporateMessageSystem.Addressees;

public sealed class UserAddressee : IAddressee
{
    private readonly User _user;

    public UserAddressee(User user)
    {
        _user = user;
    }

    public void SendMessage(Message message)
    {
        _user.ReceiveMessage(new UserMessage(message));
    }
}