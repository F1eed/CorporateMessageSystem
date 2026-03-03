namespace CorporateMessageSystem;

public abstract record MarkAsReadResult
{
    public sealed record Success : MarkAsReadResult;

    public sealed record Failure : MarkAsReadResult;
}