namespace CorporateMessageSystem.Addressees;

public sealed class LoggingAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly ILogger _logger;

    public LoggingAddressee(IAddressee addressee, ILogger logger)
    {
        _addressee = addressee;
        _logger = logger;
    }

    public void SendMessage(Message message)
    {
        _logger.Log($"{message.Header}\n{message.Body}");
        _addressee.SendMessage(message);
    }
}