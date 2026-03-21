using Dapper;
using FluentMigrator.Runner;
using LoanManagement.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LoanManagement.Infrastructure.Migrations
{
    public static class DatabaseMigrations
    {
        public static void Migrate(this IServiceCollection service, IConfiguration configuration, IServiceProvider serviceProvider)
        {
            EnsureDataBaseConnectSqlServer(service, configuration);
            MigrationDatabase(serviceProvider);
        }

        private static void EnsureDataBaseConnectSqlServer(this IServiceCollection service, IConfiguration configuration)
        {
            var connectionStringBuilder = 
                new SqlConnectionStringBuilder(configuration["MSSQLServerSQLConnection:MSSQLServerSQLConnectionString"]);

            var databaseName = connectionStringBuilder.InitialCatalog;

            connectionStringBuilder.Remove("Database");

            using var dbConnection = new SqlConnection(connectionStringBuilder.ConnectionString);

            var parameters = new DynamicParameters();
            parameters.Add("name", databaseName);

            var records = dbConnection.Query("SELECT * FROM sys.databases WHERE name = @name", parameters);

            if (records.Any() == false) dbConnection.Execute($"CREATE DATABASE {databaseName}");
        }

        private static void MigrationDatabase(IServiceProvider serviceProvider)
        {
            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            runner.ListMigrations();
            runner.MigrateUp();
        }
    }
}
