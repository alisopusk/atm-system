using System.Reflection;
using DbUp;

namespace DataAccess.Postgres.Helpers;

public static class DatabaseHelper
{
    public static bool MigrateDatabase(string connectionString)
    {
        EnsureDatabase.For.PostgresqlDatabase(connectionString);

        DbUp.Engine.UpgradeEngine upgrader = DeployChanges.To.PostgresqlDatabase(connectionString).WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly()).LogToConsole().Build();

        DbUp.Engine.DatabaseUpgradeResult result = upgrader.PerformUpgrade();

        return result.Successful;
    }
}