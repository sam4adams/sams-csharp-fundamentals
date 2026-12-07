namespace CSharpFundamentals.Exercises;

public static class Module14_Exceptions
{
    public static int? ParseAgeOrNull(string input)
    {
        try
        {
            return int.Parse(input);
        }
        catch (FormatException)
        {
            return null;
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    public static string SafeDivide(int a, int b)
    {
        try
        {
            int result = a / b;
            return result.ToString();
        }
        catch (DivideByZeroException)
        {
            return "Cannot divide by zero";
        }
    }

    public static string ReadFirstLine(string path, List<string> log)
    {
        try
        {
            string[] lines = File.ReadAllLines(path);
            return lines.Length > 0 ? lines[0] : string.Empty;
        }
        catch (FileNotFoundException)
        {
            log.Add("file not found");
            return string.Empty;
        }
        finally
        {
            log.Add("done");
        }
    }
}
