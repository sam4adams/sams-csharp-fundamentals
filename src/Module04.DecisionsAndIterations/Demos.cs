using CSharpFundamentals.Shared;

namespace Module04.DecisionsAndIterations;

internal static class Demos
{
    public static void BooleanOperators()
    {
        bool c = true;
        Console.WriteLine(c);   // writes True

        int age = 23;

        // Relational operators: ==, !=, >, <, >=, <=
        bool a = age == 23;
        Console.WriteLine("Age is 23: " + a);

        bool b = age > 23;
        Console.WriteLine("Age is greater than 23: " + b);

        bool notZero = age != 0;
        Console.WriteLine("Age is not 0: " + notZero);

        // && is true only if both expressions are true
        bool validAge = (age >= 18) && (age <= 65);
        Console.WriteLine("Age is between 18 and 65: " + validAge);

        int age1 = 16;
        int age2 = 64;
        bool d = (age1 >= 18) && (age2 <= 65);
        Console.WriteLine("Age1 is greater than 18 AND age2 is less than 65: " + d);

        // || is true if any of the expressions is true, false only if both are false
        bool e = (age1 >= 18) || (age2 <= 65);
        Console.WriteLine("Age1 is greater than 18 OR age2 is less than 65: " + e);

        // ! negates a Boolean value
        Console.WriteLine("NOT validAge: " + !validAge);
    }

    public static void IfStatements()
    {
        // The course uses: int age = int.Parse(Console.ReadLine());
        int age = ConsoleInput.AskInt("Enter the age of the new candidate", 16);

        if (age < 18)
            Console.WriteLine("Too young to apply");
        else
            Console.WriteLine("Great, you can now start with the application!");

        // Without braces only ONE statement belongs to the if. This does not compile:
        //if (age < 18)
        //    Console.WriteLine("Too young to apply.");
        //    Console.WriteLine("Send email to candidate.");
        //else
        //    Console.WriteLine("Great, you can now start with your application!");

        // With braces, several statements form one block
        if (age < 18)
        {
            Console.WriteLine("Too young to apply");
            Console.WriteLine("Send email to candidate.");
        }
        else
        {
            Console.WriteLine("Great, you can now start with the application!");
        }

        //if (age = 100) { }   // does not compile: = assigns, == compares
    }

    public static void ElseIf()
    {
        int age = ConsoleInput.AskInt("Enter the age of the new candidate", 70);

        if (age < 18)
        {
            Console.WriteLine("Too young to apply");
            Console.WriteLine("Send email to candidate.");
        }
        else if (age > 65)
        {
            Console.WriteLine("Sorry, the selected age is too old");
            Console.WriteLine("Send email to candidate.");
        }
        else
        {
            Console.WriteLine("Great, you can continue!");
        }

        DateTime today = DateTime.Now;
        bool endOfMonthPaymentStarted = false;

        if (today.Day == 20)
        {
            Console.WriteLine("Please start end-of-month employee payments");
        }
        else if (today.Day >= 25 && !endOfMonthPaymentStarted)
        {
            Console.WriteLine("Payments will be late!");
        }
        //else isn't required!
        Console.WriteLine("Payment check done for day " + today.Day);
    }

    public static void SwitchOnAge()
    {
        int age = ConsoleInput.AskInt("Enter the age of the new candidate", 42);

        // Case labels use a pattern: a constant (42) or relational (< 18).
        // The first matching case runs (top to bottom); default is always evaluated last.
        switch (age)
        {
            case < 18:
                Console.WriteLine("Too young to apply");
                break;
            case > 65:
                Console.WriteLine("Sorry, the selected age is too old");
                break;
            case 42:
                Console.WriteLine("Wow, exactly what we are looking for");
                break;
            default:
                Console.WriteLine("Great, you can continue!");
                break;
        }

        // Several case labels can share the same code
        switch (age)
        {
            case < 18:
            case > 65:
                Console.WriteLine("Sorry, your age is not within the range we are looking for");
                break;
            default:
                Console.WriteLine("Your age is within the range we are looking for");
                break;
        }
    }

