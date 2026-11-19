using Microsoft.Extensions.Logging;

namespace Produkter.Extensions;

/// <summary>
/// Provides logging configuration extensions for the application.
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Disables logging for Entity Framework Core database command and transaction categories.
    /// </summary>
    /// <param name="logging">The logging builder to configure.</param>
    /// <returns>The configured logging builder.</returns>
    public static ILoggingBuilder AddApplicationLogging(this ILoggingBuilder logging)
    {
        logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.None);
        logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Transaction", LogLevel.None);

        return logging;
    }
}
