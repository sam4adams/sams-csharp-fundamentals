// Module 9 - Doing More with Classes and Custom Types
using CSharpFundamentals.Shared;
using Module09.MoreWithClasses.Accounting;   // the using directive makes types in a namespace available
using Module09.MoreWithClasses.HR;

DemoRunner.Run("Module 9 - Doing More with Classes and Custom Types", new (string, Action)[]
{
    ("Grouping classes in namespaces", Namespaces),
    ("Static data and static methods", StaticData),
    ("Working with null references", NullReferences),
    ("Nullable value types", NullableValueTypes),
    ("Garbage collection", GarbageCollection),
    ("Using a class library", ClassLibrary),
    ("Records: immutability and value-based equality", Records),
}, args);

static Employee CreateBethany() =>
    new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25, EmployeeType.Manager);

static void Namespaces()
{
    // Thanks to the using directives we can write Employee instead of the fully-qualified name
    Employee bethany = CreateBethany();
    Module09.MoreWithClasses.HR.Employee sameType = bethany;   // fully-qualified name also works

    Customer customer = new Customer { CustomerId = "C-001", Name = "Pie Lovers Inc." };
    Console.WriteLine($"{sameType.firstName} works in namespace {typeof(Employee).Namespace}");
    Console.WriteLine($"{customer.Name} lives in namespace {typeof(Customer).Namespace}");
}

static void StaticData()
{
    Employee bethany = CreateBethany();
    Employee george = new("George", "Jones", "george@snowball.be", new DateTime(1984, 3, 28), 30, EmployeeType.Research);

    #region First run
    bethany.PerformWork(7);
    bethany.ReceiveWage();
    george.PerformWork(12);
    george.ReceiveWage();
    #endregion

    // Change the static field through the class name: it changes for ALL employees
    Employee.taxRate = 0.02;   //woohoo, less money to pay
    Employee.DisplayTaxRate();

    #region Second run
    bethany.PerformWork(6);
    bethany.ReceiveWage();
    george.PerformWork(3);
    george.ReceiveWage();
    #endregion

    Employee.taxRate = 0.15;   // reset for the other demos
    Employee.DisplayTaxRate();
}

static void NullReferences()
{
    Employee? employee = null;   // the variable doesn't point to an object (yet)

    //employee.PerformWork();    // would compile with a warning, but crash: NullReferenceException

    if (employee == null)
    {
        Console.WriteLine("employee is null, so we create an object first");
        employee = CreateBethany();
    }
    employee.PerformWork();

    employee = null;             // the object is no longer referenced; the GC can clean it up
    employee?.PerformWork();     // ?. only calls the method when employee is not null
    Console.WriteLine("Nothing happened: employee was null");
}

static void NullableValueTypes()
{
    int? a = 10;
    int? b = null;

    if (a.HasValue)
    {
        Console.WriteLine($"a has a value: {a.Value}");
    }
    if (!b.HasValue)
    {
        Console.WriteLine("b doesn't have a value");
    }

    // hourlyRate is a double?: passing null makes the constructor fall back to 10
    Employee kevin = new Employee("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12), null, EmployeeType.StoreManager);
    Console.WriteLine($"Kevin's hourly rate: {kevin.hourlyRate}");
}

static void GarbageCollection()
{
    Console.WriteLine($"Memory in use before: {GC.GetTotalMemory(false) / 1024 / 1024} MB");

    List<Employee>? employees = new List<Employee>();
    for (int i = 0; i < 1_000_000; i++)
    {
        Employee randomEmployee = new Employee(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), new DateTime(1979, 1, 16), null, EmployeeType.StoreManager);
        employees.Add(randomEmployee);
    }
    Console.WriteLine($"Memory in use with 1,000,000 employees: {GC.GetTotalMemory(false) / 1024 / 1024} MB");

    employees.Clear();
    employees = null;   // nothing references the objects any more

    // The GC runs automatically; calling it yourself is rarely needed
    GC.Collect();
    Console.WriteLine($"Memory in use after GC.Collect(): {GC.GetTotalMemory(true) / 1024 / 1024} MB");
}

static void ClassLibrary()
{
    Employee bethany = CreateBethany();
    bethany.PerformWork(40);
    bethany.ReceiveWage(false);

    double calculatedWage = bethany.CalculateWage();
    Console.WriteLine($"The estimated wage is {calculatedWage}.");
}

static void Records()
{
    Account newAccount = new("123-456");   // arguments are required
    Console.WriteLine(newAccount);         // records get a readable ToString()
    //newAccount.AccountNumber = "999";    // does not compile: positional records are immutable

    // Classes use memory-based equality
    Customer customer1 = new Customer { Name = "Bethany" };
    Customer customer2 = new Customer { Name = "Bethany" };
    Console.WriteLine($"Two Customer objects with the same data are equal: {customer1 == customer2}");   // False

    // Records use value-based equality
    EmployeeRecord emp1 = new EmployeeRecord("Bethany", "Smith");
    EmployeeRecord emp2 = new EmployeeRecord("Bethany", "Smith");
    Console.WriteLine($"Two EmployeeRecords with the same data are equal: {emp1 == emp2}");               // True
}
