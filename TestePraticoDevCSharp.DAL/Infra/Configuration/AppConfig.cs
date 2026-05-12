using System.Configuration;

namespace TestePraticoDevCSharp.Infra.Configuration
{
    internal static class AppConfig
    {
        public static string GetConnectionString(string name)
        {
            var cs = ConfigurationManager.ConnectionStrings[name];
            return cs == null ? null : cs.ConnectionString;
        }

        public static string GetAppSetting(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }
    }
}
