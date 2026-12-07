namespace Module03.CSharpSyntax;

internal static class Demos
{
    public static void BuildingBlocks()
    {
        // A statement is an action. Statements end with a semicolon.
        Console.WriteLine("Welcome to Bethany's Pie Shop HRM");

        //This is a single-line comment

        /*
            This is a multi-line comment.
            Identifiers start with a letter or underscore and can contain
            letters, digits and underscores.
        */
        string name2 = "valid identifier";
        string name_2 = "also valid";
        string _name = "valid as well";
        //string 2name = "invalid";   // does not compile: an identifier can't start with a digit

        Console.WriteLine(name2 + " / " + name_2 + " / " + _name);

        // A variable is created in a declaration statement: <type> <identifier>;
        int age;
        age = 25;                   // = is the assignment operator
        Console.WriteLine(age);

        // C# is case-sensitive: age and Age are two different variables
        int Age = 30;
        Console.WriteLine(Age);

        // Use descriptive names (camelCase for local variables)
        int ageOfEmployee = 42;
        Console.WriteLine(ageOfEmployee);

        // Keywords such as int, class, if, while, new, null, return... can't be used as identifiers
        //int class = 3;   // does not compile
    }

    public static void PrimitiveTypes()
    {
        int monthlyWage = 1234;
        int months = 12, bonus = 1000;     // several variables of the same type in one statement

        bool isActive = true;
        double rating = 99.25;
        float smallerPrecision = 3.5f;
        decimal salary = 2500.50m;         // decimal is the right choice for money
        char grade = 'A';
        byte level = 200;                  // 0..255
        //byte numberOfEmployees = 300;    // does not compile: 300 doesn't fit in a byte
        short temperature = -15;
        long population = 8_000_000_000;

        int hoursWorked;
        hoursWorked = 125;
        hoursWorked = 148;                 // a variable can get a new value of the same type

        //monthlyWage = true;              // does not compile: C# is type-safe

        int a = 2;
        int b = a + 3;                     // a + 3 is an expression that returns an int

        Console.WriteLine("monthlyWage: " + monthlyWage + ", months: " + months + ", bonus: " + bonus);
        Console.WriteLine("isActive: " + isActive + ", rating: " + rating + ", float: " + smallerPrecision);
        Console.WriteLine("salary: " + salary + ", grade: " + grade + ", level: " + level);
        Console.WriteLine("temperature: " + temperature + ", population: " + population);
        Console.WriteLine("hoursWorked: " + hoursWorked + ", b: " + b);
    }

    public static void Constants()
    {
        const decimal interestRate = 0.07m;
        //interestRate = 0.08m;   // does not compile: a const can never change

        decimal savings = 1000m;
        Console.WriteLine("Interest on " + savings + " is " + savings * interestRate);
    }

    public static void CreatingStrings()
    {
        string firstName = "Bethany";
        string lastName = "Smith";

        string s1 = "Hello world";
        string s2 = string.Empty;     // same as ""

        string s;
        s = firstName;

        Console.WriteLine(s1);
        Console.WriteLine("s2 is empty: " + (s2.Length == 0));
        Console.WriteLine(s + " " + lastName);
        // A string is stored as a list of char objects: the first char is index 0
        Console.WriteLine("First letter of the first name: " + firstName[0]);
    }

    public static void Operators()
    {
        int a, b, c;
        a = 3;
        b = 10;
        c = a++;              // c gets 3, then a becomes 4
        b = a + b * c;        // * before +: 4 + 10 * 3 = 34
        Console.WriteLine("a: " + a + ", b: " + b + ", c: " + c);

        double ratePerHour = 12.34;
        int numberOfHoursWorked = 165;
        int bonus = 1000;
        double currentMonthWage = ratePerHour * numberOfHoursWorked + bonus;
        Console.WriteLine("Current month wage: " + currentMonthWage);

        // Compound assignment operators
        int month = 3;
        month = month + 1;
        month += 1;
        ratePerHour += 3;
        Console.WriteLine("month: " + month + ", ratePerHour: " + ratePerHour);

        int numberOfEmployees = 15;
        numberOfEmployees--;
        Console.WriteLine("numberOfEmployees: " + numberOfEmployees);

        // Integer division drops the decimals, % gives the remainder
        Console.WriteLine("10 / 3 = " + (10 / 3) + ", 10 % 3 = " + (10 % 3) + ", 10.0 / 3 = " + (10.0 / 3));

        // Operators depend on the type: + concatenates strings
        string result1 = "a" + "b";
        //string result2 = "a" * "b";   // does not compile
        Console.WriteLine(result1);

        // Default values for types
        int defaultInt = default;
        bool defaultBool = default;
        double defaultDouble = default;
        char defaultChar = default;
        Console.WriteLine("Defaults -> int: " + defaultInt + ", bool: " + defaultBool + ", double: " + defaultDouble + ", char code: " + (int)defaultChar);
    }

