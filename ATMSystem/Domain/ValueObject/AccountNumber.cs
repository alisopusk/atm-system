using System;

namespace Domain.ValueObject;

public record AccountNumber
{
    public AccountNumber(long value)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Amount must be positive");
        }

        Value = value;
    }
    
    public long Value { get; }
}