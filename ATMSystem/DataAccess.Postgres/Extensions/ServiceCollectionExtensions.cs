using Application.Abstractions;
using DataAccess.Postgres.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess.Postgres.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPostgresDataAccess(this IServiceCollection services, string connectionString)
    {
        services.Configure<DatabaseSettings>(options => options.ConnectionString = connectionString);
        services.AddScoped<DapperContext>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUserSessionRepository, UserSessionRepository>();
        services.AddScoped<IAdminSessionRepository, AdminSessionRepository>();

        return services;
    }
}