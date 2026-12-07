namespace CSharpFundamentals.Exercises;

// Module 8 - Understanding Value Types and Reference Types

public enum PieType
{
    Apple,
    Cherry,
    Pumpkin,
    Pecan
}

public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    // TODO: return |X - other.X| + |Y - other.Y|  (hint: Math.Abs)
    public int ManhattanDistanceTo(Point other)
    {
        throw new NotImplementedException();
    }
}

public static class Module08_ValueAndReferenceTypes
{
    // TODO: swap the values of the two variables. Because they are passed with ref,
    // the caller will see the change.
    public static void Swap(ref int a, ref int b)
    {
        throw new NotImplementedException();
    }

    // TODO: return dividend / divisor and give back the remainder through the out parameter
    // Example: Divide(17, 5, out int r) -> returns 3, r is 2
    public static int Divide(int dividend, int divisor, out int remainder)
    {
        throw new NotImplementedException();
    }

    // TODO: use a StringBuilder: the first line is "Employee list", then one line per name.
    // Use AppendLine for every line (so every line, including the last, ends with a new line).
    public static string BuildEmployeeList(string[] names)
    {
        throw new NotImplementedException();
    }

    // TODO: Pumpkin and Pecan pies are seasonal, the others are not
    public static bool IsSeasonal(PieType pieType)
    {
        throw new NotImplementedException();
    }
}
