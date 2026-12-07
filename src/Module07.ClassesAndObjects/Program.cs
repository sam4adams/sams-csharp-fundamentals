// Module 7 - Creating Your First Class and Objects
using CSharpFundamentals.Shared;
using Module07.ClassesAndObjects;

DemoRunner.Run("Module 7 - Classes and Objects", new (string, Action)[]
{
    ("Creating an object and using the dot operator", CreatingAnEmployee),
    ("Working with several objects", WorkingWithSeveralObjects),
    ("Default constructor and the class template", DefaultConstructor),
    ("Primary constructors (C# 12)", PrimaryConstructor),
}, args);

static void CreatingAnEmployee()
{
    Console.WriteLine("Creating an employee");
    Console.WriteLine("--------------------\n");

    // <type> <name> = new <class>(constructor arguments);
    Employee bethany = new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);

    bethany.DisplayEmployeeDetails();     // invoking a method

    bethany.PerformWork();
    bethany.PerformWork();
    bethany.PerformWork(5);
    bethany.PerformWork();

    double receivedWageBethany = bethany.ReceiveWage(true);   // returning a value from a method
    Console.WriteLine($"Wage paid (message from Program): {receivedWageBethany}");

    // Fields are public, so anyone can change them (module 11 fixes this with properties)
    bethany.firstName = "John";
    bethany.hourlyRate = 10;

    bethany.DisplayEmployeeDetails();
    bethany.PerformWork();
    bethany.PerformWork(12);
    bethany.PerformWork();
    bethany.ReceiveWage();
}

static void WorkingWithSeveralObjects()
{
    // Shorthand: new without the type, because the type is known on the left-hand side
    Employee bethany = new("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);
    Employee george = new("George", "Jones", "george@snowball.be", new DateTime(1984, 3, 28), 30);

    // Each object has its own copy of the fields
    bethany.PerformWork(4);
    george.DisplayEmployeeDetails();
    george.PerformWork();
    george.PerformWork();
    george.PerformWork(3);
    george.PerformWork();
    george.PerformWork(8);

    var receivedWageGeorge = george.ReceiveWage(true);
    var receivedWageBethany = bethany.ReceiveWage();
    Console.WriteLine($"George got {receivedWageGeorge}, Bethany got {receivedWageBethany}");

    // Using the constructor without an hourly rate (chained to rate 0)
    Employee mohammed = new("Mohammed", "Ali", "mohammed@snowball.be", new DateTime(1990, 6, 1));
    mohammed.PerformWork(10);
    mohammed.ReceiveWage();
}

static void DefaultConstructor()
{
    MyClass myObject = new MyClass();
    myObject.a = 5;
    myObject.b = "five";
    myObject.MyMethod();
    Console.WriteLine($"a = {myObject.a}, b = {myObject.b}");

    Pie pie = new Pie();   // the generated default constructor
    Console.WriteLine($"{pie.name} costs {pie.price}");

    //Employee nobody = new Employee();   // does not compile: Employee defines other constructors
}

static void PrimaryConstructor()
{
    Customer customer = new Customer("Gill", 45);
    customer.Introduce();
    Console.WriteLine($"Customer name field: {customer.Name}");
}
