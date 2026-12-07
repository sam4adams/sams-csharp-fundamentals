namespace CSharpFundamentals.Exercises;

public class Ticket
{
    public static int TotalCreated;

    public int Number;

    public Ticket()
    {
        TotalCreated++;
        Number = TotalCreated;
    }
}

// A positional record: value-based equality comes for free
public record Pie(string Name, double Price);

public static class Module09_MoreWithClasses
{
    public static double GetRateOrDefault(double? rate)
    {
        return rate ?? 10;
    }

    public static int GetNameLengthOrZero(string? name)
    {
        if (name == null)
            return 0;

        return name.Length;
    }
}
