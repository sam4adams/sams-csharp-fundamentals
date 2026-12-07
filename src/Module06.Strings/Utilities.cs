using System.Globalization;
using CSharpFundamentals.Shared;

namespace Module06.Strings;

internal class Utilities
{
    public static void UsingSimpleStrings()
    {
        string firstName = "Bethany";
        string lastName = "Smith";
        string s;
        s = firstName;

        var userName = "BethanyS";
        userName = userName.ToLower();
        Console.WriteLine($"{s} {lastName} has user name {userName}");

        userName = string.Empty;
        userName = "";   //identical to string.Empty
        Console.WriteLine($"User name is now empty: {userName.Length == 0}");
    }

    public static void ManipulatingStrings()
    {
        string firstName = "Bethany";
        string lastName = "  Smith ";

        // Common string members
        string myString = "Hello Bethany";
        int l = myString.Length;                    // length of the string
        string upper = myString.ToUpper();          // uppercase copy
        string lower = myString.ToLower();          // lowercase copy
        bool b = myString.Contains("Hello");        // does it contain "Hello"?
        string replaced = myString.Replace("a", "4");
        string sub = myString.Substring(1, 3);      // zero-based: start at index 1, take 3 chars
        Console.WriteLine($"Length: {l}, upper: {upper}, lower: {lower}, contains Hello: {b}");
        Console.WriteLine($"Replaced: {replaced}, substring(1, 3): {sub}");

        // Concatenation with +
        string fullName = firstName + " " + lastName.Trim();
        Console.WriteLine(fullName);

        // String.Concat
        string employeeIdentification = String.Concat(firstName, lastName.Trim());
        Console.WriteLine(employeeIdentification);

        string empId = firstName.ToLower() + "-" + lastName.Trim().ToLower();
        Console.WriteLine($"Employee id: {empId} ({empId.Length} characters)");

        if (fullName.Contains("beth") || fullName.Contains("Beth"))
        {
            Console.WriteLine("It's Bethany!");
        }

        // Less readable concatenation vs string.Format vs string interpolation
        int age = 34;
        string greeting1 = "Hello " + firstName + ", you are " + age + " years";
        string greeting2 = string.Format("Hello {0}, you are {1} years", firstName, age);
        string greeting3 = $"Hello {firstName}, you are {age} years";
        Console.WriteLine(greeting1);
        Console.WriteLine(greeting2);
        Console.WriteLine(greeting3);

        //combined with implicit typing
        var v = $"Hello, {firstName}!";
        Console.WriteLine(v);
    }

    public static void UsingEscapeCharacters()
    {
        string firstName = "Bethany";
        string lastName = "Smith";

        // Escape characters always start with a \ : \n new line, \t tab, \" quote, \\ backslash
        string displayName = $"Welcome!\n{firstName}\t{lastName}";
        Console.WriteLine(displayName);

        string marketingTagLine = "Baking the \"best pies\" ever";
        Console.WriteLine(marketingTagLine);

        string filePath = "C:\\data\\employeelist.xlsx";
        // Verbatim strings (@) treat \ as a normal character: easier for file paths
        string verbatimFilePath = @"C:\data\employeelist.xlsx";
        Console.WriteLine(filePath);
        Console.WriteLine(verbatimFilePath);
        Console.WriteLine($"Both paths are equal: {filePath == verbatimFilePath}");
    }

    public static void UsingStringEquality()
    {
        string name1 = "Bethany";
        string name2 = "BETHANY";

        Console.WriteLine("Are both names equal? " + (name1 == name2));
        Console.WriteLine("Is name equal to Bethany? " + (name1 == "Bethany"));
        Console.WriteLine("Is name equal to BETHANY? " + name2.Equals("BETHANY"));

        // Case-insensitive comparisons
        Console.WriteLine("Is lowercase name equal to bethany? " + (name1.ToLower() == "bethany"));
        Console.WriteLine("ToUpper comparison: " + (name1.ToUpper() == name2.ToUpper()));
        Console.WriteLine("Using StringComparison: " + name1.Equals(name2, StringComparison.OrdinalIgnoreCase));
    }

    public static void ParsingStrings()
    {
        string wage = ConsoleInput.AskString("Enter the wage", "1234.5");

        //double wageValue = double.Parse(wage);   // crashes when the text isn't a number

        // TryParse returns false instead of crashing (the out keyword is explained in module 8)
        if (double.TryParse(wage, out double wageValue))
            Console.WriteLine("Parsing success: " + wageValue);
        else
            Console.WriteLine("Parsing failed");

        bool active = bool.Parse("true");
        Console.WriteLine($"Parsed bool: {active}");

        if (bool.TryParse("not a bool", out bool b))
            Console.WriteLine($"The value is {b}");
        else
            Console.WriteLine("\"not a bool\" can't be parsed to a bool");

        // Dates are culture-sensitive. Here we parse with the invariant culture (month/day/year).
        string hireDateString = "12/24/2020";
        DateTime hireDate = DateTime.Parse(hireDateString, CultureInfo.InvariantCulture);
        Console.WriteLine("Parsed date: " + hireDate.ToLongDateString());
        //TryParse also exists for dates

        var cultureInfo = new CultureInfo("nl-BE");
        string birthDateString = "28 maart 1984";   //Dutch, spoken in Belgium
        if (DateTime.TryParse(birthDateString, cultureInfo, DateTimeStyles.None, out DateTime birthDate))
            Console.WriteLine("Birth date: " + birthDate.ToLongDateString());
        else
            Console.WriteLine("Could not parse the Dutch date on this machine");
    }
}
