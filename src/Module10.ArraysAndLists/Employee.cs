namespace Module10.ArraysAndLists;

public enum EmployeeType
{
    Sales,
    Manager,
    Research,
    StoreManager
}

// The Employee class as it was at the end of module 9 (trimmed to what this module uses)
public class Employee
{
    public string firstName;
    public string lastName;
    public string email;

    public int numberOfHoursWorked;
    public double wage;
    public double hourlyRate;
    public EmployeeType employeeType;
    public DateTime birthDay;

    public static double taxRate = 0.15;

    public Employee(string first, string last, string em, DateTime bd, double? rate, EmployeeType empType)
    {
        firstName = first;
        lastName = last;
        email = em;
        birthDay = bd;
        hourlyRate = rate ?? 10;
        employeeType = empType;
    }

    public void PerformWork(int numberOfHours)
    {
        numberOfHoursWorked += numberOfHours;
        Console.WriteLine($"{firstName} {lastName} has worked for {numberOfHours} hour(s)!");
    }

    public double ReceiveWage(bool resetHours = true)
    {
        double wageBeforeTax = numberOfHoursWorked * hourlyRate;
        if (employeeType == EmployeeType.Manager)
            wageBeforeTax *= 1.25;

        wage = wageBeforeTax - wageBeforeTax * taxRate;
        Console.WriteLine($"{firstName} {lastName} has received a wage of {wage:F2} for {numberOfHoursWorked} hour(s) of work.");

        if (resetHours)
            numberOfHoursWorked = 0;

        return wage;
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"\nFirst name: \t{firstName}\nLast name: \t{lastName}\nEmail: \t\t{email}\nBirthday: \t{birthDay.ToShortDateString()}\nType: \t\t{employeeType}");
    }
}
