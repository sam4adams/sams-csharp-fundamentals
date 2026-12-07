namespace Module08.ValueAndReferenceTypes;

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

    const int minimalHoursWorkedUnit = 1;

    public Employee(string first, string last, string em, DateTime bd, double rate, EmployeeType empType)
    {
        firstName = first;
        lastName = last;
        email = em;
        birthDay = bd;
        hourlyRate = rate;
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

    // bonus is passed BY VALUE: the method works on a copy, the caller's variable doesn't change
    public int CalculateBonus(int bonus)
    {
        if (numberOfHoursWorked > 10)
            bonus *= 2;

        Console.WriteLine($"The employee got a bonus of {bonus}");
        return bonus;
    }

    // bonusTax is passed BY REFERENCE (ref): changes are visible to the caller.
    // A ref argument must be initialized before the call.
    public int CalculateBonusAndBonusTaxWithRef(int bonus, ref int bonusTax)
    {
        if (numberOfHoursWorked > 10)
            bonus *= 2;

        if (bonus >= 200)
        {
            bonusTax = bonus / 10;
            bonus -= bonusTax;
        }

        Console.WriteLine($"The employee got a bonus of {bonus} and the tax on the bonus is {bonusTax}");
        return bonus;
    }

    // out: the variable doesn't need to be initialized by the caller, but the method MUST assign it.
    // This is a way to return more than one value.
    public int CalculateBonusAndBonusTax(int bonus, out int bonusTax)
    {
        bonusTax = 0;
        if (numberOfHoursWorked > 10)
            bonus *= 2;

        if (bonus >= 200)
        {
            bonusTax = bonus / 10;
            bonus -= bonusTax;
        }

        Console.WriteLine($"The employee got a bonus of {bonus} and the tax on the bonus is {bonusTax}");
        return bonus;
    }

    public double ReceiveWage(bool resetHours = true)
    {
        if (employeeType == EmployeeType.Manager)
        {
            Console.WriteLine($"An extra was added to the wage since {firstName} is a manager!");
            wage = numberOfHoursWorked * hourlyRate * 1.25;
        }
        else
        {
            wage = numberOfHoursWorked * hourlyRate;
        }

        Console.WriteLine($"{firstName} {lastName} has received a wage of {wage} for {numberOfHoursWorked} hour(s) of work.");

        if (resetHours)
            numberOfHoursWorked = 0;

        return wage;
    }

    // Using an existing .NET type: JsonSerializer from System.Text.Json.
    // (The course uses the Newtonsoft.Json NuGet package; System.Text.Json is built into .NET.)
    public string ConvertToJson()
    {
        var options = new JsonSerializerOptions { IncludeFields = true, WriteIndented = true };
        string json = JsonSerializer.Serialize(this, options);

        return json;
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"\nFirst name: \t{firstName}\nLast name: \t{lastName}\nEmail: \t\t{email}\nBirthday: \t{birthDay.ToShortDateString()}\nType: \t\t{employeeType}\n");
    }
}
