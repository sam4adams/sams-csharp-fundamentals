using System.Text;

namespace CSharpFundamentals.Exercises;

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

    public int ManhattanDistanceTo(Point other)
    {
        return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
    }
}

public static class Module08_ValueAndReferenceTypes
{
    public static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    public static int Divide(int dividend, int divisor, out int remainder)
    {
        remainder = dividend % divisor;
        return dividend / divisor;
    }

    public static string BuildEmployeeList(string[] names)
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendLine("Employee list");
        foreach (string name in names)
        {
            builder.AppendLine(name);
        }
        return builder.ToString();
    }

    public static bool IsSeasonal(PieType pieType)
    {
        return pieType == PieType.Pumpkin || pieType == PieType.Pecan;
    }
}
