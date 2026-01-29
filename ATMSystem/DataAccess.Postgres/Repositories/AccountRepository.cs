using System;
using System.Threading.Tasks;
using Application.Abstractions;
using Dapper;
using Domain.Entities;
using Domain.ValueObject;

namespace DataAccess.Postgres.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly DapperContext _context;

    public AccountRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Account?> FindByAccountNumber(long accountNumber)
    {
        string query = """
                       SELECT account_number, pin_code, balance
                       FROM accounts
                       WHERE account_number = @AccountNumber;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("@AccountNumber", accountNumber);
        using System.Data.IDbConnection connection = _context.CreateConnection();
        dynamic? result = await connection.QuerySingleOrDefaultAsync(query, parameters);

        if (result == null)
        {
            return null;
        }

        return new Account(
            new AccountNumber(result.account_number),
            new PinCode(result.pin_code),
            new Money(result.balance));
    }

    public async Task AddAccount(Account account)
    {
        string checkQuery = """
                       SELECT COUNT(1)
                       FROM accounts
                       WHERE account_number = @AccountNumber;
                       """;
        var checkParameters = new DynamicParameters();
        checkParameters.Add("@AccountNumber", account.AccountNumber.Value);
        using System.Data.IDbConnection connection = _context.CreateConnection();
        int exists = await connection.ExecuteScalarAsync<int>(checkQuery, checkParameters);
        if (exists > 0)
        {
            throw new Exception("Account already exists");
        }

        string query = """
                       INSERT INTO accounts (account_number, pin_code, balance)
                       VALUES (@AccountNumber, @PinCode, @Balance); 
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("@AccountNumber", account.AccountNumber.Value);
        parameters.Add("@PinCode", account.Code.Value);
        parameters.Add("@Balance", account.Balance.Value);

        await connection.ExecuteAsync(query, parameters);
    }

    public async Task UpdateAccount(Account account)
    {
        string query = """
                       UPDATE accounts
                       SET balance = @Balance
                       WHERE account_number = @AccountNumber;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("@Balance", account.Balance.Value);
        parameters.Add("@AccountNumber", account.AccountNumber.Value);

        System.Data.IDbConnection connection = _context.CreateConnection();
        int result = await connection.ExecuteAsync(query, parameters);
        if (result == 0)
        {
            throw new Exception("Account not found");
        }
    }

    public async Task DeleteAccount(long accountNumber)
    {
        string query = """
                       DELETE FROM accounts
                       WHERE account_number = @AccountNumber;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("@AccountNumber", accountNumber);

        System.Data.IDbConnection connection = _context.CreateConnection();
        int affectedRows = await connection.ExecuteAsync(query, parameters);

        if (affectedRows == 0)
        {
            throw new Exception("Account not found");
        }
    }
}