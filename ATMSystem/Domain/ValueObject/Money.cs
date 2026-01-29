using System;

namespace Domain.ValueObject;

public class Money
{
    public Money(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        }

        Value = amount;
    }
    
    public decimal Value { get; }
}