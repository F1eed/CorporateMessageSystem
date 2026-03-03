namespace CorporateMessageSystem.Formatters;

public sealed class FileFormatter : IFormatter
{
    private readonly StreamWriter _writer;

    public FileFormatter(StreamWriter writer)
    {
        _writer = writer;
    }

    public void WriteHeader(string header)
    {
        _writer.Write(header);
    }

    public void WriteBody(string body)
    {
        _writer.Write(body);
    }
}