using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace TestePraticoDevCSharp.Infra.Logging
{
    public sealed class FileLogger
    {
        private readonly object _lockObj = new object();
        private readonly string _logDirectory;

        public FileLogger(string logDirectory)
        {
            _logDirectory = string.IsNullOrWhiteSpace(logDirectory)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
                : logDirectory;
        }

        public void Info(string message)
        {
            Write("INFO", message, null);
        }

        public void Error(string message, Exception ex)
        {
            Write("ERROR", message, ex);
        }

        private void Write(string level, string message, Exception ex)
        {
            try
            {
                Directory.CreateDirectory(_logDirectory);
                var fileName = "app-" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".log";
                var path = Path.Combine(_logDirectory, fileName);

                var sb = new StringBuilder();
                sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
                sb.Append(" [").Append(level).Append("] ");
                sb.AppendLine(message ?? string.Empty);

                if (ex != null)
                {
                    sb.AppendLine(ex.ToString());
                }

                lock (_lockObj)
                {
                    File.AppendAllText(path, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
            }
        }
    }
}
