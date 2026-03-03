namespace CorporateMessageSystem;

public sealed class UserMessage
{
    public bool MessageStatus { get; private set; }

    public Message Message { get; }

    public UserMessage(Message message)
    {
        Message = message;
        MessageStatus = false;
    }

    public MarkAsReadResult MarkAsRead()
    {
        if (MessageStatus)
        {
            return new MarkAsReadResult.Failure();
        }

        MessageStatus = true;
        return new MarkAsReadResult.Success();
    }
}