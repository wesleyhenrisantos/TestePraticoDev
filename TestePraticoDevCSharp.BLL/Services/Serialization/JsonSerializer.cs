using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace TestePraticoDevCSharp.Services.Serialization
{
    internal static class JsonSerializer
    {
        public static string Serialize<T>(T value)
        {
            var sb = new StringBuilder();
            WriteValue(sb, value);
            return sb.ToString();
        }

        public static T Deserialize<T>(string json)
        {
            throw new NotSupportedException("Deserialize não é necessário para este teste.");
        }

        private static void WriteValue(StringBuilder sb, object value)
        {
            if (value == null)
            {
                sb.Append("null");
                return;
            }

            var type = value.GetType();

            if (value is string s)
            {
                WriteString(sb, s);
                return;
            }

            if (value is bool b)
            {
                sb.Append(b ? "true" : "false");
                return;
            }

            if (value is DateTime dt)
            {
                WriteString(sb, dt.ToString("o", CultureInfo.InvariantCulture));
                return;
            }

            if (type.IsEnum)
            {
                sb.Append(Convert.ToInt32(value, CultureInfo.InvariantCulture));
                return;
            }

            if (IsNumber(type))
            {
                sb.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                return;
            }

            if (value is IEnumerable enumerable)
            {
                sb.Append('[');
                var first = true;
                foreach (var item in enumerable)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    WriteValue(sb, item);
                }
                sb.Append(']');
                return;
            }

            WriteObject(sb, value);
        }

        private static void WriteObject(StringBuilder sb, object value)
        {
            sb.Append('{');

            var props = value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var first = true;
            for (var i = 0; i < props.Length; i++)
            {
                var p = props[i];
                if (!p.CanRead) continue;

                if (!first) sb.Append(',');
                first = false;

                WriteString(sb, p.Name);
                sb.Append(':');
                WriteValue(sb, p.GetValue(value, null));
            }

            sb.Append('}');
        }

        private static void WriteString(StringBuilder sb, string value)
        {
            sb.Append('"');
            if (!string.IsNullOrEmpty(value))
            {
                for (var i = 0; i < value.Length; i++)
                {
                    var ch = value[i];
                    switch (ch)
                    {
                        case '"': sb.Append("\\\""); break;
                        case '\\': sb.Append("\\\\"); break;
                        case '\b': sb.Append("\\b"); break;
                        case '\f': sb.Append("\\f"); break;
                        case '\n': sb.Append("\\n"); break;
                        case '\r': sb.Append("\\r"); break;
                        case '\t': sb.Append("\\t"); break;
                        default:
                            if (ch < 32)
                            {
                                sb.Append("\\u");
                                sb.Append(((int)ch).ToString("x4", CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                sb.Append(ch);
                            }
                            break;
                    }
                }
            }
            sb.Append('"');
        }

        private static bool IsNumber(Type type)
        {
            return type == typeof(byte) || type == typeof(sbyte)
                   || type == typeof(short) || type == typeof(ushort)
                   || type == typeof(int) || type == typeof(uint)
                   || type == typeof(long) || type == typeof(ulong)
                   || type == typeof(float) || type == typeof(double)
                   || type == typeof(decimal);
        }
    }
}
