namespace CorporateMessageSystem.Formatters;

public class MarkdownFormatter : IFormatter
{
    private readonly IFormatter _formatter;

    public MarkdownFormatter(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void WriteHeader(string header)
    {
        _formatter.WriteHeader($"# {header}");
    }

    public void WriteBody(string body)
    {
        _formatter.WriteBody(body);
    }
}