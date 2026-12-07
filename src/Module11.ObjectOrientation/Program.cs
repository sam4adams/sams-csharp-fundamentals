// Module 11 - Understanding the Fundamentals of Object-orientation
// The four pillars: encapsulation, abstraction, inheritance and polymorphism.
using CSharpFundamentals.Shared;
using Module11.ObjectOrientation.HR;

DemoRunner.Run("Module 11 - Object-orientation", new (string, Action)[]
{
    ("Encapsulation with properties", Encapsulation),
    ("Inheritance: base and derived classes", Inheritance),
    ("The is-a relation: using the base type", IsARelation),
    ("Composition: an Employee has an Address", Composition),
    ("Polymorphism with virtual and override", Polymorphism),
    ("Interfaces", Interfaces),
}, args);

static void Encapsulation()
{
    Employee bethany = new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);

    bethany.DisplayEmployeeDetails();
    bethany.PerformWork(8);
    bethany.PerformWork();
    bethany.PerformWork(3);
    bethany.ReceiveWage();

    //bethany.firstName = "John";   // does not compile: the field is private now
    bethany.FirstName = "John";     // the property's set accessor runs
    string name = bethany.FirstName; // the property's get accessor runs
    Console.WriteLine($"Name via property: {name}");

    //bethany.Wage = 300;           // does not compile: the setter is private

    bethany.HourlyRate = -5;        // the property protects the data
    Console.WriteLine($"Hourly rate after trying to set -5: {bethany.HourlyRate}");
}

static void Inheritance()
{
    Employee bethany = new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);
    Manager mary = new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30);
    JuniorResearcher bobJunior = new JuniorResearcher("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17);
    Developer devon = new Developer("Devon", "Code", "devon@snowball.be", new DateTime(1992, 4, 2), 35) { CurrentProject = "Pie ordering website" };

    bethany.PerformWork(5);
    bethany.ReceiveWage();

    // Members inherited from Employee
    mary.DisplayEmployeeDetails();
    mary.PerformWork(11);
    mary.ReceiveWage();

    // Members only the derived classes have
    mary.AttendManagementMeeting();
    bobJunior.ResearchNewPieTastes(5);
    bobJunior.ResearchNewPieTastes(5);
    Console.WriteLine($"{devon.FirstName} works on {devon.CurrentProject}");
}

static void IsARelation()
{
    // A Manager IS-AN Employee, so an Employee variable can point to a Manager object
    Employee mary = new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30);
    Researcher bobJunior = new JuniorResearcher("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17);

    mary.PerformWork();           // calls PerformWork() on the base Employee class
    //mary.AttendManagementMeeting();   // does not compile: the variable's type is Employee
    bobJunior.ResearchNewPieTastes(5);  // defined on Researcher, so this works
    bobJunior.ReceiveWage();

    Console.WriteLine($"mary is an Employee: {mary is Employee}, mary is a Manager: {mary is Manager}");
}

static void Composition()
{
    Employee jake = new Employee("Jake", "Nicols", "jake@snowball.be", new DateTime(1995, 8, 16), 25, "New street", "123", "123456", "Pie Ville");
    Console.WriteLine($"{jake.FirstName} lives on {jake.Address?.Street}");

    Address newAddress = new Address("Another street", "444", "999999", "Donut town");
    jake.Address = newAddress;
    Console.WriteLine($"{jake.FirstName} moved to {jake.Address.Street} in {jake.Address.City}");
}

static void Polymorphism()
{
    // An array/list of Employee references pointing to different kinds of objects
    List<Employee> employees = new List<Employee>
    {
        new StoreManager("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25),
        new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30),
        new JuniorResearcher("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17),
        new StoreManager("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12), 10),
    };

    foreach (var employee in employees)
    {
        employee.PerformWork(6);
        employee.GiveBonus();      // the most specific version runs: Manager's override for Mary
        employee.ReceiveWage();
    }
}

static void Interfaces()
{
    //IEmployee testEmployee = new IEmployee();   // does not compile: interfaces can't be instantiated

    IEmployee bethany = new StoreManager("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);
    IEmployee mary = new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30);
    JuniorResearcher bobJunior = new JuniorResearcher("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17);
    IEmployee kevin = new StoreManager("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12), 10);
    IEmployee kate = new StoreManager("Kate", "Greggs", "kate@snowball.be", new DateTime(1993, 8, 8), 10);

    List<IEmployee> employees = new List<IEmployee>();
    employees.Add(bethany);
    employees.Add(mary);
    employees.Add(bobJunior);
    employees.Add(kevin);
    employees.Add(kate);

    foreach (var employee in employees)
    {
        employee.PerformWork();
        employee.ReceiveWage();
        employee.DisplayEmployeeDetails();
        employee.GiveBonus();
        employee.GiveCompliment();
        //employee.AttendManagementMeeting();   // not part of the IEmployee contract
    }
}
