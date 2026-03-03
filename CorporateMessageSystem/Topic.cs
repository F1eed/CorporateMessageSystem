using CorporateMessageSystem.Addressees;

namespace CorporateMessageSystem;

public sealed class Topic
{
    private readonly IReadOnlyCollection<IAddressee> _addressees;

    public string TopicName { get; }

    public Topic(string topicName, IReadOnlyCollection<IAddressee> addressees)
    {
        TopicName = topicName;
        _addressees = addressees;
    }

    public void SendMessage(Message message)
    {
        foreach (IAddressee addressee in _addressees)
        {
            addressee.SendMessage(message);
        }
    }
}