    public static void MembersOfIntAndChar()
    {
        int intMaxValue = int.MaxValue;
        int intMinValue = int.MinValue;
        double doubleMaxValue = double.MaxValue;
        Console.WriteLine("int range: " + intMinValue + " .. " + intMaxValue);
        Console.WriteLine("double max: " + doubleMaxValue);

        char userSelection = 'a';
        char upperVersion = char.ToUpper(userSelection);
        bool isDigit = char.IsDigit(userSelection);
        bool isLetter = char.IsLetter(userSelection);
        bool isWhiteSpace = char.IsWhiteSpace(userSelection);
        bool isPunctuation = char.IsPunctuation('!');

        Console.WriteLine("Upper: " + upperVersion + ", digit: " + isDigit + ", letter: " + isLetter
            + ", whitespace: " + isWhiteSpace + ", '!' is punctuation: " + isPunctuation);
    }

    public static void DateAndTime()
    {
        DateTime hireDate = new DateTime(2022, 3, 28, 14, 30, 0);
        Console.WriteLine("Hire date: " + hireDate);

        DateTime exitDate = new DateTime(2025, 12, 11);
        //DateTime invalidDate = new DateTime(2025, 15, 11);   // compiles, but fails at runtime: month 15 doesn't exist

        DateTime startDate = hireDate.AddDays(15);
        Console.WriteLine("Start date: " + startDate);
        Console.WriteLine("Start day of week: " + startDate.DayOfWeek);
        Console.WriteLine("Exit date: " + exitDate.ToLongDateString());

        DateTime today = DateTime.Today;
        bool areWeInDst = DateTime.Now.IsDaylightSavingTime();
        Console.WriteLine("Today: " + today.ToShortDateString() + ", daylight saving time: " + areWeInDst);

        // A TimeSpan is a duration
        DateTime startHour = DateTime.Now;
        TimeSpan workTime = new TimeSpan(8, 35, 0);
        DateTime endHour = startHour.Add(workTime);
        Console.WriteLine("Work starts at " + startHour.ToShortTimeString() + " and ends at " + endHour.ToShortTimeString());

        TimeSpan employed = exitDate - hireDate;
        Console.WriteLine("Days employed: " + employed.Days);

        // DateOnly (since .NET 6) stores just a date, without a time
        DateOnly employeeStartDate = new DateOnly(2025, 3, 28);
        Console.WriteLine("DateOnly: " + employeeStartDate + ", two days later: " + employeeStartDate.AddDays(2));
    }

    public static void Conversions()
    {
        int a = 3;
        //a = "Hello world";   // does not compile: no conversion from string to int

        // Implicit conversion: always safe, no data can be lost
        int numberOfHoursWorked = 123456789;
        long veryLongMonth = numberOfHoursWorked;
        Console.WriteLine("int to long: " + veryLongMonth);

        // Explicit conversion (a cast): we tell the compiler we accept possible data loss
        double d = 123456789.75;
        int x = (int)d;
        Console.WriteLine("double " + d + " cast to int: " + x);

        long tooBig = 5_000_000_000;
        int truncated = (int)tooBig;   // might fail: the value doesn't fit and wraps around
        Console.WriteLine("long " + tooBig + " cast to int: " + truncated);

        // Helper: the Convert class
        int fromString = Convert.ToInt32("42");
        Console.WriteLine("Convert.ToInt32(\"42\") + a = " + (fromString + a));
    }

    public static void ImplicitTyping()
    {
        // Explicit typing
        int a = 123;
        bool b = true;
        double d = 11.0;

        // Implicit typing: the compiler infers the type from the value
        var a2 = 123;       // int
        var b2 = true;      // bool
        var d2 = 11.0;      // double
        var name = "Bethany";

        //var employeeAge;  // does not compile: var needs an initial value to infer the type

        Console.WriteLine(a + " " + b + " " + d);
        Console.WriteLine(a2.GetType() + ", " + b2.GetType() + ", " + d2.GetType() + ", " + name.GetType());
    }
}
