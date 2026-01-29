using System.Collections.Generic;
using Domain.Entities;

namespace Application.ResultType;

public abstract record AccountServiceResult
{
    private AccountServiceResult() { }

    public sealed record AccountAlreadyExists() : AccountServiceResult;

    public sealed record InsufficientFunds() : AccountServiceResult;

    public sealed record OperationFailed() : AccountServiceResult;

    public sealed record AccountNotFound() : AccountServiceResult;

    public sealed record SuccessCreate() : AccountServiceResult;

    public sealed record SuccessGetBalance(decimal Balance) : AccountServiceResult;

    public sealed record SuccessWithdraw() : AccountServiceResult;

    public sealed record SuccessDeposit() : AccountServiceResult;

    public sealed record SuccessTransactionHistory(IEnumerable<Transaction> Transactions) : AccountServiceResult;
}