using CorporateMessageSystem.Formatters;

namespace CorporateMessageSystem.Archivers;

public sealed class FormattingArchiver : IArchiver
{
    private readonly IFormatter _formatter;

    public FormattingArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Archive(Message message)
    {
        _formatter.WriteHeader(message.Header);
        _formatter.WriteBody(message.Body);
    }
}