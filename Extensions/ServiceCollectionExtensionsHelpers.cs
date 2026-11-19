namespace Produkter.Extensions;

public static class ServiceCollectionExtensionsHelpers
{
    /// <summary>
    /// Writes the title between separator lines, preceded by a blank line.
    /// </summary>
    /// <param name="title">The section title to write.</param>
    public static void WriteSection(this string title)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("========================================");
    }

    /// <summary>
    /// Writes the message to the console in red.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteError(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Red);
    }

    /// <summary>
    /// Writes the specified message to the console in cyan.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteInfo(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Cyan);
    }

    /// <summary>
    /// Writes the message in green.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteSuccess(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Green);
    }

    /// <summary>
    /// Writes a warning message in yellow.
    /// </summary>
    /// <param name="message">The warning message to write.</param>
    public static void WriteWarning(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Yellow);
    }

    /// <summary>
    /// Writes a message to the console in the specified foreground color, then restores the original color.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="color">The foreground color to use while writing the message.</param>
    private static void WriteColoredMessage(string message, ConsoleColor color)
    {
        ConsoleColor originalColor = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }
}