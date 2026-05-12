using System;
using System.Data;

namespace TestePraticoDevCSharp.Data
{
    public static class DbExtensions
    {
        public static IDbCommand CreateCommand(this IDbConnection connection, IDbTransaction transaction)
        {
            var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            return cmd;
        }

        public static void AddParameter(this IDbCommand cmd, string name, object value)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }

        public static int ExecuteNonQuery(this IDbCommand cmd, string sql)
        {
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            return cmd.ExecuteNonQuery();
        }

        public static object ExecuteScalar(this IDbCommand cmd, string sql)
        {
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            return cmd.ExecuteScalar();
        }
    }
}
