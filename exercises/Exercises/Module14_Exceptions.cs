namespace CSharpFundamentals.Exercises;

// Module 14 - Handling Exceptions
public static class Module14_Exceptions
{
    // TODO: use int.Parse inside a try block (not TryParse!).
    // Catch FormatException ("abc") and OverflowException ("99999999999") and return null for both.
    public static int? ParseAgeOrNull(string input)
    {
        throw new NotImplementedException();
    }

    // TODO: return the result of a / b as text. Catch DivideByZeroException and
    // return "Cannot divide by zero" instead.
    public static string SafeDivide(int a, int b)
    {
        throw new NotImplementedException();
    }

    // TODO: return the first line of the file ("" for an empty file).
    //   - catch FileNotFoundException: add "file not found" to the log and return ""
    //   - in a finally block, ALWAYS add "done" to the log
    public static string ReadFirstLine(string path, List<string> log)
    {
        throw new NotImplementedException();
    }
}
