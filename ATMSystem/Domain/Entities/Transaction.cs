using Domain.Enums;
using Domain.ValueObject;

namespace Domain.Entities;

public class Transaction
{
    public Transaction(TransactionType transactionType, AccountNumber accountNumber, Money amount)
    {
        TransactionType = transactionType;
        AccountNumber = accountNumber;
        Amount = amount;
    }
    
    public TransactionType TransactionType { get; }

    public AccountNumber AccountNumber { get; }

    public Money Amount { get; }
}