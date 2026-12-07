namespace CSharpFundamentals.Exercises;

public static class Module04_DecisionsAndIterations
{
    public static string GetApplicationResult(int age)
    {
        switch (age)
        {
            case < 18:
                return "Too young";
            case > 65:
                return "Too old";
            case 42:
                return "Perfect";
            default:
                return "Welcome";
        }
    }

    public static int SumUpTo(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }
        return sum;
    }

    public static string FizzBuzz(int number)
    {
        if (number % 3 == 0 && number % 5 == 0)
            return "FizzBuzz";
        else if (number % 3 == 0)
            return "Fizz";
        else if (number % 5 == 0)
            return "Buzz";
        else
            return number.ToString();
    }

    public static int CountDigits(int number)
    {
        if (number < 0)
            number = -number;

        int digits = 0;
        do
        {
            digits++;
            number /= 10;
        } while (number > 0);

        return digits;
    }
}
