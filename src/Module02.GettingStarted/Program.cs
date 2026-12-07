// Module 2 - Getting Started with C# and .NET
//
// This is the "HelloFromCSharp" app from the first demo. It was created with the .NET CLI:
//
//     dotnet new console -n "FirstProgram"   -> create a new project from the console template
//     dotnet build                           -> compile the project into an assembly (.dll)
//     dotnet run                             -> build and execute the application
//
// Debugging (Visual Studio or VS Code with the C# Dev Kit):
//     F9  - toggle a breakpoint on the current line
//     F5  - start with the debugger attached; execution pauses at breakpoints
//     F10 - step over, F11 - step into, Shift+F11 - step out
// Try it: put a breakpoint on the line that builds `greeting` and inspect `name`.

Console.WriteLine("Hello, World!");
Console.WriteLine("Welcome to Bethany's Pie Shop HRM");

Console.Write("What is your name? ");
string? name = Console.ReadLine();

if (string.IsNullOrWhiteSpace(name))
{
    name = "future C# developer";
}

string greeting = "Hello, " + name + "! You just ran your first C# program.";
Console.WriteLine(greeting);
