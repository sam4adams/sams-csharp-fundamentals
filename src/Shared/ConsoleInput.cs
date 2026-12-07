namespace CSharpFundamentals.Shared;

/// <summary>
/// The course reads input with int.Parse(Console.ReadLine()). These helpers do the same,
/// but fall back to a default value when nothing (or something invalid) is entered,
/// so every demo can also run unattended with "-- all".
/// </summary>
internal static class ConsoleInput
{
    public static string AskString(string prompt, string fallback)
    {
        Console.Write($"{prompt} [default: {fallback}]: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine(fallback);
            return fallback;
        }

        return input;
    }

    public static int AskInt(string prompt, int fallback)
    {
        string input = AskString(prompt, fallback.ToString());

        if (int.TryParse(input, out int value))
        {
            return value;
        }

        Console.WriteLine($"'{input}' is not a whole number, using {fallback}.");
        return fallback;
    }
}
