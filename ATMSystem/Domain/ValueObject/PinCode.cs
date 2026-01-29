using System;

namespace Domain.ValueObject;

public class PinCode
{
    public PinCode(long code)
    {
        if (code.ToString().Length != 4)
        {
            throw new ArgumentOutOfRangeException(nameof(code), "Pin code must be four characters");
        }

        Value = code;
    }
    
    public long Value { get; }
}