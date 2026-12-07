// Module 10 - Using Arrays and Lists
using CSharpFundamentals.Shared;
using Module10.ArraysAndLists;

DemoRunner.Run("Module 10 - Arrays and Lists", new (string, Action)[]
{
    ("Creating an array, accessing elements, looping", CreatingArrays),
    ("Array size determined at runtime", RuntimeSizedArray),
    ("Working with an array of Employee objects", ArrayOfEmployees),
    ("Array methods: Sort, Reverse, CopyTo, Length", ArrayMethods),
    ("Working with List<int>", ListOfInts),
    ("Working with List<Employee>", ListOfEmployees),
}, args);

static Employee[] CreateEmployees() => new Employee[]
{
    new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25, EmployeeType.Manager),
    new Employee("George", "Jones", "george@snowball.be", new DateTime(1984, 3, 28), 30, EmployeeType.Research),
    new Employee("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30, EmployeeType.Manager),
    new Employee("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17, EmployeeType.Research),
    new Employee("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12), 10, EmployeeType.StoreManager),
    new Employee("Kate", "Greggs", "kate@snowball.be", new DateTime(1993, 8, 8), 10, EmployeeType.StoreManager),
    new Employee("Kim", "Jacobs", "kim@snowball.be", new DateTime(1975, 5, 14), 22, EmployeeType.StoreManager),
};

static void CreatingArrays()
{
    // Declaring an array variable: <type>[] name
    int[] allEmployeeIds = new int[4];           // 4 ints, all 0 (the default value)
    DateTime[] startDates = new DateTime[2];

    // Populating the array on creation
    int[] managerIds = new int[4] { 11, 44, 179, 161 };
    int[] supportStaffIds = new int[] { 11, 44 };   // size inferred
    int[] shortest = { 1, 2, 3 };                   // even shorter syntax
    //int[] wrongSize = new int[6] { 1, 2, 3, 4, 5 }; // does not compile: 6 elements expected

    // Arrays are zero-based
    allEmployeeIds[0] = 123;
    allEmployeeIds[2] = 33;
    int firstEmployeeId = allEmployeeIds[0];
    int secondEmployeeId = allEmployeeIds[1];
    //allEmployeeIds[7] = 33;   // compiles, but crashes at runtime: IndexOutOfRangeException

    Console.WriteLine($"First id: {firstEmployeeId}, second id: {secondEmployeeId}, first start date: {startDates[0]}");

    // Looping with for (index) and foreach (each element)
    for (int i = 0; i < managerIds.Length; i++)
    {
        Console.WriteLine($"Manager ID {i + 1}: \t{managerIds[i]}");
    }

    foreach (int id in supportStaffIds)
    {
        Console.WriteLine($"Support staff ID: {id}");
    }

    Console.WriteLine($"The shortest array has {shortest.Length} elements");
}

static void RuntimeSizedArray()
{
    // The size is fixed once created, but it can be decided at runtime
    int length = ConsoleInput.AskInt("How many employees IDs do you want to register?", 3);
    int[] employeeIds = new int[length];

    for (int i = 0; i < length; i++)
    {
        employeeIds[i] = ConsoleInput.AskInt("Enter the employee ID", 100 + i);
    }

    for (int i = 0; i < employeeIds.Length; i++)
    {
        Console.WriteLine($"ID {i + 1}: \t{employeeIds[i]}");
    }
}

static void ArrayOfEmployees()
{
    // Arrays are reference types; an Employee[] holds references to Employee objects
    Employee[] employees = new Employee[7];
    Employee[] source = CreateEmployees();
    for (int i = 0; i < source.Length; i++)
    {
        employees[i] = source[i];
    }

    Random random = new Random();
    foreach (var employee in employees)
    {
        employee.DisplayEmployeeDetails();
        var numberOfHoursWorked = random.Next(25);
        employee.PerformWork(numberOfHoursWorked);
        employee.ReceiveWage();
    }
}

static void ArrayMethods()
{
    int[] employeeIds = { 943, 55, 1, 78, 300 };

    Array.Sort(employeeIds);
    Console.WriteLine("After sorting: " + string.Join(", ", employeeIds));

    int[] employeeIdsCopy = new int[employeeIds.Length];
    employeeIds.CopyTo(employeeIdsCopy, 0);

    Array.Reverse(employeeIds);
    Console.WriteLine("After reversing original array: " + string.Join(", ", employeeIds));
    Console.WriteLine("Copy of array (not reversed): " + string.Join(", ", employeeIdsCopy));
    Console.WriteLine($"Length: {employeeIds.Length}");
}

static void ListOfInts()
{
    // Collections are more flexible than arrays: they grow when we add items
    List<int> employeeIds = new List<int>();
    employeeIds.Add(55);
    employeeIds.Add(1);
    employeeIds.Add(943);
    employeeIds.Add(78);
    employeeIds.Add(78);
    //employeeIds.Add("test");   // does not compile: lists are type-safe

    if (employeeIds.Contains(78))
    {
        Console.WriteLine("78 is found!");
    }

    employeeIds.Remove(1);       // removes the first occurrence of the value 1
    int selectedId = employeeIds[2];
    Console.WriteLine($"Item at index 2: {selectedId}");

    int currentAmountOfEmployees = employeeIds.Count;   // lists know their length
    Console.WriteLine($"Count: {currentAmountOfEmployees}, items: {string.Join(", ", employeeIds)}");

    int[] employeeIdsArray = employeeIds.ToArray();
    Console.WriteLine($"Converted to an array of length {employeeIdsArray.Length}");

    employeeIds.Clear();
    Console.WriteLine($"After Clear: {employeeIds.Count} items");
}

static void ListOfEmployees()
{
    Employee[] all = CreateEmployees();

    List<Employee> employees = new List<Employee>();
    employees.Add(all[1]);          // George
    employees.Insert(0, all[0]);    // Bethany goes in front
    for (int i = 2; i < all.Length; i++)
    {
        employees.Add(all[i]);
    }

    foreach (var employee in employees)
    {
        employee.DisplayEmployeeDetails();
    }

    Console.WriteLine($"\nThe list contains {employees.Count} employees");
}
