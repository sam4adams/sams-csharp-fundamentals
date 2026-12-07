namespace CSharpFundamentals.Exercises;

// Module 6 - Working with Strings
public static class Module06_Strings
{
    // TODO: trim both names, make them lowercase and join them with a dash
    // Example: (" Bethany ", "SMITH") -> "bethany-smith"
    public static string CreateEmployeeId(string firstName, string lastName)
    {
        throw new NotImplementedException();
    }

    // TODO: use string interpolation
    // Example: ("Bethany", 34) -> "Hello Bethany, you are 34 years"
    public static string CreateGreeting(string name, int age)
    {
        throw new NotImplementedException();
    }

    // TODO: compare the two names case-insensitively
    // Example: ("Bethany", "BETHANY") -> true
    public static bool NamesMatch(string name1, string name2)
    {
        throw new NotImplementedException();
    }

    // TODO: use double.TryParse; return defaultValue when the text isn't a number.
    // Use CultureInfo.InvariantCulture so "12.5" always means twelve and a half.
    // Example: ("12.5", 0) -> 12.5, ("abc", 7) -> 7
    public static double ParseWageOrDefault(string input, double defaultValue)
    {
        throw new NotImplementedException();
    }

    // TODO: return the uppercase initials of a "First Last" name, using IndexOf and Substring.
    // A single name returns one letter.
    // Example: "bethany smith" -> "BS", "George" -> "G"
    public static string GetInitials(string fullName)
    {
        throw new NotImplementedException();
    }
}
