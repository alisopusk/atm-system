using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Abstractions;

public interface IAccountRepository
{
    Task<Account?> FindByAccountNumber(long accountNumber);

    Task AddAccount(Account account);

    Task UpdateAccount(Account account);

    Task DeleteAccount(long accountNumber);
}