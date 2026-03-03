using CorporateMessageSystem.ValueObjects;

namespace CorporateMessageSystem;

public sealed class Message
{
    public string Header { get; }

    public string Body { get; }

    public Priority Priority { get; }

    public Message(string header, string body, int priority)
    {
        Header = header;
        Body = body;
        Priority = new Priority(priority);
    }
}