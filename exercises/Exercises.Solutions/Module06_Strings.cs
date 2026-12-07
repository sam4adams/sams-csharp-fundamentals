namespace CSharpFundamentals.Exercises;

public static class Module06_Strings
{
    public static string CreateEmployeeId(string firstName, string lastName)
    {
        return firstName.Trim().ToLower() + "-" + lastName.Trim().ToLower();
    }

    public static string CreateGreeting(string name, int age)
    {
        return $"Hello {name}, you are {age} years";
    }

    public static bool NamesMatch(string name1, string name2)
    {
        return name1.ToUpper() == name2.ToUpper();
    }

    public static double ParseWageOrDefault(string input, double defaultValue)
    {
        if (double.TryParse(input, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double wage))
            return wage;

        return defaultValue;
    }

    public static string GetInitials(string fullName)
    {
        string trimmed = fullName.Trim();
        int space = trimmed.IndexOf(' ');
        if (space < 0)
            return trimmed.Substring(0, 1).ToUpper();

        return (trimmed.Substring(0, 1) + trimmed.Substring(space + 1, 1)).ToUpper();
    }
}
