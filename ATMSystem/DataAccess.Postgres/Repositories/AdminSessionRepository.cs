using System;
using System.Threading.Tasks;
using Application.Abstractions;
using Dapper;
using Domain.Entities;

namespace DataAccess.Postgres.Repositories;

public class AdminSessionRepository : IAdminSessionRepository
{
    private readonly DapperContext _context;

    public AdminSessionRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddSession(AdminSession session)
    {
        string checkQuery = """
                            SELECT COUNT(1)
                            FROM sessions
                            WHERE session_id = @SessionId;
                            """;
        var checkParameters = new DynamicParameters();
        checkParameters.Add("@SessionId", session.Id);
        using System.Data.IDbConnection connection = _context.CreateConnection();
        int exists = await connection.ExecuteScalarAsync<int>(checkQuery, checkParameters);
        if (exists > 0)
        {
            throw new Exception("Session already exists");
        }

        string query = """
                       INSERT INTO sessions (session_id, account_number, is_admin)
                       VALUES (@SessionId, @AccountNumber, @IsAdmin);
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("SessionId", session.Id);
        parameters.Add("AccountNumber", null);
        parameters.Add("IsAdmin", true);

        await connection.ExecuteAsync(query, parameters);
    }

    public async Task DeleteSession(AdminSession session)
    {
        string query = """
                       DELETE FROM sessions
                       WHERE session_id = @SessionId;
                       """;
        var parameters = new DynamicParameters();
        parameters.Add("@SessionId", session.Id);

        System.Data.IDbConnection connection = _context.CreateConnection();
        int affectedRows = await connection.ExecuteAsync(query, parameters);

        if (affectedRows == 0)
        {
            throw new Exception("Session doesn't exist");
        }
    }
}