    public static void SwitchMenu()
    {
        Console.WriteLine("Choose the action you want to do: ");
        Console.WriteLine("1. Add employee");
        Console.WriteLine("2. Update employee");
        Console.WriteLine("3. Delete employee");
        string selectedAction = ConsoleInput.AskString("Your choice", "2");

        switch (selectedAction)
        {
            case "1":
                Console.WriteLine("Adding new employee...");
                break;
            case "2":
                Console.WriteLine("Updating employee...");
                break;
            case "3":
                Console.WriteLine("Deleting employee...");
                break;
            default:
                Console.WriteLine("Invalid input");
                break;
        }
    }

    public static void WhileLoops()
    {
        // The condition is tested before the loop body runs
        int max = ConsoleInput.AskInt("Enter a value", 5);
        int i = 0;

        while (i < max)
        {
            Console.WriteLine(i);
            i++;
        }

        // Counting down
        int countdown = 3;
        while (countdown > 0)
        {
            Console.WriteLine("Countdown: " + countdown);
            countdown--;
        }

        // A nested loop
        int row = 0;
        int column = 0;
        while (row < 3)
        {
            while (column < 3)
            {
                Console.WriteLine("row: " + row + "   column: " + column);
                column++;
            }
            column = 0;
            row++;
        }

        // Careful, this is an infinite loop (the condition never becomes false):
        //while (true)
        //{
        //    Console.WriteLine(DateTime.Now);
        //}
    }

    public static void WhileMenu()
    {
        string selectedAction = ShowMenuAndRead();

        while (selectedAction != "99")
        {
            HandleAction(selectedAction);
            selectedAction = ShowMenuAndRead();
        }

        Console.WriteLine("Closing application");
    }

    public static void DoWhile()
    {
        // The same menu, but now the body runs before the condition is checked
        string selectedAction;
        do
        {
            selectedAction = ShowMenuAndRead();
            HandleAction(selectedAction);
        } while (selectedAction != "99");

        Console.WriteLine("Closing application");

        // A do-while always runs at least once: this prints 10
        int i = 10;
        do
        {
            Console.WriteLine(i);
            i++;
        } while (i < 10);
    }

    public static void ForLoops()
    {
        // for (initialization; condition; iterator)
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum = sum + i;
        }
        Console.WriteLine("Sum of 0..9: " + sum);

        // Several variables in one for loop
        for (int i = 0, j = 10; i < 10 && j > 0; i += 3, j -= 3)
        {
            Console.WriteLine("i: " + i + "   j: " + j);
        }
    }

    public static void BreakAndContinue()
    {
        int max = ConsoleInput.AskInt("Enter a value", 20);

        for (int i = 0; i < max; i++)
        {
            if (i == 15)
            {
                Console.WriteLine("Bingo! " + i + " was found!");
                continue;   // skip the rest of this iteration
                //break;    // try this instead: leaves the loop completely
            }
            Console.WriteLine(i);
        }
    }

    private static string ShowMenuAndRead()
    {
        Console.WriteLine("Choose the action you want to do: ");
        Console.WriteLine("1. Add employee");
        Console.WriteLine("2. Update employee");
        Console.WriteLine("3. Delete employee");
        Console.WriteLine("99. Exit application");
        return ConsoleInput.AskString("Your choice", "99");
    }

    private static void HandleAction(string selectedAction)
    {
        switch (selectedAction)
        {
            case "1":
                Console.WriteLine("Adding new employee...");
                break;
            case "2":
                Console.WriteLine("Updating employee...");
                break;
            case "3":
                Console.WriteLine("Deleting employee...");
                break;
            case "99":
                break;
            default:
                Console.WriteLine("Invalid input");
                break;
        }
    }
}
