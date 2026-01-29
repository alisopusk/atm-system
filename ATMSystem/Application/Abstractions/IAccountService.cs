using System.Threading.Tasks;
using Application.ResultType;

namespace Application.Abstractions;

public interface IAccountService
{
    Task<AccountServiceResult> CreateAccount(long accountNumber, long pinCode, decimal balance);

    Task<AccountServiceResult> GetBalance(long accountNumber);

    Task<AccountServiceResult> Withdraw(long accountNumber, decimal withdrawAmount);

    Task<AccountServiceResult> Deposit(long accountNumber, decimal amount);

    Task<AccountServiceResult> GetTransactionsHistory(long accountNumber);
}