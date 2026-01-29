using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities;
using Domain.ValueObject;

namespace DataAccess.InMemory.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();

    public Task AddTransaction(Transaction? transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        _transactions.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<List<Transaction>> GetAllTransactionsByAccount(AccountNumber accountNumber)
    {
        var allTransactions = _transactions.Where(t => t.AccountNumber == accountNumber).ToList();
        return Task.FromResult(allTransactions);
    }

    public Task DeleteTransaction(Transaction transaction)
    {
        _transactions.Remove(transaction);
        return Task.CompletedTask;
    }
}