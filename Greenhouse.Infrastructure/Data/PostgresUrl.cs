using Npgsql;

namespace Greenhouse.Infrastructure.Data;

// Render та інші хмари видають рядок підключення як URL: postgres://user:password@host:port/database
// Npgsql такого формату не приймає, тому перетворюємо його в рядок "Host=...;Username=...".
public static class PostgresUrl
{
    public static string ToNpgsql(string value)
    {
        if (!value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return value; // уже у форматі Npgsql

        var uri = new Uri(value);
        var userInfo = uri.UserInfo.Split(':', 2);
        var csb = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            // зовнішнє підключення до Render вимагає SSL; внутрішнє (без домену) працює і без нього
            SslMode = uri.Host.Contains('.') ? SslMode.Require : SslMode.Prefer
        };
        return csb.ConnectionString;
    }
}
