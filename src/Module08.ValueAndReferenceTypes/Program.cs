// Module 8 - Understanding Value Types and Reference Types
using CSharpFundamentals.Shared;
using Module08.ValueAndReferenceTypes;

DemoRunner.Run("Module 8 - Value Types and Reference Types", new (string, Action)[]
{
    ("Value types are copied", ValueTypes),
    ("Classes are reference types", ReferenceTypes),
    ("Passing parameters by value and by reference (ref)", PassingParameters),
    ("Using the out keyword", UsingOut),
    ("String immutability and the StringBuilder", StringsAndStringBuilder),
    ("Using an existing .NET type (JSON serialization)", UsingCustomType),
    ("Creating and using an enumeration", Enumerations),
    ("Creating and using a struct", Structs),
}, args);

static Employee CreateBethany() =>
    new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25, EmployeeType.Manager);

static void ValueTypes()
{
    // Value types (int, double, bool, char, structs, enums) live on the stack: the VALUE is copied
    int a = 42;
    int aCopy = a;
    Console.WriteLine($"Value of a: {a} and value of copy of a: {aCopy}");
    aCopy = 100;
    Console.WriteLine($"Value of a: {a} and value of copy of a: {aCopy}");
}

static void ReferenceTypes()
{
    // Reference types (classes) live on the heap: the variable holds a REFERENCE to the object
    Employee bethany = CreateBethany();
    Employee testEmployee = bethany;    // copies the reference, not the object
    testEmployee.firstName = "Gill";

    testEmployee.DisplayEmployeeDetails();
    bethany.DisplayEmployeeDetails();   // also Gill: both variables point to the same object
}

static void PassingParameters()
{
    Employee bethany = CreateBethany();
    bethany.PerformWork(25);

    // By value: minimumBonus stays 100
    int minimumBonus = 100;
    int receivedBonus = bethany.CalculateBonus(minimumBonus);
    Console.WriteLine($"The minimum bonus is {minimumBonus} and {bethany.firstName} has received a bonus of {receivedBonus}");

    // By reference: the method changes bonusTax for us
    int bonusTax = 0;
    receivedBonus = bethany.CalculateBonusAndBonusTaxWithRef(minimumBonus, ref bonusTax);
    Console.WriteLine($"The minimum bonus is {minimumBonus}, the bonus tax is {bonusTax} and {bethany.firstName} has received a bonus of {receivedBonus}");

    // A small example of ref with value types
    int a = 33;
    int b = 44;
    int sum = AddTwoNumbers(a, ref b);
    Console.WriteLine($"Sum: {sum}, a is still {a}, b was changed to {b}");
}

static int AddTwoNumbers(int a, ref int b)
{
    b += 10;
    return a + b;
}

static void UsingOut()
{
    Employee bethany = CreateBethany();
    bethany.PerformWork(25);

    int minimumBonus = 100;
    int bonusTax;   // no need to initialize: the method must assign it
    int receivedBonus = bethany.CalculateBonusAndBonusTax(minimumBonus, out bonusTax);
    Console.WriteLine($"The minimum bonus is {minimumBonus}, the bonus tax is {bonusTax} and {bethany.firstName} has received a bonus of {receivedBonus}");

    // The same pattern is used by TryParse (module 6)
    if (int.TryParse("123", out int parsed))
    {
        Console.WriteLine($"TryParse gave us {parsed} through an out parameter");
    }
}

static void StringsAndStringBuilder()
{
    // Strings are reference types, but they are IMMUTABLE: every change creates a new string
    string name = "Bethany";
    string anotherName = name;
    name += " Smith";

    Console.WriteLine("Name: " + name);
    Console.WriteLine("Another name: " + anotherName);   // still "Bethany"

    // Many concatenations in a loop create many temporary strings (memory use!)
    string indexes = string.Empty;
    for (int i = 0; i < 2500; i++)
    {
        indexes += i.ToString();
    }
    Console.WriteLine($"Concatenated string length: {indexes.Length}");

    // StringBuilder modifies one buffer instead
    StringBuilder builder = new StringBuilder();
    builder.Append("Last name: ");
    builder.AppendLine("Smith");
    builder.Append("First name: ");
    builder.Append("Bethany");
    string result = builder.ToString();
    Console.WriteLine(result);

    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine("Employee list");
    stringBuilder.AppendLine("Bethany Smith");
    stringBuilder.AppendLine("George Jones");
    stringBuilder.AppendLine("Gill Cleeren");
    string list = stringBuilder.ToString();
    Console.WriteLine(list);
}

static void UsingCustomType()
{
    // .NET contains many types we can reuse: List<T>, File, Directory, HttpClient, JsonSerializer...
    Employee bethany = CreateBethany();
    string json = bethany.ConvertToJson();
    Console.WriteLine(json);

    // FileInfo lives in System.IO (brought in through implicit usings)
    FileInfo fileInfo = new FileInfo(@"C:\data\MyFile.txt");
    Console.WriteLine($"FileInfo for {fileInfo.Name} (exists: {fileInfo.Exists})");
}

static void Enumerations()
{
    Console.WriteLine(EmployeeType.Sales);
    Console.WriteLine($"Underlying value of {EmployeeType.StoreManager}: {(int)EmployeeType.StoreManager}");

    Employee bethany = CreateBethany();   // a Manager
    Employee george = new("George", "Jones", "george@snowball.be", new DateTime(1984, 3, 28), 30, EmployeeType.Research);

    bethany.PerformWork(10);
    bethany.ReceiveWage();   // managers get 25% extra
    george.PerformWork(10);
    george.ReceiveWage();

    // The chained constructor defaults to StoreManager
    Employee kevin = new("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12));
    kevin.DisplayEmployeeDetails();
}

static void Structs()
{
    WorkTask task;
    task.description = "Bake delicious pies";
    task.hours = 3;
    task.PerformWorkTask();

    // Structs are value types: the copy is independent
    WorkTask copy = task;
    copy.description = "Clean the kitchen";
    task.PerformWorkTask();
    copy.PerformWorkTask();
}
