namespace CorporateMessageSystem.Archivers;

public sealed class InMemoryArchiver : IArchiver
{
    private readonly ICollection<Message> _collection;

    public InMemoryArchiver(ICollection<Message> collection)
    {
        _collection = collection;
    }

    public void Archive(Message message)
    {
        _collection.Add(message);
    }
}