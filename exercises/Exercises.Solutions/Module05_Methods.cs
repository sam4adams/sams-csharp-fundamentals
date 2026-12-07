namespace CSharpFundamentals.Exercises;

public static class Module05_Methods
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public static double CalculateYearlyWage(double monthlyWage, int numberOfMonths = 12, double bonus = 0)
    {
        return monthlyWage * numberOfMonths + bonus;
    }

    public static int Square(int x) => x * x;
}
