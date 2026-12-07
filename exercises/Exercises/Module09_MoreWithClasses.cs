namespace CSharpFundamentals.Exercises;

// Module 9 - Doing More with Classes and Custom Types

public class Ticket
{
    // Static: shared by all Ticket objects
    public static int TotalCreated;

    public int Number;

    // TODO: every new ticket increases TotalCreated by one and gets that value as its Number
    public Ticket()
    {
        throw new NotImplementedException();
    }
}

// TODO: two pies with the same name and price should be EQUAL (pie1 == pie2 is true).
// With a class that's not the case (memory-based equality).
// Replace this whole class with a one-line positional record:  public record Pie(string Name, double Price);
public class Pie
{
    public Pie(string name, double price)
    {
        Name = name;
        Price = price;
    }

    public string Name { get; }
    public double Price { get; }
}

public static class Module09_MoreWithClasses
{
    // TODO: return the rate, or 10 when it's null (hint: the ?? operator)
    public static double GetRateOrDefault(double? rate)
    {
        throw new NotImplementedException();
    }

    // TODO: return the length of the name, or 0 when name is null (without crashing!)
    public static int GetNameLengthOrZero(string? name)
    {
        throw new NotImplementedException();
    }
}
