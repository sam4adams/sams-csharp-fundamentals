using System.Globalization;
using System.Text;
using BethanysPieShopHRM.HR;

namespace BethanysPieShopHRM;

public static class Utilities
{
    // Module 13: where the employee file lives. The course uses D:\data\BethanysPieShopHRM\;
    // here we use the user's local app data folder so it works on any machine.
    public static string DataDirectory { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BethanysPieShopHRM");

    private const string fileName = "employees.txt";

    public static string DataFilePath => Path.Combine(DataDirectory, fileName);

    public static void RegisterEmployee(List<Employee> employees)
    {
        Console.WriteLine("Creating an employee");

        Console.WriteLine("What type of employee do you want to register?");
        Console.WriteLine("1. Employee\n2. Manager\n3. Store manager\n4. Researcher\n5. Junior researcher");
        Console.Write("Your selection: ");
        string? employeeType = Console.ReadLine();

        if (employeeType != "1" && employeeType != "2" && employeeType != "3"
            && employeeType != "4" && employeeType != "5")
        {
            Console.WriteLine("Invalid selection!");
            return;
        }

        Console.Write("Enter the first name: ");
        string firstName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter the last name: ");
        string lastName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter the email: ");
        string email = Console.ReadLine() ?? string.Empty;

        try
        {
            Console.Write("Enter the birth day (yyyy-mm-dd): ");
            DateTime birthDay = DateTime.Parse(Console.ReadLine() ?? string.Empty, CultureInfo.InvariantCulture);

            Console.Write("Enter the hourly rate: ");
            double rate = double.Parse(Console.ReadLine() ?? string.Empty, CultureInfo.InvariantCulture);

            employees.Add(CreateEmployee(employeeType, firstName, lastName, email, birthDay, rate));
            Console.WriteLine("Employee created!\n\n");
        }
        catch (FormatException fex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"That input was not in the correct format: {fex.Message}\n\n");
            Console.ResetColor();
        }
    }

    public static void CheckForExistingEmployeeFile()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        bool existingFileFound = File.Exists(DataFilePath);
        if (existingFileFound)
        {
            Console.WriteLine($"An existing file with Employee data is found: {DataFilePath}");
        }
        else
        {
            // Create the directory already
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            Console.WriteLine($"Directory is ready for saving files: {DataDirectory}");
        }

        Console.ResetColor();
    }

    public static void ViewAllEmployees(List<Employee> employees)
    {
        for (int i = 0; i < employees.Count; i++)
        {
            Console.Write($"Employee ID {i}");
            employees[i].DisplayEmployeeDetails();
        }
    }

    // Module 14: catching specific exception types
    public static void LoadEmployeeById(List<Employee> employees)
    {
        Console.Write("Enter the Employee ID you want to visualize: ");
        try
        {
            int selectedId = int.Parse(Console.ReadLine() ?? string.Empty);

            Employee selectedEmployee = employees[selectedId];
            selectedEmployee.DisplayEmployeeDetails();
        }
        catch (FormatException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("That's not the correct format to enter an ID!\n\n");
            Console.ResetColor();
        }
        catch (ArgumentOutOfRangeException)
        {
            // A List<T> throws this (an array would throw IndexOutOfRangeException)
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("There is no employee with that ID!\n\n");
            Console.ResetColor();
        }
    }

    public static void LoadEmployees(List<Employee> employees) => LoadEmployees(employees, DataFilePath);

    // Module 13 (reading a file) + module 14 (multiple catch blocks and finally)
    public static void LoadEmployees(List<Employee> employees, string path)
    {
        try
        {
            if (File.Exists(path))
            {
                employees.Clear();

                //now read the file
                string[] employeesAsString = File.ReadAllLines(path);
                for (int i = 0; i < employeesAsString.Length; i++)
                {
                    string[] employeeSplits = employeesAsString[i].Split(';');
                    string firstName = employeeSplits[0].Substring(employeeSplits[0].IndexOf(':') + 1);
                    string lastName = employeeSplits[1].Substring(employeeSplits[1].IndexOf(':') + 1);
                    string email = employeeSplits[2].Substring(employeeSplits[2].IndexOf(':') + 1);
                    DateTime birthDay = DateTime.Parse(employeeSplits[3].Substring(employeeSplits[3].IndexOf(':') + 1), CultureInfo.InvariantCulture);
                    double hourlyRate = double.Parse(employeeSplits[4].Substring(employeeSplits[4].IndexOf(':') + 1), CultureInfo.InvariantCulture);
                    string employeeType = employeeSplits[5].Substring(employeeSplits[5].IndexOf(':') + 1);

                    employees.Add(CreateEmployee(employeeType, firstName, lastName, email, birthDay, hourlyRate));
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Loaded {employees.Count} employees!\n\n");
            }
            else
            {
                Console.WriteLine("There is no saved employee data yet.");
            }
        }
        catch (IndexOutOfRangeException iex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Something went wrong parsing the file, please check the data!");
            Console.WriteLine(iex.Message);
        }
        catch (FileNotFoundException fnfex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("The file couldn't be found!");
            Console.WriteLine(fnfex.Message);
            Console.WriteLine(fnfex.StackTrace);
        }
        catch (Exception ex)
        {
            // Catches every other exception type: always put the most general catch last
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Something went wrong while loading the file!");
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // Runs whether or not an exception occurred
            Console.ResetColor();
        }
    }

    public static void SaveEmployees(List<Employee> employees) => SaveEmployees(employees, DataFilePath);

    // Module 13: writing a file
    public static void SaveEmployees(List<Employee> employees, string path)
    {
        //First, we are going to convert employee data to a string
        StringBuilder sb = new StringBuilder();

        foreach (var employee in employees)
        {
            string type = GetEmployeeType(employee);

            sb.Append($"firstName:{employee.FirstName};");
            sb.Append($"lastName:{employee.LastName};");
            sb.Append($"email:{employee.Email};");
            sb.Append($"birthDay:{employee.BirthDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)};");
            sb.Append($"hourlyRate:{(employee.HourlyRate ?? 0).ToString(CultureInfo.InvariantCulture)};");
            sb.Append($"type:{type};");
            sb.Append(Environment.NewLine);
        }

        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(path, sb.ToString());

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Saved employees successfully to {path}");
        Console.ResetColor();
    }

    private static Employee CreateEmployee(string employeeType, string firstName, string lastName, string email, DateTime birthDay, double rate)
    {
        switch (employeeType)
        {
            case "2":
                return new Manager(firstName, lastName, email, birthDay, rate);
            case "3":
                return new StoreManager(firstName, lastName, email, birthDay, rate);
            case "4":
                return new Researcher(firstName, lastName, email, birthDay, rate);
            case "5":
                return new JuniorResearcher(firstName, lastName, email, birthDay, rate);
            default:
                return new Employee(firstName, lastName, email, birthDay, rate);
        }
    }

    // The order matters: check the most derived types first (a JuniorResearcher is also a Researcher)
    private static string GetEmployeeType(Employee employee)
    {
        if (employee is Manager)
            return "2";
        else if (employee is StoreManager)
            return "3";
        else if (employee is JuniorResearcher)
            return "5";
        else if (employee is Researcher)
            return "4";
        return "1";
    }
}
