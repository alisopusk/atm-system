namespace Domain.ResultType;

public abstract record AccountResult
{
    private AccountResult() { }

    public sealed record InvalidAmount() : AccountResult;

    public sealed record Success() : AccountResult;

    public sealed record InsufficientFunds() : AccountResult;
}