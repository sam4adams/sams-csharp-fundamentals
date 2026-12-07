using BethanysPieShopHRM.Logic;

namespace Module11.ObjectOrientation.HR;

// The base class. Encapsulation: the data lives in PRIVATE fields and is exposed through properties.
public class Employee : IEmployee
{
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private string email = string.Empty;

    private int numberOfHoursWorked;
    private double wage;
    private double? hourlyRate;

    private DateTime birthDay;
    private const int minimalHoursWorkedUnit = 1;

    private Address? address;

    public static double taxRate = 0.15;

    public string FirstName
    {
        get { return firstName; }
        set { firstName = value; }
    }

    public string LastName
    {
        get { return lastName; }
        set { lastName = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    // protected set: only this class and derived classes (e.g. Manager) can change the hours
    public int NumberOfHoursWorked
    {
        get { return numberOfHoursWorked; }
        protected set { numberOfHoursWorked = value; }
    }

    // private set: only Employee itself can change the wage
    public double Wage
    {
        get { return wage; }
        private set { wage = value; }
    }

    // A property can protect the data: a negative rate is never stored
    public double? HourlyRate
    {
        get { return hourlyRate; }
        set
        {
            if (value < 0)//this should always be higher than 0
            {
                hourlyRate = 0;
            }
            else
            {
                hourlyRate = value;
            }
        }
    }

    public DateTime BirthDay
    {
        get { return birthDay; }
        set { birthDay = value; }
    }

    public Address? Address
    {
        get { return address; }
        set { address = value; }
    }

    public Employee(string firstName, string lastName, string email, DateTime birthDay)
        : this(firstName, lastName, email, birthDay, 0)
    {
    }

    public Employee(string firstName, string lastName, string email, DateTime birthDay, double? hourlyRate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        BirthDay = birthDay;
        HourlyRate = hourlyRate ?? 10;
    }

    public Employee(string firstName, string lastName, string email, DateTime birthDay, double? hourlyRate, string street, string houseNumber, string zip, string city)
        : this(firstName, lastName, email, birthDay, hourlyRate)
    {
        Address = new Address(street, houseNumber, zip, city);
    }

    public void PerformWork()
    {
        PerformWork(minimalHoursWorkedUnit);
    }

    public void PerformWork(int numberOfHours)
    {
        NumberOfHoursWorked += numberOfHours;

        Console.WriteLine($"{FirstName} {LastName} has worked for {numberOfHours} hour(s)!");
    }

    public int CalculateBonus(int bonus)
    {
        if (NumberOfHoursWorked > 10)
            bonus *= 2;

        Console.WriteLine($"The employee got a bonus of {bonus}");
        return bonus;
    }

    // virtual: derived classes may override this with their own implementation (polymorphism)
    public virtual void GiveBonus()
    {
        Console.WriteLine($"{FirstName} {LastName} received a generic bonus of 100!");
    }

    public double ReceiveWage(bool resetHours = true)
    {
        double wageBeforeTax = NumberOfHoursWorked * (HourlyRate ?? 0);
        double taxAmount = wageBeforeTax * taxRate;

        Wage = wageBeforeTax - taxAmount;

        Console.WriteLine($"{FirstName} {LastName} has received a wage of {Wage} for {NumberOfHoursWorked} hour(s) of work.");

        if (resetHours)
            NumberOfHoursWorked = 0;

        return Wage;
    }

    public double CalculateWage()
    {
        WageCalculations wageCalculations = new WageCalculations();

        double calculateValue = wageCalculations.ComplexWageCalculation(Wage, taxRate, 3, 42);

        return calculateValue;
    }

    public static void DisplayTaxRate()
    {
        Console.WriteLine($"The current tax rate is {taxRate}");
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"\nFirst name: \t{FirstName}\nLast name: \t{LastName}\nEmail: \t\t{Email}\nBirthday: \t{BirthDay.ToShortDateString()}\nType: \t\t{GetType().Name}\n");
    }

    public void GiveCompliment()
    {
        Console.WriteLine($"You've done a great job, {FirstName}");
    }
}
