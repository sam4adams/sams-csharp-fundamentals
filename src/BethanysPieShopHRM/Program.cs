// Bethany's Pie Shop HRM - the final application of the course (modules 11-14)
//   Module 11: the HR classes (encapsulation, inheritance, polymorphism, interfaces)
//   Module 12: debugging (option 6) and unit tests (tests/BethanysPieShopHRM.Tests)
//   Module 13: saving and loading employees to/from a text file
//   Module 14: handling exceptions
using BethanysPieShopHRM;
using BethanysPieShopHRM.HR;

List<Employee> employees = new List<Employee>();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("***********************************");
Console.WriteLine("* Bethany's Pie Shop Employee App *");
Console.WriteLine("***********************************");
Console.ResetColor();

Utilities.CheckForExistingEmployeeFile();

string? userSelection;

do
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"Loaded {employees.Count} employee(s)\n\n");
    Console.ResetColor();

    Console.WriteLine("********************");
    Console.WriteLine("* Select an action *");
    Console.WriteLine("********************");

    Console.WriteLine("1: Register employee");
    Console.WriteLine("2: View all employees");
    Console.WriteLine("3: Save data");
    Console.WriteLine("4: Load data");
    Console.WriteLine("5: Load specific employee");
    Console.WriteLine("6: Register hours (debugging demo)");
    Console.WriteLine("9: Quit application");
    Console.Write("Your selection: ");

    userSelection = Console.ReadLine();

    switch (userSelection)
    {
        case "1":
            Utilities.RegisterEmployee(employees);
            break;
        case "2":
            Utilities.ViewAllEmployees(employees);
            break;
        case "3":
            Utilities.SaveEmployees(employees);
            break;
        case "4":
            Utilities.LoadEmployees(employees);
            break;
        case "5":
            Utilities.LoadEmployeeById(employees);
            break;
        case "6":
            RegisterHoursDemo();
            break;
        case "9":
        case null:   // end of input
            userSelection = "9";
            break;
        default:
            Console.WriteLine("Invalid selection. Please try again.");
            break;
    }
}
while (userSelection != "9");

Console.WriteLine("Thanks for using the application");

// Module 12, demo 1: put a breakpoint (F9) on the int.TryParse line, start debugging (F5),
// then step over (F10) / into (F11) and watch numberOfHours and the employee in the Locals window.
static void RegisterHoursDemo()
{
    Employee bethany = new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);

    Console.Write("How many hours do we need to register for Bethany? ");
    string? input = Console.ReadLine();
    int.TryParse(input, out int numberOfHours);

    bethany.DisplayEmployeeDetails();
    bethany.PerformWork();
    bethany.PerformWork(numberOfHours);
    Console.WriteLine($"Bethany has now worked {bethany.NumberOfHoursWorked} hour(s)");
    bethany.ReceiveWage();
}
