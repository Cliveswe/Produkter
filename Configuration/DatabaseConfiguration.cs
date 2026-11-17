using DotNetEnv;
using Npgsql;

namespace Produkter.Configuration;

/// <summary>
/// Provides configuration for creating a PostgreSQL connection string from environment variables.
/// </summary>
/// <remarks>Loads settings from the `.env` file in the current working directory. Uses port 5432 when `DB_PORT`
/// is blank.</remarks>
public static class DatabaseConfiguration
{
    /// <summary>
    /// Builds a database connection string from environment variables.
    /// </summary>
    /// <remarks>Requires <c>DB_HOST</c>, <c>DB_NAME</c>, <c>DB_USER</c>, and <c>DB_PASSWORD</c>. Uses port
    /// 5432 when <c>DB_PORT</c> is unset or empty.</remarks>
    /// <returns>A connection string containing the database host, port, name, username, and password.</returns>
    public static string GetConnectionString()
    {
        LoadEnvironmentVariables();

        // Port is different for users and if it is not set, we will use the default port 5432
        string? port = Environment.GetEnvironmentVariable("DB_PORT");
        
        string host = GetRequiredSettings("DB_HOST");
        string database = GetRequiredSettings("DB_NAME");
        string username = GetRequiredSettings("DB_USER");
        string password = GetRequiredSettings("DB_PASSWORD");

        ValidateSettings(host, database, username, password);

        // Use default port 5432 if DB_PORT is not set or is empty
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

    /// <summary>
    /// Gets the value of a required environment variable.
    /// </summary>
    /// <param name="name">The name of the environment variable.</param>
    /// <returns>The environment variable's value.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the environment variable is not set.</exception>
    private static string GetRequiredSettings(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(
                $"Missing required database environment variable: {name}"
                );
    }

    /// <summary>
    /// Loads environment variables from the `.env` file in the current working directory.
    /// </summary>
    /// <exception cref="FileNotFoundException">The `.env` file does not exist in the current working directory.</exception>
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

    /// <summary>
    /// Validates that all required database settings are provided.
    /// </summary>
    /// <param name="host">The database server host.</param>
    /// <param name="database">The database name.</param>
    /// <param name="username">The database username.</param>
    /// <param name="password">The database password.</param>
    /// <exception cref="InvalidOperationException">Thrown when any setting is null, empty, or consists only of white-space characters.</exception>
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
