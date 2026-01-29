using Application.Abstractions;
using DataAccess.InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess.InMemory.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInMemoryDataAccess(this IServiceCollection services)
    {
        services.AddSingleton<IAccountRepository, AccountRepository>();
        services.AddSingleton<ITransactionRepository, TransactionRepository>();
        services.AddSingleton<IUserSessionRepository, UserSessionRepository>();
        services.AddSingleton<IAdminSessionRepository, AdminSessionRepository>();

        return services;
    }
}