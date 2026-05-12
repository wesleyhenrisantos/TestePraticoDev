using TestePraticoDevCSharp.Infra.Configuration;
using TestePraticoDevCSharp.Infra.Db;
using TestePraticoDevCSharp.Infra.Logging;

namespace TestePraticoDevCSharp.Infra.Services
{
    public static class AppServices
    {
        private static readonly FileLogger _logger = new FileLogger(AppConfig.GetAppSetting("LogDirectory"));
        private static readonly IDbConnectionFactory _connectionFactory = new DbConnectionFactory("Postgres", "Npgsql");

        public static FileLogger Logger
        {
            get { return _logger; }
        }

        public static IDbConnectionFactory ConnectionFactory
        {
            get { return _connectionFactory; }
        }
    }
}
