using BethanysPieShopHRM.Logic;

// A file-scoped namespace (C# 10): everything in this file belongs to Module09.MoreWithClasses.HR
namespace Module09.MoreWithClasses.HR;

public class Employee
{
    public string firstName;
    public string lastName;
    public string email;

    public int numberOfHoursWorked;
    public double wage;
    public double? hourlyRate;          // nullable value type: can hold a double OR null
    public EmployeeType employeeType;

    public DateTime birthDay;

    const int minimalHoursWorkedUnit = 1;

    // Static data belongs to the class, not to an object: every employee shares the same tax rate
    public static double taxRate = 0.15;

    public Employee(string first, string last, string em, DateTime bd, double? rate, EmployeeType empType)
    {
        firstName = first;
        lastName = last;
        email = em;
        birthDay = bd;
        hourlyRate = rate ?? 10;        // ?? : use 10 when rate is null
        employeeType = empType;
    }

    public Employee(string first, string last, string em, DateTime bd) : this(first, last, em, bd, 0, EmployeeType.StoreManager)
    {
    }

    public void PerformWork()
    {
        PerformWork(minimalHoursWorkedUnit);
    }

    public void PerformWork(int numberOfHours)
    {
        numberOfHoursWorked += numberOfHours;

        Console.WriteLine($"{firstName} {lastName} has worked for {numberOfHours} hour(s)!");
    }

    public double ReceiveWage(bool resetHours = true)
    {
        double wageBeforeTax;

        if (employeeType == EmployeeType.Manager)
        {
            Console.WriteLine($"An extra was added to the wage since {firstName} is a manager!");
            wageBeforeTax = numberOfHoursWorked * hourlyRate!.Value * 1.25;
        }
        else
        {
            wageBeforeTax = numberOfHoursWorked * hourlyRate!.Value;
        }

        double taxAmount = wageBeforeTax * taxRate;

        wage = wageBeforeTax - taxAmount;

        Console.WriteLine($"{firstName} {lastName} has received a wage of {wage} for {numberOfHoursWorked} hour(s) of work.");

        if (resetHours)
            numberOfHoursWorked = 0;

        return wage;
    }

    // Uses a class from the external BethanysPieShopHRM.Logic class library
    public double CalculateWage()
    {
        WageCalculations wageCalculations = new WageCalculations();

        double calculateValue = wageCalculations.ComplexWageCalculation(wage, taxRate, 3, 42);

        return calculateValue;
    }

    // A static method is invoked on the class: Employee.DisplayTaxRate()
    public static void DisplayTaxRate()
    {
        Console.WriteLine($"The current tax rate is {taxRate}");
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"\nFirst name: \t{firstName}\nLast name: \t{lastName}\nEmail: \t\t{email}\nBirthday: \t{birthDay.ToShortDateString()}\nTax rate: \t{taxRate}");
    }
}
