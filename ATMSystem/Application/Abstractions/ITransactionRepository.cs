using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.ValueObject;

namespace Application.Abstractions;

public interface ITransactionRepository
{
    Task AddTransaction(Transaction transaction);

    Task<List<Transaction>> GetAllTransactionsByAccount(AccountNumber accountNumber);

    Task DeleteTransaction(Transaction transaction);
}