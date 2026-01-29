using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Abstractions;
using Dapper;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObject;

namespace DataAccess.Postgres.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly DapperContext _context;

    public TransactionRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddTransaction(Transaction transaction)
    {
        string query = """
                       INSERT INTO transactions (account_number, operation_type, amount)
                       VALUES (@Accountnumber, @OperationType, @Amount);
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("AccountNumber", transaction.AccountNumber.Value);
        parameters.Add("OperationType", transaction.TransactionType.ToString());
        parameters.Add("Amount", transaction.Amount.Value);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(query, parameters);
    }

    public async Task<List<Transaction>> GetAllTransactionsByAccount(AccountNumber accountNumber)
    {
        string query = """
                       SELECT account_number, operation_type, amount
                       FROM  transactions
                       WHERE account_number = @AccountNumber;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("AccountNumber", accountNumber.Value);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        IEnumerable<dynamic> result = await connection.QueryAsync(query, parameters);
        var transactions = new List<Transaction>();

        foreach (dynamic item in result)
        {
            dynamic transactionType = Enum.Parse<TransactionType>(item.operation_type);

            var transaction = new Transaction(transactionType, new AccountNumber(item.account_number), new Money(Convert.ToDecimal(item.amount)));

            transactions.Add(transaction);
        }

        return transactions;
    }

    public async Task DeleteTransaction(Transaction transaction)
    {
        string query = """
                       DELETE FROM transactions
                       WHERE account_number = @AccountNumber AND operation_type = @OperationType AND amount = @Amount;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("AccountNumber", transaction.AccountNumber.Value);
        parameters.Add("OperationType", transaction.TransactionType.ToString());
        parameters.Add("Amount", transaction.Amount.Value);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        int affectedRows = await connection.ExecuteAsync(query, parameters);

        if (affectedRows == 0)
        {
            throw new Exception("Transaction doesn't exist");
        }
    }
}