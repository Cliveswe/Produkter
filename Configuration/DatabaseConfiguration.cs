
using DotNetEnv;
using Npgsql;

namespace Produkter.Configuration;

public static class DatabaseConfiguration
{
    public static string GetConnectionString()
    {
        LoadEnvironmentVariables();

        string host = GetRequiredSettings("DB_HOST");
        string port = GetRequiredSettings("DB_PORT");
        string database = GetRequiredSettings("DB_NAME");
        string username = GetRequiredSettings("DB_USER");
        string password = GetRequiredSettings("DB_PASSWORD");

        ValidateSettings(host, database, username, password);

        int dbPort = string.IsNullOrWhiteSpace(port)
            ? 5432
            : int.Parse(port);

        NpgsqlConnectionStringBuilder connectionString = new()
        {
            Host = host,
            Port = dbPort,
            Database = database,
            Username = username,
            Password = password
        };

        return connectionString.ConnectionString;
    }

    private static string GetRequiredSettings(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(
                $"Missing required database environment variable: {name}"
                );
    }

    private static void LoadEnvironmentVariables()
    {
        string envPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            ".env");

        if (!File.Exists(envPath))
        {
            throw new FileNotFoundException(
                ".env file not found!",
                envPath);
        }

        Env.Load(envPath);
    }

    private static void ValidateSettings(
        string? host,
        string? database,
        string? username,
        string? password)
    {
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(database) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Missing required database environment variables. " +
                "Check DB_HOST, DB_NAME, DB_USER and DB_PASSWORD.");
        }
    }
}
