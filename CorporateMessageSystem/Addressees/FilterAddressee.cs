using CorporateMessageSystem.ValueObjects;

namespace CorporateMessageSystem.Addressees;

public sealed class FilterAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly Priority _priority;

    public FilterAddressee(IAddressee addressee, int priority)
    {
        _addressee = addressee;
        _priority = new Priority(priority);
    }

    public void SendMessage(Message message)
    {
        if (message.Priority >= _priority)
        {
            _addressee.SendMessage(message);
        }
    }
}