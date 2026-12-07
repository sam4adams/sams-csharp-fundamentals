namespace CSharpFundamentals.Shared;

/// <summary>
/// Small menu used by every module project so each demo from the slides can be run on its own.
///   dotnet run --project src/Module03.CSharpSyntax          -> interactive menu
///   dotnet run --project src/Module03.CSharpSyntax -- 4     -> run demo 4 only
///   dotnet run --project src/Module03.CSharpSyntax -- all   -> run every demo
/// </summary>
internal static class DemoRunner
{
    public static void Run(string title, (string Title, Action Run)[] demos, string[] args)
    {
        if (args.Length > 0)
        {
            RunSelection(args[0], demos);
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
            for (int i = 0; i < demos.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. {demos[i].Title}");
            }
            Console.WriteLine(" a. Run all demos");
            Console.WriteLine(" 0. Exit");
            Console.Write("Choose a demo: ");

            string? choice = Console.ReadLine();
            if (choice == null || choice.Trim() == "0")
            {
                return;
            }

            RunSelection(choice.Trim(), demos);
        }
    }

    private static void RunSelection(string selection, (string Title, Action Run)[] demos)
    {
        if (selection.Equals("all", StringComparison.OrdinalIgnoreCase) || selection.Equals("a", StringComparison.OrdinalIgnoreCase))
        {
            for (int i = 0; i < demos.Length; i++)
            {
                RunDemo(i + 1, demos[i]);
            }
        }
        else if (int.TryParse(selection, out int number) && number >= 1 && number <= demos.Length)
        {
            RunDemo(number, demos[number - 1]);
        }
        else
        {
            Console.WriteLine($"Unknown demo '{selection}'. Use a number from 1 to {demos.Length} or 'all'.");
        }
    }

    private static void RunDemo(int number, (string Title, Action Run) demo)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== Demo {number}: {demo.Title} ===");
        Console.ResetColor();
        demo.Run();
    }
}
