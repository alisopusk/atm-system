using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.ResultType;
using Domain.Entities;
using Domain.Enums;
using Domain.ResultType;
using Domain.ValueObject;

namespace Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public AccountService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<AccountServiceResult> CreateAccount(long accountNumber, long pinCode, decimal balance)
    {
        Account? existingAccount = await _accountRepository.FindByAccountNumber(accountNumber);
        if (existingAccount != null)
        {
            return new AccountServiceResult.AccountAlreadyExists();
        }

        var account = new Account(new AccountNumber(accountNumber), new PinCode(pinCode), new Money(balance));

        await _accountRepository.AddAccount(account);

        await _transactionRepository.AddTransaction(new Transaction(TransactionType.Deposit, new AccountNumber(accountNumber), new Money(balance)));

        return new AccountServiceResult.SuccessCreate();
    }

    public async Task<AccountServiceResult> GetBalance(long accountNumber)
    {
        Account? account = await _accountRepository.FindByAccountNumber(accountNumber);
        if (account == null)
        {
            return new AccountServiceResult.AccountNotFound();
        }

        await _transactionRepository.AddTransaction(new Transaction(TransactionType.CheckBalance, new AccountNumber(accountNumber), new Money(0)));

        return new AccountServiceResult.SuccessGetBalance(account.Balance.Value);
    }

    public async Task<AccountServiceResult> Withdraw(long accountNumber, decimal withdrawAmount)
    {
        Account? account = await _accountRepository.FindByAccountNumber(accountNumber);
        if (account == null)
        {
            return new AccountServiceResult.AccountNotFound();
        }

        AccountResult withdrawResult = account.Withdraw(new Money(withdrawAmount));

        if (withdrawResult is AccountResult.InsufficientFunds)
        {
            return new AccountServiceResult.InsufficientFunds();
        }

        await _accountRepository.UpdateAccount(account);

        await _transactionRepository.AddTransaction(new Transaction(TransactionType.Withdraw, new AccountNumber(accountNumber), new Money(withdrawAmount)));
        return new AccountServiceResult.SuccessWithdraw();
    }

    public async Task<AccountServiceResult> Deposit(long accountNumber, decimal amount)
    {
        Account? account = await _accountRepository.FindByAccountNumber(accountNumber);

        if (account == null)
        {
            return new AccountServiceResult.AccountNotFound();
        }

        account.Deposit(new Money(amount));

        await _accountRepository.UpdateAccount(account);

        await _transactionRepository.AddTransaction(new Transaction(TransactionType.Deposit, new AccountNumber(accountNumber), new Money(amount)));
        return new AccountServiceResult.SuccessDeposit();
    }

    public async Task<AccountServiceResult> GetTransactionsHistory(long accountNumber)
    {
        Account? account = await _accountRepository.FindByAccountNumber(accountNumber);

        if (account == null)
        {
            return new AccountServiceResult.AccountNotFound();
        }

        List<Transaction> transactions = await _transactionRepository.GetAllTransactionsByAccount(new AccountNumber(accountNumber));

        if (transactions.Count == 0)
        {
            return new AccountServiceResult.OperationFailed();
        }

        return new AccountServiceResult.SuccessTransactionHistory(transactions);
    }
}