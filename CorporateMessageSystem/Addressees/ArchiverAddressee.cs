using CorporateMessageSystem.Archivers;

namespace CorporateMessageSystem.Addressees;

public sealed class ArchiverAddressee : IAddressee
{
    private readonly IArchiver _archiver;

    public ArchiverAddressee(IArchiver archiver)
    {
        _archiver = archiver;
    }

    public void SendMessage(Message message)
    {
        _archiver.Archive(message);
    }
}