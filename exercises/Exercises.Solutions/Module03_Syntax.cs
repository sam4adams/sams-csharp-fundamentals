namespace CSharpFundamentals.Exercises;

public static class Module03_Syntax
{
    public static double CelsiusToFahrenheit(double celsius)
    {
        return celsius * 9 / 5 + 32;
    }

    public static int TruncateToInt(double value)
    {
        return (int)value;
    }

    public static int DaysBetween(DateTime start, DateTime end)
    {
        TimeSpan difference = end - start;
        return difference.Days;
    }

    public static bool IsDigitOrLetter(char c)
    {
        return char.IsDigit(c) || char.IsLetter(c);
    }
}
