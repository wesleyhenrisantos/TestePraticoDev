using System;
using System.Data;
using System.Data.Common;
using TestePraticoDevCSharp.Infra.Configuration;

namespace TestePraticoDevCSharp.Infra.Db
{
    public sealed class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionStringName;
        private readonly string _providerInvariantName;

        public DbConnectionFactory(string connectionStringName, string providerInvariantName)
        {
            if (string.IsNullOrWhiteSpace(connectionStringName)) throw new ArgumentException("Nome da connection string não informado.", nameof(connectionStringName));
            if (string.IsNullOrWhiteSpace(providerInvariantName)) throw new ArgumentException("Provider invariant name não informado.", nameof(providerInvariantName));

            _connectionStringName = connectionStringName;
            _providerInvariantName = providerInvariantName;
        }

        public IDbConnection Create()
        {
            var connectionString = AppConfig.GetConnectionString(_connectionStringName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException($"Connection string '{_connectionStringName}' não encontrada no App.config.");
            }

            var factory = DbProviderFactories.GetFactory(_providerInvariantName);
            var conn = factory.CreateConnection();
            if (conn == null) throw new InvalidOperationException("Falha ao criar conexão via DbProviderFactory.");

            conn.ConnectionString = connectionString;
            try
            {
                var csb = new DbConnectionStringBuilder { ConnectionString = conn.ConnectionString };
                var dataSource = csb.ContainsKey("Host") ? Convert.ToString(csb["Host"]) : null;
                var database = csb.ContainsKey("Database") ? Convert.ToString(csb["Database"]) : null;
                var user = csb.ContainsKey("Username") ? Convert.ToString(csb["Username"]) : (csb.ContainsKey("User ID") ? Convert.ToString(csb["User ID"]) : null);
                System.Diagnostics.Debug.WriteLine($"[DB] Provider={_providerInvariantName} host={dataSource} db={database} user={user}");
            }
            catch
            {
            }

            return conn;
        }
    }
}
