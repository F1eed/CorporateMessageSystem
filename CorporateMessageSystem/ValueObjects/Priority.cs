namespace CorporateMessageSystem.ValueObjects;

public struct Priority
{
    public int Value { get; }

    public Priority(int value)
    {
        if (value <= 0)
        {
            throw new ArgumentException("Value must be positive number", nameof(value));
        }

        Value = value;
    }

    public static bool operator >=(Priority left, Priority right)
        => left.Value >= right.Value;

    public static bool operator <=(Priority left, Priority right)
        => !(left >= right);
}