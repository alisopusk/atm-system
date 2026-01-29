using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities;

namespace DataAccess.InMemory.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts = new();

    public Task<Account?> FindByAccountNumber(long accountNumber)
    {
        Account? account = _accounts.FirstOrDefault(a => a.AccountNumber.Value == accountNumber);

        return Task.FromResult(account);
    }

    public Task AddAccount(Account? account)
    {
        ArgumentNullException.ThrowIfNull(account);

        _accounts.Add(account);
        return Task.CompletedTask;
    }

    public Task UpdateAccount(Account? account)
    {
        ArgumentNullException.ThrowIfNull(account);

        Account? existing = _accounts.FirstOrDefault(a => a.AccountNumber.Value == account.AccountNumber.Value);

        existing?.ApplyChanges(account.Balance);

        return Task.CompletedTask;
    }

    public Task DeleteAccount(long accountNumber)
    {
        _accounts.RemoveAll(a => a.AccountNumber.Value == accountNumber);

        return Task.CompletedTask;
    }
}