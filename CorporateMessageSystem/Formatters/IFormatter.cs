namespace CorporateMessageSystem.Formatters;

public interface IFormatter
{
    void WriteHeader(string header);

    void WriteBody(string body);
}