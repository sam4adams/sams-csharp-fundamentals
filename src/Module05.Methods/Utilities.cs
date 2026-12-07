namespace Module05.Methods;

// The "helper file" from the course: methods are moved out of Program.cs into their own class.
internal class Utilities
{
    // Class scope: this field is visible to every method in the class
    private static double bonusPercentage = 0.04;

    // ------------------------------------------------------------------
    // Creating a method: <access modifier> <return type> Name(parameters)
    // ------------------------------------------------------------------

    public static int AddTwoNumbers(int a, int b)
    {
        return a + b;
    }

    // A method without a return value uses void
    public static void DisplaySum(int a, int b)
    {
        int sum = a + b;
        Console.WriteLine("The sum is " + sum);
    }

    public static int CalculateYearlyWage(int monthlyWage, int numberOfMonthsWorked)
    {
        // A value must be returned on every possible execution path
        if (numberOfMonthsWorked == 12)//let's add a bonus month
            return monthlyWage * (numberOfMonthsWorked + 1);

        return monthlyWage * numberOfMonthsWorked;
    }

    public static void CreatingMethods()
    {
        Console.WriteLine("Before DisplaySum");
        DisplaySum(3, 5);           // 3 and 5 are the arguments
        Console.WriteLine("After DisplaySum");

        int p1 = 3;
        int p2 = 52;
        DisplaySum(p1, p2);

        int result = AddTwoNumbers(55, 44);  // capture the return value
        Console.WriteLine("AddTwoNumbers(55, 44) returned " + result);

        int amount = 1234;
        int months = 12;
        int yearlyWage = CalculateYearlyWage(amount, months);
        Console.WriteLine($"Yearly wage: {yearlyWage}");
    }

    // ------------------------------------------------------------------
    // Overloading: same name, different number or types of parameters
    // ------------------------------------------------------------------

    public static int CalculateYearlyWage(int monthlyWage, int numberOfMonthsWorked, int bonus)
    {
        Console.WriteLine($"The yearly wage is: {monthlyWage * numberOfMonthsWorked + bonus}");
        return monthlyWage * numberOfMonthsWorked + bonus;
    }

    public static double CalculateYearlyWage(double monthlyWage, double numberOfMonthsWorked, double bonus)
    {
        Console.WriteLine($"The yearly wage is: {monthlyWage * numberOfMonthsWorked + bonus}");
        return monthlyWage * numberOfMonthsWorked + bonus;
    }

    public static void UsingOverloading()
    {
        int yearlyWage = CalculateYearlyWage(1234, 12);                 // (int, int)
        int yearlyWageWithBonus = CalculateYearlyWage(1234, 12, 1000);  // (int, int, int)
        double yearlyWageDouble = CalculateYearlyWage(1500.0, 12, 1000); // (double, double, double)

        Console.WriteLine($"Without bonus: {yearlyWage}, with bonus: {yearlyWageWithBonus}, double version: {yearlyWageDouble}");
    }

    // ------------------------------------------------------------------
    // Scope
    // ------------------------------------------------------------------

    public static double SomeMethod()
    {
        double value = 0.04;   // local scope: only exists inside SomeMethod
        return value;
    }

    public static double AnotherMethod()
    {
        //return value;        // does not compile: value is not in scope here
        return bonusPercentage / 2;   // class-level field is in scope
    }

    public static void UsingScope()
    {
        Console.WriteLine($"Local value from SomeMethod: {SomeMethod()}");
        Console.WriteLine($"Class-level field used by AnotherMethod: {AnotherMethod()}");

        for (int i = 0; i < 2; i++)
        {
            int insideLoop = i * 10;   // only exists inside this block
            Console.WriteLine($"insideLoop: {insideLoop}");
        }
        //Console.WriteLine(insideLoop);   // does not compile
    }

    // ------------------------------------------------------------------
    // Optional parameters, named arguments, expression-bodied syntax
    // ------------------------------------------------------------------

    public static int CalculateYearlyWageWithOptional(int monthlyWage, int numberOfMonthsWorked, int bonus = 0)
    {
        Console.WriteLine($"The yearly wage is: {monthlyWage * numberOfMonthsWorked + bonus}");
        return monthlyWage * numberOfMonthsWorked + bonus;
    }

    public static void UsingOptionalParameters()
    {
        int monthlyWage1 = 1234;
        int months1 = 12;

        int yearlyWageForEmployee1 = CalculateYearlyWageWithOptional(monthlyWage1, months1);      // bonus = 0
        int yearlyWageForEmployee2 = CalculateYearlyWageWithOptional(monthlyWage1, months1, 500); // bonus = 500
        Console.WriteLine($"Yearly wage for employee 1 (Bethany): {yearlyWageForEmployee1}");
        Console.WriteLine($"Yearly wage for employee 2 (George): {yearlyWageForEmployee2}");
    }

    public static int CalculateYearlyWageWithNamed(int monthlyWage, int numberOfMonthsWorked, int bonus)
    {
        Console.WriteLine($"The yearly wage is: {monthlyWage * numberOfMonthsWorked + bonus}");
        return monthlyWage * numberOfMonthsWorked + bonus;
    }

    public static void UsingNamedArguments()
    {
        int amount = 1234;
        int months = 12;
        int bonus = 500;

        // With named arguments the order doesn't matter
        int yearlyWageForEmployee1 = CalculateYearlyWageWithNamed(bonus: bonus, numberOfMonthsWorked: months, monthlyWage: amount);
        Console.WriteLine($"Yearly wage for employee 1 (Bethany): {yearlyWageForEmployee1}");
    }

    public static int CalculateYearlyWageExpressionBodied(int monthlyWage, int numberOfMonthsWorked, int bonus) => monthlyWage * numberOfMonthsWorked + bonus;

    public static void UsingExpressionBodiedSyntax()
    {
        int amount = 1234;
        int months = 12;
        int bonus = 500;

        int yearlyWageForEmployee1 = CalculateYearlyWageExpressionBodied(amount, months, bonus);
        Console.WriteLine($"Yearly wage for employee 1 (Bethany): {yearlyWageForEmployee1}");
    }
}
