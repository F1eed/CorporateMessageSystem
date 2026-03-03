namespace CorporateMessageSystem.Archivers;

public interface IArchiver
{
    void Archive(Message message);
}